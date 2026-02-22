Imports System
Imports System.Collections.Generic
Imports Microsoft.Data.Sqlite

''' <summary>Representa un registro del conocimiento en ChromaDB.</summary>
Public Class ChromaRecord
    Public Property EmbeddingId As String = ""
    Public Property Document As String = ""
    Public Property SqlText As String = ""
    Public Property Timestamp As String = ""

    Public Function SqlPreview(maxLen As Integer) As String
        If String.IsNullOrEmpty(SqlText) Then Return ""
        Dim s = SqlText.Replace(Environment.NewLine, " ").Replace(vbCr, " ").Replace(vbLf, " ")
        Do While s.Contains("  ")
            s = s.Replace("  ", " ")
        Loop
        Return If(s.Length > maxLen, s.Substring(0, maxLen) & "…", s)
    End Function

    Public Function FechaCorta() As String
        If String.IsNullOrEmpty(Timestamp) Then Return ""
        Dim dt As DateTime
        If DateTime.TryParse(Timestamp, Nothing,
                             Globalization.DateTimeStyles.RoundtripKind, dt) Then
            Return dt.ToLocalTime().ToString("dd/MM/yyyy HH:mm")
        End If
        Return Timestamp.Substring(0, Math.Min(16, Timestamp.Length))
    End Function
End Class

''' <summary>Acceso directo a la base de datos SQLite de ChromaDB.</summary>
Public Class ChromaRepo
    Implements IDisposable

    Private _conn As SqliteConnection
    Private _disposed As Boolean = False
    Private ReadOnly _dbPath As String

    Public ReadOnly Property DbPath As String
        Get
            Return _dbPath
        End Get
    End Property

    Private Const SQL_SELECT As String =
        "SELECT e.embedding_id,
                MAX(CASE WHEN em.key = 'chroma:document' THEN em.string_value END) AS document,
                MAX(CASE WHEN em.key = 'sql'             THEN em.string_value END) AS sql,
                MAX(CASE WHEN em.key = 'timestamp'       THEN em.string_value END) AS ts
         FROM embeddings e
         JOIN embedding_metadata em ON em.id = e.id
         GROUP BY e.embedding_id"

    Public Sub New(dbPath As String)
        _dbPath = dbPath
        _conn = New SqliteConnection($"Data Source={dbPath};Mode=ReadWrite")
        _conn.Open()
        Using cmd = _conn.CreateCommand()
            cmd.CommandText = "PRAGMA journal_mode=WAL"
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Function Count() As Integer
        Using cmd = _conn.CreateCommand()
            cmd.CommandText = "SELECT COUNT(*) FROM embeddings"
            Return Convert.ToInt32(cmd.ExecuteScalar())
        End Using
    End Function

    Public Function GetAll() As List(Of ChromaRecord)
        Return GetRecent(100000)
    End Function

    Public Function GetRecent(limit As Integer, Optional offset As Integer = 0) As List(Of ChromaRecord)
        Dim sql = SQL_SELECT & " ORDER BY ts DESC LIMIT @limit OFFSET @offset"
        Return ExecQuery(sql, ("@limit", CObj(limit)), ("@offset", CObj(offset)))
    End Function

    Public Function Search(query As String) As List(Of ChromaRecord)
        Dim sql = SQL_SELECT &
            " HAVING document LIKE @q ORDER BY ts DESC"
        Return ExecQuery(sql, ("@q", CObj($"%{query}%")))
    End Function

    Public Function GetById(embeddingId As String) As ChromaRecord
        Dim sql = SQL_SELECT & " HAVING e.embedding_id = @eid"
        Dim rows = ExecQuery(sql, ("@eid", CObj(embeddingId)))
        Return If(rows.Count > 0, rows(0), New ChromaRecord())
    End Function

    ''' <summary>Actualiza la pregunta y el SQL de un registro existente.</summary>
    Public Sub UpdateRecord(embeddingId As String, newDocument As String, newSql As String)
        Using tx = _conn.BeginTransaction()
            Try
                Dim internalId = GetInternalId(embeddingId)
                SetMeta(internalId, "chroma:document", newDocument, tx)
                SetMeta(internalId, "sql", newSql, tx)
                SetMeta(internalId, "timestamp", DateTime.UtcNow.ToString("o"), tx)
                UpdateFts(internalId, newDocument, tx)
                tx.Commit()
            Catch
                tx.Rollback()
                Throw
            End Try
        End Using
    End Sub

    ''' <summary>Elimina un registro y sus metadatos.</summary>
    Public Sub DeleteRecord(embeddingId As String)
        Using tx = _conn.BeginTransaction()
            Try
                Dim internalId = GetInternalId(embeddingId)
                DeleteFts(internalId, tx)
                ExecNonQuery("DELETE FROM embedding_metadata WHERE id = @id",
                             tx, ("@id", CObj(internalId)))
                ExecNonQuery("DELETE FROM embeddings WHERE embedding_id = @eid",
                             tx, ("@eid", CObj(embeddingId)))
                tx.Commit()
            Catch
                tx.Rollback()
                Throw
            End Try
        End Using
    End Sub

    ''' <summary>
    ''' Inserta un nuevo registro de texto (sin vector de embedding).
    ''' El registro no aparecerá en búsqueda semántica hasta regenerar embeddings con Python.
    ''' </summary>
    Public Function InsertRecord(document As String, sql As String,
                                  Optional timestamp As String = "") As String
        If String.IsNullOrEmpty(timestamp) Then
            timestamp = DateTime.UtcNow.ToString("o")
        End If
        Dim newEid = Guid.NewGuid().ToString()

        Using tx = _conn.BeginTransaction()
            Try
                Dim segId = GetExistingSegmentId()
                Dim nextSeq = GetNextSeqId(segId)

                Dim internalId As Long
                Using cmd = _conn.CreateCommand()
                    cmd.Transaction = tx
                    cmd.CommandText =
                        "INSERT INTO embeddings (segment_id, embedding_id, seq_id, created_at)
                         VALUES (@sid, @eid, @seq, CURRENT_TIMESTAMP)"
                    cmd.Parameters.AddWithValue("@sid", segId)
                    cmd.Parameters.AddWithValue("@eid", newEid)
                    cmd.Parameters.AddWithValue("@seq", nextSeq)
                    cmd.ExecuteNonQuery()

                    cmd.CommandText = "SELECT last_insert_rowid()"
                    cmd.Parameters.Clear()
                    internalId = Convert.ToInt64(cmd.ExecuteScalar())
                End Using

                InsertMeta(internalId, "chroma:document", document, tx)
                InsertMeta(internalId, "sql", sql, tx)
                InsertMeta(internalId, "timestamp", timestamp, tx)
                UpdateMaxSeqId(segId, nextSeq, tx)
                UpdateFts(internalId, document, tx)

                tx.Commit()
                Return newEid
            Catch
                tx.Rollback()
                Throw
            End Try
        End Using
    End Function

    ' ─── Helpers privados ────────────────────────────────────────────────────

    Private Function GetInternalId(embeddingId As String) As Long
        Using cmd = _conn.CreateCommand()
            cmd.CommandText = "SELECT id FROM embeddings WHERE embedding_id = @eid"
            cmd.Parameters.AddWithValue("@eid", embeddingId)
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse TypeOf result Is DBNull Then
                Throw New Exception($"embedding_id no encontrado: {embeddingId}")
            End If
            Return Convert.ToInt64(result)
        End Using
    End Function

    Private Function GetExistingSegmentId() As String
        Using cmd = _conn.CreateCommand()
            cmd.CommandText = "SELECT segment_id FROM embeddings LIMIT 1"
            Dim r = cmd.ExecuteScalar()
            If r Is Nothing OrElse TypeOf r Is DBNull Then
                Throw New Exception("No hay registros existentes para obtener el segment_id.")
            End If
            Return CStr(r)
        End Using
    End Function

    ''' <summary>Lee el max seq_id y devuelve el siguiente como byte array big-endian.</summary>
    Private Function GetNextSeqId(segmentId As String) As Byte()
        Dim currentBytes As Byte()

        Using cmd = _conn.CreateCommand()
            cmd.CommandText = "SELECT seq_id FROM max_seq_id WHERE segment_id = @sid"
            cmd.Parameters.AddWithValue("@sid", segmentId)
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse TypeOf result Is DBNull Then
                currentBytes = New Byte() {0, 0, 0, 0}
            Else
                currentBytes = CType(result, Byte())
            End If
        End Using

        ' Interpretar como big-endian y sumar 1
        Dim val As Long = 0
        For Each b In currentBytes
            val = (val << 8) Or b
        Next
        val += 1

        ' Convertir de vuelta al mismo número de bytes, big-endian
        Dim byteLen = Math.Max(currentBytes.Length, 4)
        Dim result2(byteLen - 1) As Byte
        Dim temp = val
        For i = byteLen - 1 To 0 Step -1
            result2(i) = CByte(temp And &HFF)
            temp >>= 8
        Next
        Return result2
    End Function

    Private Sub UpdateMaxSeqId(segmentId As String, seqId As Byte(), tx As SqliteTransaction)
        Using cmd = _conn.CreateCommand()
            cmd.Transaction = tx
            cmd.CommandText =
                "INSERT OR REPLACE INTO max_seq_id (segment_id, seq_id) VALUES (@sid, @seq)"
            cmd.Parameters.AddWithValue("@sid", segmentId)
            cmd.Parameters.AddWithValue("@seq", seqId)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub InsertMeta(internalId As Long, key As String, value As String,
                            tx As SqliteTransaction)
        Using cmd = _conn.CreateCommand()
            cmd.Transaction = tx
            cmd.CommandText =
                "INSERT INTO embedding_metadata (id, key, string_value) VALUES (@id, @key, @val)"
            cmd.Parameters.AddWithValue("@id", internalId)
            cmd.Parameters.AddWithValue("@key", key)
            cmd.Parameters.AddWithValue("@val", value)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub SetMeta(internalId As Long, key As String, value As String,
                        tx As SqliteTransaction)
        Using cmd = _conn.CreateCommand()
            cmd.Transaction = tx
            cmd.CommandText =
                "UPDATE embedding_metadata SET string_value = @val
                 WHERE id = @id AND key = @key"
            cmd.Parameters.AddWithValue("@val", value)
            cmd.Parameters.AddWithValue("@id", internalId)
            cmd.Parameters.AddWithValue("@key", key)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub UpdateFts(internalId As Long, newText As String, tx As SqliteTransaction)
        Try
            Using cmd = _conn.CreateCommand()
                cmd.Transaction = tx
                cmd.CommandText = "DELETE FROM embedding_fulltext_search WHERE rowid = @id"
                cmd.Parameters.AddWithValue("@id", internalId)
                cmd.ExecuteNonQuery()
            End Using
            Using cmd = _conn.CreateCommand()
                cmd.Transaction = tx
                cmd.CommandText =
                    "INSERT INTO embedding_fulltext_search(rowid, string_value) VALUES (@id, @val)"
                cmd.Parameters.AddWithValue("@id", internalId)
                cmd.Parameters.AddWithValue("@val", newText)
                cmd.ExecuteNonQuery()
            End Using
        Catch
        End Try
    End Sub

    Private Sub DeleteFts(internalId As Long, tx As SqliteTransaction)
        Try
            ExecNonQuery("DELETE FROM embedding_fulltext_search WHERE rowid = @id",
                         tx, ("@id", CObj(internalId)))
        Catch
        End Try
    End Sub

    Private Sub ExecNonQuery(sql As String, tx As SqliteTransaction,
                             ParamArray params() As (String, Object))
        Using cmd = _conn.CreateCommand()
            cmd.Transaction = tx
            cmd.CommandText = sql
            For Each p In params
                cmd.Parameters.AddWithValue(p.Item1, p.Item2)
            Next
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Function ExecQuery(sql As String,
                               ParamArray params() As (String, Object)) As List(Of ChromaRecord)
        Dim result As New List(Of ChromaRecord)()
        Using cmd = _conn.CreateCommand()
            cmd.CommandText = sql
            For Each p In params
                cmd.Parameters.AddWithValue(p.Item1, p.Item2)
            Next
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    result.Add(New ChromaRecord With {
                        .EmbeddingId = reader.GetString(0),
                        .Document    = If(reader.IsDBNull(1), "", reader.GetString(1)),
                        .SqlText     = If(reader.IsDBNull(2), "", reader.GetString(2)),
                        .Timestamp   = If(reader.IsDBNull(3), "", reader.GetString(3))
                    })
                End While
            End Using
        End Using
        Return result
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        If Not _disposed Then
            _conn?.Close()
            _conn?.Dispose()
            _disposed = True
        End If
    End Sub
End Class
