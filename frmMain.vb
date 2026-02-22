Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Text.Json
Imports System.Windows.Forms

Public Class frmMain

    Private _repo As ChromaRepo = Nothing
    Private _currentRecords As List(Of ChromaRecord) = New List(Of ChromaRecord)()
    Private _selectedId As String = ""
    Private _isDirty As Boolean = False

    ' ─── Apertura de BD ──────────────────────────────────────────────────────

    Private Sub AbrirBD()
        If ofd.ShowDialog() = DialogResult.OK Then CargarBD(ofd.FileName)
    End Sub

    Private Sub CargarBD(path As String)
        Try
            _repo?.Dispose()
            _repo = New ChromaRepo(path)
            lblDbPath.Text = path
            Me.Text = $"ChromaDB Editor — {IO.Path.GetDirectoryName(path)}"
            SetStatus($"Base de datos abierta: {IO.Path.GetFileName(path)}")
            ActualizarContador()
            CargarUltimos()
            Dim btns = {btnBuscar, btnTodos, btnUltimos}
            For Each b In btns : b.Enabled = True : Next
        Catch ex As Exception
            MessageBox.Show($"Error al abrir la base de datos:{Environment.NewLine}{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ActualizarContador()
        If _repo Is Nothing Then lblCount.Text = "0 registros" : Return
        Dim n = _repo.Count()
        lblCount.Text = $"{n} registro{If(n <> 1, "s", "")}"
    End Sub

    ' ─── Carga de datos ──────────────────────────────────────────────────────

    Private Sub CargarUltimos()
        If _repo Is Nothing Then Return
        _currentRecords = _repo.GetRecent(CInt(numUltimos.Value))
        MostrarEnGrid($"Mostrando últimos {numUltimos.Value} registros")
    End Sub

    Private Sub CargarTodos()
        If _repo Is Nothing Then Return
        _currentRecords = _repo.GetAll()
        MostrarEnGrid($"Todos los registros ({_currentRecords.Count})")
    End Sub

    Private Sub BuscarTexto()
        If _repo Is Nothing Then Return
        Dim q = txtBuscar.Text.Trim()
        If String.IsNullOrEmpty(q) Then CargarUltimos() : Return
        _currentRecords = _repo.Search(q)
        MostrarEnGrid($"Búsqueda «{q}» — {_currentRecords.Count} resultado{If(_currentRecords.Count <> 1, "s", "")}")
    End Sub

    Private Sub MostrarEnGrid(statusMsg As String)
        dgvRecords.SuspendLayout()
        dgvRecords.Rows.Clear()
        For i = 0 To _currentRecords.Count - 1
            Dim r = _currentRecords(i)
            dgvRecords.Rows.Add(i + 1, r.Document, r.SqlPreview(60), r.FechaCorta())
            dgvRecords.Rows(i).Tag = r.EmbeddingId
        Next
        dgvRecords.ResumeLayout()
        SetStatus(statusMsg)
        LimpiarDetalle()
    End Sub

    ' ─── Detalle / edición ────────────────────────────────────────────────────

    Private Sub MostrarDetalle(record As ChromaRecord)
        _selectedId = record.EmbeddingId
        lblIdVal.Text = record.EmbeddingId
        txtPregunta.Text = NormalizarSaltos(record.Document)
        txtSql.Text = NormalizarSaltos(record.SqlText)
        _isDirty = False
        ActualizarBotonesDetalle()
    End Sub

    Private Shared Function NormalizarSaltos(s As String) As String
        If String.IsNullOrEmpty(s) Then Return s
        Return s.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Replace(vbLf, vbCrLf)
    End Function

    Private Sub LimpiarDetalle()
        _selectedId = ""
        lblIdVal.Text = ""
        txtPregunta.Text = ""
        txtSql.Text = ""
        _isDirty = False
        ActualizarBotonesDetalle()
    End Sub

    Private Sub ActualizarBotonesDetalle()
        Dim tieneSeleccion = Not String.IsNullOrEmpty(_selectedId)
        btnGuardar.Enabled = tieneSeleccion AndAlso _repo IsNot Nothing
        btnEliminar.Enabled = (dgvRecords.SelectedRows.Count > 0) AndAlso _repo IsNot Nothing
        btnLimpiar.Enabled = dgvRecords.SelectedRows.Count > 0
    End Sub

    ' ─── Guardar ──────────────────────────────────────────────────────────────

    Private Sub GuardarCambios()
        If String.IsNullOrEmpty(_selectedId) OrElse _repo Is Nothing Then Return
        Dim pregunta = txtPregunta.Text.Trim()
        If String.IsNullOrEmpty(pregunta) Then
            MessageBox.Show("La pregunta no puede estar vacía.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Dim docGuardar = pregunta.Replace(vbCrLf, vbLf)
            Dim sqlGuardar = txtSql.Text.Replace(vbCrLf, vbLf)
            _repo.UpdateRecord(_selectedId, docGuardar, sqlGuardar)
            SetStatus("✔ Registro actualizado correctamente.")
            ActualizarContador()
            Dim rowIdx = BuscarFilaPorId(_selectedId)
            If rowIdx >= 0 Then
                Dim r = _repo.GetById(_selectedId)
                _currentRecords(rowIdx) = r
                dgvRecords.Rows(rowIdx).Cells(1).Value = r.Document
                dgvRecords.Rows(rowIdx).Cells(2).Value = r.SqlPreview(60)
                dgvRecords.Rows(rowIdx).Cells(3).Value = r.FechaCorta()
            End If
            _isDirty = False
        Catch ex As Exception
            MessageBox.Show($"Error al guardar:{Environment.NewLine}{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ─── Eliminar (soporta multi-selección) ───────────────────────────────────

    Private Sub EliminarRegistro()
        If dgvRecords.SelectedRows.Count = 0 OrElse _repo Is Nothing Then Return

        Dim count = dgvRecords.SelectedRows.Count
        Dim msg As String
        If count = 1 Then
            Dim preview = If(txtPregunta.Text.Length > 70,
                             txtPregunta.Text.Substring(0, 70) & "…",
                             txtPregunta.Text)
            msg = $"¿Eliminar este registro?{vbCrLf}{vbCrLf}«{preview}»{vbCrLf}{vbCrLf}Esta acción no se puede deshacer."
        Else
            msg = $"¿Eliminar {count} registros seleccionados?{vbCrLf}{vbCrLf}Esta acción no se puede deshacer."
        End If

        If MessageBox.Show(msg, "Confirmar eliminación",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                           MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return

        Dim idsToDelete = dgvRecords.SelectedRows.Cast(Of DataGridViewRow)() _
            .Select(Function(r) TryCast(r.Tag, String)) _
            .Where(Function(eid) Not String.IsNullOrEmpty(eid)) _
            .ToList()

        Dim deleted = 0, errors = 0
        For Each eid In idsToDelete
            Try
                _repo.DeleteRecord(eid)
                deleted += 1
            Catch
                errors += 1
            End Try
        Next

        ActualizarContador()
        LimpiarDetalle()
        ' Refrescar grid con la vista actual
        Dim searchText = txtBuscar.Text.Trim()
        If String.IsNullOrEmpty(searchText) Then
            _currentRecords = _repo.GetRecent(CInt(numUltimos.Value))
            MostrarEnGrid($"✔ {deleted} registro{If(deleted <> 1, "s eliminados", " eliminado")}" &
                          If(errors > 0, $" ({errors} error{If(errors <> 1, "es", "")})", ""))
        Else
            _currentRecords = _repo.Search(searchText)
            MostrarEnGrid($"✔ {deleted} eliminado{If(deleted <> 1, "s", "")} — búsqueda actualizada")
        End If
    End Sub

    ' ─── Import / Export JSONL ────────────────────────────────────────────────

    Private Sub ExportarJsonl()
        If _repo Is Nothing Then Return
        If sfdJsonl.ShowDialog() <> DialogResult.OK Then Return
        Try
            Dim todos = _repo.GetAll()
            Dim opts = New JsonWriterOptions() With {.Indented = False}
            Using fs = New FileStream(sfdJsonl.FileName, FileMode.Create, FileAccess.Write)
            Using writer = New Utf8JsonWriter(fs, opts)
                ' Escribir un objeto JSON por línea manualmente
            End Using
            End Using
            ' Usar StringBuilder para JSONL (un JSON por línea)
            Using sw = New StreamWriter(sfdJsonl.FileName, False, Encoding.UTF8)
                For Each r In todos
                    Dim obj = New With {
                        .pregunta = r.Document,
                        .sql = r.SqlText,
                        .timestamp = r.Timestamp
                    }
                    sw.WriteLine(JsonSerializer.Serialize(obj))
                Next
            End Using
            SetStatus($"✔ Exportados {todos.Count} registros a {Path.GetFileName(sfdJsonl.FileName)}")
        Catch ex As Exception
            MessageBox.Show($"Error al exportar:{Environment.NewLine}{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ImportarJsonl()
        If _repo Is Nothing Then Return
        If ofdJsonl.ShowDialog() <> DialogResult.OK Then Return

        Dim lines = File.ReadAllLines(ofdJsonl.FileName, Encoding.UTF8)
        Dim imported = 0, skipped = 0

        For Each line In lines
            Dim trimmed = line.Trim()
            If String.IsNullOrEmpty(trimmed) Then Continue For
            Try
                Using doc = JsonDocument.Parse(trimmed)
                    Dim root = doc.RootElement
                    Dim pregunta = ""
                    Dim sqlText = ""
                    Dim ts = ""

                    ' Formato propio: {"pregunta": "...", "sql": "...", "timestamp": "..."}
                    If root.TryGetProperty("pregunta", Nothing) Then
                        pregunta = GetJsonStr(root, "pregunta")
                        sqlText  = GetJsonStr(root, "sql")
                        ts       = GetJsonStr(root, "timestamp")
                    ' Formato messages (data.jsonl de axolotl): {"messages": [...]}
                    ElseIf root.TryGetProperty("messages", Nothing) Then
                        Dim msgs = root.GetProperty("messages")
                        For Each msg In msgs.EnumerateArray()
                            Dim role = GetJsonStr(msg, "role")
                            Dim content = GetJsonStr(msg, "content")
                            If role = "user" Then pregunta = content
                            If role = "assistant" Then sqlText = content
                        Next
                    End If

                    If Not String.IsNullOrEmpty(pregunta) Then
                        _repo.InsertRecord(pregunta, sqlText, ts)
                        imported += 1
                    Else
                        skipped += 1
                    End If
                End Using
            Catch
                skipped += 1
            End Try
        Next

        ActualizarContador()
        CargarUltimos()
        MessageBox.Show(
            $"Importación completada:{vbCrLf}" &
            $"  ✔ {imported} registros importados{vbCrLf}" &
            $"  ⚠ {skipped} omitidos{vbCrLf}{vbCrLf}" &
            "NOTA: Los registros importados no tienen embedding vectorial." & vbCrLf &
            "Ejecuta cargar_conocimiento.py para regenerar los embeddings.",
            "Importación JSONL", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Shared Function GetJsonStr(el As JsonElement, key As String) As String
        Dim prop As JsonElement
        If el.TryGetProperty(key, prop) AndAlso prop.ValueKind = JsonValueKind.String Then
            Return prop.GetString()
        End If
        Return ""
    End Function

    ' ─── Import / Export ChromaDB ─────────────────────────────────────────────

    Private Sub ImportarChroma()
        If _repo Is Nothing Then Return
        If ofdChroma.ShowDialog() <> DialogResult.OK Then Return
        If ofdChroma.FileName = _repo.DbPath Then
            MessageBox.Show("No puedes importar desde la misma base de datos.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Dim imported = 0, skipped = 0
            Using srcRepo = New ChromaRepo(ofdChroma.FileName)
                Dim srcRecords = srcRepo.GetAll()
                For Each r In srcRecords
                    Try
                        _repo.InsertRecord(r.Document, r.SqlText, r.Timestamp)
                        imported += 1
                    Catch
                        skipped += 1
                    End Try
                Next
            End Using
            ActualizarContador()
            CargarUltimos()
            MessageBox.Show(
                $"Importación desde ChromaDB completada:{vbCrLf}" &
                $"  ✔ {imported} registros importados{vbCrLf}" &
                $"  ⚠ {skipped} omitidos{vbCrLf}{vbCrLf}" &
                "NOTA: Los registros importados no tienen embedding vectorial." & vbCrLf &
                "Ejecuta cargar_conocimiento.py para regenerar los embeddings.",
                "Importar ChromaDB", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"Error al importar ChromaDB:{vbCrLf}{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ExportarChroma()
        If _repo Is Nothing Then Return
        If sfdChroma.ShowDialog() <> DialogResult.OK Then Return

        Dim destPath = sfdChroma.FileName
        If destPath = _repo.DbPath Then
            MessageBox.Show("No puedes exportar sobre la misma base de datos.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Copiar el SQLite completo (VACUUM INTO)
            ' Si el destino ya existe, preguntar
            If File.Exists(destPath) Then
                Dim resp = MessageBox.Show(
                    $"El archivo ya existe. ¿Sobreescribir?{vbCrLf}{destPath}",
                    "Confirmar sobreescritura", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If resp <> DialogResult.Yes Then Return
                File.Delete(destPath)
            End If

            ' VACUUM INTO crea una copia compacta de la BD sin necesidad de cerrar
            Using cmd As New Microsoft.Data.Sqlite.SqliteCommand(
                    $"VACUUM INTO '{destPath.Replace("'", "''")}'",
                    New Microsoft.Data.Sqlite.SqliteConnection($"Data Source={_repo.DbPath}"))
                cmd.Connection.Open()
                cmd.ExecuteNonQuery()
                cmd.Connection.Close()
            End Using

            ' Copiar también la carpeta de segmentos HNSW (vectores)
            Dim srcDir = Path.GetDirectoryName(_repo.DbPath)
            Dim dstDir = Path.GetDirectoryName(destPath)
            Dim hnsw = Directory.GetDirectories(srcDir) _
                       .Where(Function(d) Path.GetFileName(d).Length = 36 AndAlso
                                          Path.GetFileName(d).Contains("-")).ToList()
            For Each segDir In hnsw
                Dim segName = Path.GetFileName(segDir)
                Dim destSeg = Path.Combine(dstDir, segName)
                CopiarDirectorio(segDir, destSeg)
            Next

            SetStatus($"✔ ChromaDB exportada a {Path.GetFileName(destPath)}")
            MessageBox.Show(
                $"ChromaDB exportada correctamente.{vbCrLf}" &
                $"Destino: {destPath}{vbCrLf}{vbCrLf}" &
                "Se han copiado también los índices HNSW (vectores).",
                "Exportación ChromaDB", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"Error al exportar ChromaDB:{vbCrLf}{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Shared Sub CopiarDirectorio(src As String, dst As String)
        Directory.CreateDirectory(dst)
        For Each f In Directory.GetFiles(src)
            File.Copy(f, Path.Combine(dst, Path.GetFileName(f)), True)
        Next
        For Each d In Directory.GetDirectories(src)
            CopiarDirectorio(d, Path.Combine(dst, Path.GetFileName(d)))
        Next
    End Sub

    ' ─── Contador de tokens ───────────────────────────────────────────────────

    Private Sub ContarTokens()
        If _repo Is Nothing Then Return
        Try
            Dim todos = _repo.GetAll()
            If todos.Count = 0 Then
                MessageBox.Show("No hay registros en la base de datos.",
                                "Tokens", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Aproximación: 1 token ≈ 4 caracteres (GPT-4 style)
            Const CHARS_PER_TOKEN = 4.0

            Dim tokensPorRegistro = todos.Select(
                Function(r) CInt(Math.Ceiling((r.Document.Length + r.SqlText.Length) / CHARS_PER_TOKEN))
            ).ToList()

            Dim totalTokens As Long = tokensPorRegistro.Sum(Function(t) CLng(t))
            Dim maxTokens = tokensPorRegistro.Max()
            Dim minTokens = tokensPorRegistro.Min()
            Dim avgTokens = CDbl(totalTokens) / todos.Count

            ' Encontrar el registro más grande
            Dim maxIdx = tokensPorRegistro.IndexOf(maxTokens)
            Dim maxRecord = todos(maxIdx)
            Dim maxPreview = If(maxRecord.Document.Length > 80,
                                maxRecord.Document.Substring(0, 80) & "…",
                                maxRecord.Document)

            ' Percentiles útiles para max_sequence_length
            Dim sorted = tokensPorRegistro.OrderBy(Function(t) t).ToList()
            Dim p90 = sorted(CInt(Math.Floor(sorted.Count * 0.90)))
            Dim p95 = sorted(CInt(Math.Floor(sorted.Count * 0.95)))
            Dim p99 = sorted(CInt(Math.Floor(sorted.Count * 0.99)))

            Dim sb = New StringBuilder()
            sb.AppendLine("═══ ANÁLISIS DE TOKENS (aprox. chars/4) ═══")
            sb.AppendLine()
            sb.AppendLine($"  Registros analizados : {todos.Count}")
            sb.AppendLine($"  Total tokens en BD   : {totalTokens:N0}")
            sb.AppendLine($"  Media por registro   : {avgTokens:F0} tokens")
            sb.AppendLine($"  Mínimo               : {minTokens} tokens")
            sb.AppendLine($"  Máximo               : {maxTokens} tokens")
            sb.AppendLine()
            sb.AppendLine("─── Percentiles (útil para max_sequence_length) ───")
            sb.AppendLine($"  P90  : {p90} tokens")
            sb.AppendLine($"  P95  : {p95} tokens")
            sb.AppendLine($"  P99  : {p99} tokens")
            sb.AppendLine($"  MAX  : {maxTokens} tokens")
            sb.AppendLine()
            sb.AppendLine("─── Ejemplo más largo ───")
            sb.AppendLine($"  «{maxPreview}»")
            sb.AppendLine($"  Pregunta: {maxRecord.Document.Length} chars")
            sb.AppendLine($"  SQL:      {maxRecord.SqlText.Length} chars")
            sb.AppendLine($"  Total:    {maxTokens} tokens aprox.")
            sb.AppendLine()
            sb.AppendLine("─── Recomendación para Axolotl ───")
            sb.AppendLine($"  max_sequence_length: {NextPowerOfTwo(maxTokens)}")
            sb.AppendLine($"  (próxima potencia de 2 sobre el máximo)")
            sb.AppendLine()
            sb.AppendLine("NOTA: Estimación basada en chars/4.")
            sb.AppendLine("Para contar con el tokenizador exacto usa tiktoken en Python.")

            MessageBox.Show(sb.ToString(), "Análisis de Tokens",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"Error:{vbCrLf}{ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Shared Function NextPowerOfTwo(n As Integer) As Integer
        Dim p = 1
        Do While p < n
            p <<= 1
        Loop
        Return p
    End Function

    ' ─── Helpers ──────────────────────────────────────────────────────────────

    Private Function BuscarFilaPorId(embeddingId As String) As Integer
        For i = 0 To dgvRecords.Rows.Count - 1
            If TryCast(dgvRecords.Rows(i).Tag, String) = embeddingId Then Return i
        Next
        Return -1
    End Function

    Private Sub SetStatus(msg As String)
        lblStatus.Text = msg
        statusStrip.Refresh()
    End Sub

    ' ─── Eventos ─────────────────────────────────────────────────────────────

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        splitMain.Panel1MinSize = 300
        splitMain.Panel2MinSize = 280
        splitMain.SplitterDistance = CInt(Me.ClientSize.Width * 0.55)

        Dim defaultPath = "C:\chromadbs\conocimiento_sql\chroma.sqlite3"
        If File.Exists(defaultPath) Then
            CargarBD(defaultPath)
        Else
            LimpiarDetalle()
            For Each b In {btnGuardar, btnEliminar, btnBuscar, btnTodos, btnUltimos}
                b.Enabled = False
            Next
        End If
    End Sub

    Private Sub btnAbrirDb_Click(sender As Object, e As EventArgs) Handles btnAbrirDb.Click
        AbrirBD()
    End Sub

    Private Sub mnuAbrir_Click(sender As Object, e As EventArgs) Handles mnuAbrir.Click
        AbrirBD()
    End Sub

    Private Sub mnuSalir_Click(sender As Object, e As EventArgs) Handles mnuSalir.Click
        Me.Close()
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        BuscarTexto()
    End Sub

    Private Sub btnTodos_Click(sender As Object, e As EventArgs) Handles btnTodos.Click
        txtBuscar.Clear()
        CargarTodos()
    End Sub

    Private Sub btnUltimos_Click(sender As Object, e As EventArgs) Handles btnUltimos.Click
        txtBuscar.Clear()
        CargarUltimos()
    End Sub

    Private Sub txtBuscar_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscar.KeyDown
        If e.KeyCode = Keys.Enter Then BuscarTexto() : e.SuppressKeyPress = True
    End Sub

    ''' <summary>
    ''' FIX: Usa el Tag (EmbeddingId) para encontrar el registro correcto,
    ''' en lugar del índice de fila (que puede no coincidir tras ordenaciones).
    ''' Soporta multi-selección: muestra detalle solo con 1 fila seleccionada.
    ''' </summary>
    Private Sub dgvRecords_SelectionChanged(sender As Object, e As EventArgs) _
        Handles dgvRecords.SelectionChanged

        Dim count = dgvRecords.SelectedRows.Count
        Select Case count
            Case 0
                LimpiarDetalle()
            Case 1
                ' Buscar por Tag (EmbeddingId) — no por índice
                Dim eid = TryCast(dgvRecords.SelectedRows(0).Tag, String)
                Dim record = _currentRecords.Find(Function(r) r.EmbeddingId = eid)
                If record IsNot Nothing Then MostrarDetalle(record)
            Case Else
                ' Múltiples filas: actualizar solo el botón eliminar
                _selectedId = ""
                lblIdVal.Text = $"({count} filas seleccionadas)"
                btnEliminar.Enabled = _repo IsNot Nothing
                btnGuardar.Enabled = False
                btnLimpiar.Enabled = True
                SetStatus($"{count} filas seleccionadas — pulsa '🗑 Eliminar' para borrarlas todas")
        End Select
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        GuardarCambios()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        EliminarRegistro()
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        dgvRecords.ClearSelection()
        LimpiarDetalle()
    End Sub

    Private Sub txtPregunta_TextChanged(sender As Object, e As EventArgs) Handles txtPregunta.TextChanged
        _isDirty = True
    End Sub

    Private Sub txtSql_TextChanged(sender As Object, e As EventArgs) Handles txtSql.TextChanged
        _isDirty = True
    End Sub

    ' Menú Herramientas
    Private Sub mnuExpJsonl_Click(sender As Object, e As EventArgs) Handles mnuExpJsonl.Click
        ExportarJsonl()
    End Sub

    Private Sub mnuImpJsonl_Click(sender As Object, e As EventArgs) Handles mnuImpJsonl.Click
        ImportarJsonl()
    End Sub

    Private Sub mnuImpChroma_Click(sender As Object, e As EventArgs) Handles mnuImpChroma.Click
        ImportarChroma()
    End Sub

    Private Sub mnuExpChroma_Click(sender As Object, e As EventArgs) Handles mnuExpChroma.Click
        ExportarChroma()
    End Sub

    Private Sub mnuTokens_Click(sender As Object, e As EventArgs) Handles mnuTokens.Click
        ContarTokens()
    End Sub

    Private Sub frmMain_FormClosing(sender As Object, e As FormClosingEventArgs) _
        Handles MyBase.FormClosing
        If _isDirty Then
            Dim resp = MessageBox.Show(
                "Hay cambios sin guardar. ¿Salir de todas formas?",
                "Cambios sin guardar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If resp = DialogResult.No Then e.Cancel = True : Return
        End If
        _repo?.Dispose()
    End Sub

End Class
