<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        ' ── Instanciar controles ──────────────────────────────────────────────
        Me.menuStrip        = New System.Windows.Forms.MenuStrip()
        Me.mnuArchivo       = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAbrir         = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSep1          = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuSalir         = New System.Windows.Forms.ToolStripMenuItem()

        Me.mnuHerramientas      = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuImpJsonl          = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuExpJsonl          = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSep2              = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuImpChroma         = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuExpChroma         = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSep3              = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuTokens            = New System.Windows.Forms.ToolStripMenuItem()

        Me.pnlTop           = New System.Windows.Forms.Panel()
        Me.lblDbPath        = New System.Windows.Forms.Label()
        Me.btnAbrirDb       = New System.Windows.Forms.Button()

        Me.pnlSearch        = New System.Windows.Forms.Panel()
        Me.lblBuscar        = New System.Windows.Forms.Label()
        Me.txtBuscar        = New System.Windows.Forms.TextBox()
        Me.btnBuscar        = New System.Windows.Forms.Button()
        Me.btnTodos         = New System.Windows.Forms.Button()
        Me.lblUltimos       = New System.Windows.Forms.Label()
        Me.numUltimos       = New System.Windows.Forms.NumericUpDown()
        Me.btnUltimos       = New System.Windows.Forms.Button()

        Me.splitMain        = New System.Windows.Forms.SplitContainer()
        Me.dgvRecords       = New System.Windows.Forms.DataGridView()
        Me.colNum           = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPregunta      = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSqlPreview    = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFecha         = New System.Windows.Forms.DataGridViewTextBoxColumn()

        ' Panel derecho — estructura con Dock puro
        Me.pnlDetail        = New System.Windows.Forms.Panel()
        Me.pnlButtons       = New System.Windows.Forms.Panel()   ' Dock=Bottom
        Me.btnGuardar       = New System.Windows.Forms.Button()
        Me.btnEliminar      = New System.Windows.Forms.Button()
        Me.btnLimpiar       = New System.Windows.Forms.Button()
        Me.pnlTopContent    = New System.Windows.Forms.Panel()   ' Dock=Top (ID + pregunta)
        Me.pnlIdRow         = New System.Windows.Forms.Panel()   ' Dock=Top dentro de pnlTopContent
        Me.lblIdTitle       = New System.Windows.Forms.Label()
        Me.lblIdVal         = New System.Windows.Forms.Label()
        Me.lblPregTitle     = New System.Windows.Forms.Label()   ' Dock=Top
        Me.txtPregunta      = New System.Windows.Forms.TextBox() ' Dock=Fill
        Me.lblSqlTitle      = New System.Windows.Forms.Label()   ' Dock=Top
        Me.txtSql           = New System.Windows.Forms.TextBox() ' Dock=Fill

        Me.statusStrip      = New System.Windows.Forms.StatusStrip()
        Me.lblStatus        = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblSep           = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblCount         = New System.Windows.Forms.ToolStripStatusLabel()

        Me.ofd          = New System.Windows.Forms.OpenFileDialog()
        Me.ofdJsonl     = New System.Windows.Forms.OpenFileDialog()
        Me.sfdJsonl     = New System.Windows.Forms.SaveFileDialog()
        Me.ofdChroma    = New System.Windows.Forms.OpenFileDialog()
        Me.sfdChroma    = New System.Windows.Forms.SaveFileDialog()

        ' ── SuspendLayout ────────────────────────────────────────────────────
        Me.menuStrip.SuspendLayout()
        Me.pnlTop.SuspendLayout()
        Me.pnlSearch.SuspendLayout()
        CType(Me.numUltimos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.splitMain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitMain.Panel1.SuspendLayout()
        Me.splitMain.Panel2.SuspendLayout()
        Me.splitMain.SuspendLayout()
        CType(Me.dgvRecords, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDetail.SuspendLayout()
        Me.pnlButtons.SuspendLayout()
        Me.pnlTopContent.SuspendLayout()
        Me.pnlIdRow.SuspendLayout()
        Me.statusStrip.SuspendLayout()
        Me.SuspendLayout()

        ' ── MenuStrip ────────────────────────────────────────────────────────
        Me.menuStrip.Items.AddRange({Me.mnuArchivo, Me.mnuHerramientas})
        Me.menuStrip.Location = New System.Drawing.Point(0, 0)
        Me.menuStrip.Name = "menuStrip"
        Me.menuStrip.Size = New System.Drawing.Size(1100, 24)

        Me.mnuArchivo.DropDownItems.AddRange({Me.mnuAbrir, Me.mnuSep1, Me.mnuSalir})
        Me.mnuArchivo.Name = "mnuArchivo"
        Me.mnuArchivo.Text = "&Archivo"

        Me.mnuAbrir.Name = "mnuAbrir"
        Me.mnuAbrir.Text = "&Abrir base de datos ChromaDB..."
        Me.mnuAbrir.ShortcutKeys = System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.O

        Me.mnuSep1.Name = "mnuSep1"

        Me.mnuSalir.Name = "mnuSalir"
        Me.mnuSalir.Text = "&Salir"
        Me.mnuSalir.ShortcutKeys = System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.F4

        ' Menú Herramientas
        Me.mnuHerramientas.DropDownItems.AddRange({
            Me.mnuImpJsonl, Me.mnuExpJsonl,
            Me.mnuSep2,
            Me.mnuImpChroma, Me.mnuExpChroma,
            Me.mnuSep3,
            Me.mnuTokens})
        Me.mnuHerramientas.Name = "mnuHerramientas"
        Me.mnuHerramientas.Text = "&Herramientas"

        Me.mnuImpJsonl.Name = "mnuImpJsonl"
        Me.mnuImpJsonl.Text = "Importar desde JSONL..."
        Me.mnuImpJsonl.ShortcutKeys = System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.I

        Me.mnuExpJsonl.Name = "mnuExpJsonl"
        Me.mnuExpJsonl.Text = "Exportar a JSONL..."
        Me.mnuExpJsonl.ShortcutKeys = System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.E

        Me.mnuSep2.Name = "mnuSep2"

        Me.mnuImpChroma.Name = "mnuImpChroma"
        Me.mnuImpChroma.Text = "Importar desde otra ChromaDB..."

        Me.mnuExpChroma.Name = "mnuExpChroma"
        Me.mnuExpChroma.Text = "Exportar/copiar a ChromaDB..."

        Me.mnuSep3.Name = "mnuSep3"

        Me.mnuTokens.Name = "mnuTokens"
        Me.mnuTokens.Text = "Contar tokens de la BD..."
        Me.mnuTokens.ShortcutKeys = System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.T

        ' ── pnlTop ───────────────────────────────────────────────────────────
        Me.pnlTop.BackColor = System.Drawing.Color.FromArgb(240, 240, 245)
        Me.pnlTop.Controls.Add(Me.btnAbrirDb)
        Me.pnlTop.Controls.Add(Me.lblDbPath)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Height = 38
        Me.pnlTop.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)

        Me.btnAbrirDb.Text = "📂 Abrir BD..."
        Me.btnAbrirDb.Location = New System.Drawing.Point(6, 6)
        Me.btnAbrirDb.Size = New System.Drawing.Size(110, 26)
        Me.btnAbrirDb.FlatStyle = System.Windows.Forms.FlatStyle.Flat

        Me.lblDbPath.AutoSize = False
        Me.lblDbPath.Text = "(ninguna base de datos abierta)"
        Me.lblDbPath.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.lblDbPath.Location = New System.Drawing.Point(122, 10)
        Me.lblDbPath.Size = New System.Drawing.Size(960, 18)
        Me.lblDbPath.Font = New System.Drawing.Font("Consolas", 8.25F)

        ' ── pnlSearch ────────────────────────────────────────────────────────
        Me.pnlSearch.BackColor = System.Drawing.Color.FromArgb(250, 250, 252)
        Me.pnlSearch.Controls.Add(Me.lblBuscar)
        Me.pnlSearch.Controls.Add(Me.txtBuscar)
        Me.pnlSearch.Controls.Add(Me.btnBuscar)
        Me.pnlSearch.Controls.Add(Me.btnTodos)
        Me.pnlSearch.Controls.Add(Me.lblUltimos)
        Me.pnlSearch.Controls.Add(Me.numUltimos)
        Me.pnlSearch.Controls.Add(Me.btnUltimos)
        Me.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSearch.Height = 40
        Me.pnlSearch.Padding = New System.Windows.Forms.Padding(6, 5, 6, 5)

        Me.lblBuscar.AutoSize = True
        Me.lblBuscar.Text = "Buscar:"
        Me.lblBuscar.Location = New System.Drawing.Point(8, 11)

        Me.txtBuscar.Location = New System.Drawing.Point(62, 7)
        Me.txtBuscar.Size = New System.Drawing.Size(380, 23)
        Me.txtBuscar.PlaceholderText = "Texto a buscar en preguntas..."

        Me.btnBuscar.Text = "🔍 Buscar"
        Me.btnBuscar.Location = New System.Drawing.Point(448, 6)
        Me.btnBuscar.Size = New System.Drawing.Size(90, 26)
        Me.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat

        Me.btnTodos.Text = "Todos"
        Me.btnTodos.Location = New System.Drawing.Point(544, 6)
        Me.btnTodos.Size = New System.Drawing.Size(70, 26)
        Me.btnTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat

        Me.lblUltimos.AutoSize = True
        Me.lblUltimos.Text = "  Últimos:"
        Me.lblUltimos.Location = New System.Drawing.Point(626, 11)

        Me.numUltimos.Location = New System.Drawing.Point(700, 7)
        Me.numUltimos.Size = New System.Drawing.Size(60, 23)
        Me.numUltimos.Minimum = 1
        Me.numUltimos.Maximum = 1000
        Me.numUltimos.Value = 30

        Me.btnUltimos.Text = "Ver"
        Me.btnUltimos.Location = New System.Drawing.Point(766, 6)
        Me.btnUltimos.Size = New System.Drawing.Size(55, 26)
        Me.btnUltimos.FlatStyle = System.Windows.Forms.FlatStyle.Flat

        ' ── splitMain ────────────────────────────────────────────────────────
        Me.splitMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.splitMain.Orientation = System.Windows.Forms.Orientation.Vertical

        ' ── dgvRecords (panel izquierdo del split) ────────────────────────────
        Me.dgvRecords.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRecords.AllowUserToAddRows = False
        Me.dgvRecords.AllowUserToDeleteRows = False
        Me.dgvRecords.ReadOnly = True
        Me.dgvRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRecords.MultiSelect = True
        Me.dgvRecords.RowHeadersVisible = False
        Me.dgvRecords.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.None
        Me.dgvRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRecords.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRecords.BackgroundColor = System.Drawing.SystemColors.Window
        Me.dgvRecords.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 120, 215)
        Me.dgvRecords.RowTemplate.Height = 22
        Me.dgvRecords.Font = New System.Drawing.Font("Segoe UI", 8.5F)

        Me.colNum.Name = "colNum"
        Me.colNum.HeaderText = "#"
        Me.colNum.Width = 40
        Me.colNum.MinimumWidth = 30
        Me.colNum.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colNum.DefaultCellStyle.ForeColor = System.Drawing.Color.Gray

        Me.colPregunta.Name = "colPregunta"
        Me.colPregunta.HeaderText = "Pregunta"
        Me.colPregunta.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colPregunta.MinimumWidth = 150

        Me.colSqlPreview.Name = "colSqlPreview"
        Me.colSqlPreview.HeaderText = "SQL (vista previa)"
        Me.colSqlPreview.Width = 160
        Me.colSqlPreview.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(60, 100, 160)
        Me.colSqlPreview.DefaultCellStyle.Font = New System.Drawing.Font("Consolas", 7.5F)

        Me.colFecha.Name = "colFecha"
        Me.colFecha.HeaderText = "Fecha"
        Me.colFecha.Width = 120

        Me.dgvRecords.Columns.AddRange({Me.colNum, Me.colPregunta,
                                         Me.colSqlPreview, Me.colFecha})
        Me.splitMain.Panel1.Controls.Add(Me.dgvRecords)

        ' ── Panel derecho: layout Dock puro ───────────────────────────────────
        '
        ' El orden en que se añaden controles a pnlDetail determina el Dock:
        '   [0] pnlButtons  → Dock=Bottom  → siempre visible en la parte baja
        '   [1] pnlTopContent→ Dock=Top    → ID + Pregunta arriba del todo
        '   [2] lblSqlTitle → Dock=Top    → etiqueta SQL justo debajo
        '   [3] txtSql      → Dock=Fill   → ocupa el espacio restante

        ' -- pnlButtons (añadido PRIMERO para asegurar Dock=Bottom) ------------
        Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlButtons.Height = 44
        Me.pnlButtons.BackColor = System.Drawing.Color.FromArgb(245, 245, 248)
        Me.pnlButtons.Padding = New System.Windows.Forms.Padding(6, 7, 6, 6)
        Me.pnlButtons.Controls.Add(Me.btnGuardar)
        Me.pnlButtons.Controls.Add(Me.btnEliminar)
        Me.pnlButtons.Controls.Add(Me.btnLimpiar)

        Me.btnGuardar.Text = "💾 Guardar"
        Me.btnGuardar.Location = New System.Drawing.Point(6, 7)
        Me.btnGuardar.Size = New System.Drawing.Size(110, 28)
        Me.btnGuardar.BackColor = System.Drawing.Color.FromArgb(0, 120, 215)
        Me.btnGuardar.ForeColor = System.Drawing.Color.White
        Me.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardar.FlatAppearance.BorderSize = 0
        Me.btnGuardar.Font = New System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold)

        Me.btnEliminar.Text = "🗑 Eliminar"
        Me.btnEliminar.Location = New System.Drawing.Point(122, 7)
        Me.btnEliminar.Size = New System.Drawing.Size(100, 28)
        Me.btnEliminar.BackColor = System.Drawing.Color.FromArgb(196, 43, 28)
        Me.btnEliminar.ForeColor = System.Drawing.Color.White
        Me.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEliminar.FlatAppearance.BorderSize = 0

        Me.btnLimpiar.Text = "✕ Deseleccionar"
        Me.btnLimpiar.Location = New System.Drawing.Point(228, 7)
        Me.btnLimpiar.Size = New System.Drawing.Size(120, 28)
        Me.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat

        ' -- pnlTopContent: fila ID + fila Pregunta (Dock=Top, altura fija) ---
        Me.pnlTopContent.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTopContent.Height = 142
        Me.pnlTopContent.Padding = New System.Windows.Forms.Padding(6, 4, 6, 0)

        '   pnlIdRow (Dock=Top dentro de pnlTopContent)
        Me.pnlIdRow.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlIdRow.Height = 26
        Me.pnlIdRow.Controls.Add(Me.lblIdTitle)
        Me.pnlIdRow.Controls.Add(Me.lblIdVal)

        Me.lblIdTitle.AutoSize = True
        Me.lblIdTitle.Font = New System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold)
        Me.lblIdTitle.Text = "ID:"
        Me.lblIdTitle.Location = New System.Drawing.Point(0, 5)

        Me.lblIdVal.AutoSize = False
        Me.lblIdVal.Font = New System.Drawing.Font("Consolas", 7.5F)
        Me.lblIdVal.ForeColor = System.Drawing.Color.Gray
        Me.lblIdVal.Text = ""
        Me.lblIdVal.Location = New System.Drawing.Point(24, 6)
        Me.lblIdVal.Size = New System.Drawing.Size(440, 16)

        '   lblPregTitle (Dock=Top dentro de pnlTopContent)
        Me.lblPregTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblPregTitle.Height = 22
        Me.lblPregTitle.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold)
        Me.lblPregTitle.Text = "Pregunta:"
        Me.lblPregTitle.Padding = New System.Windows.Forms.Padding(0, 4, 0, 0)

        '   txtPregunta (Dock=Fill dentro de pnlTopContent)
        Me.txtPregunta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtPregunta.Multiline = True
        Me.txtPregunta.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtPregunta.Font = New System.Drawing.Font("Segoe UI", 9F)

        ' Añadir a pnlTopContent en orden (Top primero, Fill al final)
        Me.pnlTopContent.Controls.Add(Me.txtPregunta)    ' Fill → ocupa lo que quede
        Me.pnlTopContent.Controls.Add(Me.lblPregTitle)   ' Top → encima del txtPregunta
        Me.pnlTopContent.Controls.Add(Me.pnlIdRow)       ' Top → el más arriba

        ' -- lblSqlTitle (Dock=Top en pnlDetail) ------------------------------
        Me.lblSqlTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblSqlTitle.Height = 22
        Me.lblSqlTitle.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold)
        Me.lblSqlTitle.Text = "SQL:"
        Me.lblSqlTitle.Padding = New System.Windows.Forms.Padding(6, 4, 0, 0)

        ' -- txtSql (Dock=Fill en pnlDetail) ----------------------------------
        Me.txtSql.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtSql.Multiline = True
        Me.txtSql.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtSql.WordWrap = False
        Me.txtSql.Font = New System.Drawing.Font("Consolas", 9F)

        ' -- Ensamblar pnlDetail (orden = prioridad de Dock) ------------------
        Me.pnlDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDetail.Controls.Add(Me.txtSql)         ' [0] Fill → espacio restante
        Me.pnlDetail.Controls.Add(Me.lblSqlTitle)    ' [1] Top  → encima del txtSql
        Me.pnlDetail.Controls.Add(Me.pnlTopContent)  ' [2] Top  → encima del lblSqlTitle
        Me.pnlDetail.Controls.Add(Me.pnlButtons)     ' [3] Bottom → siempre abajo

        Me.splitMain.Panel2.Controls.Add(Me.pnlDetail)

        ' ── StatusStrip ──────────────────────────────────────────────────────
        Me.statusStrip.Items.AddRange({Me.lblStatus, Me.lblSep, Me.lblCount})

        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Text = "Abra una base de datos ChromaDB para comenzar."
        Me.lblStatus.Spring = True
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft

        Me.lblSep.Name = "lblSep"
        Me.lblSep.Text = " | "

        Me.lblCount.Name = "lblCount"
        Me.lblCount.Text = "0 registros"
        Me.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight

        ' ── Diálogos de archivo ───────────────────────────────────────────────
        Me.ofd.Filter = "ChromaDB SQLite|chroma.sqlite3|Todos los archivos|*.*"
        Me.ofd.Title = "Abrir base de datos ChromaDB"

        Me.ofdJsonl.Filter = "JSONL|*.jsonl|JSON Lines|*.json|Todos los archivos|*.*"
        Me.ofdJsonl.Title = "Importar desde JSONL"

        Me.sfdJsonl.Filter = "JSONL|*.jsonl|Todos los archivos|*.*"
        Me.sfdJsonl.Title = "Exportar a JSONL"
        Me.sfdJsonl.DefaultExt = "jsonl"
        Me.sfdJsonl.FileName = "chromadb_export.jsonl"

        Me.ofdChroma.Filter = "ChromaDB SQLite|chroma.sqlite3|Todos los archivos|*.*"
        Me.ofdChroma.Title = "Importar desde otra ChromaDB (selecciona chroma.sqlite3)"

        Me.sfdChroma.Filter = "ChromaDB SQLite|chroma.sqlite3|Todos los archivos|*.*"
        Me.sfdChroma.Title = "Exportar/copiar ChromaDB a..."
        Me.sfdChroma.DefaultExt = "sqlite3"
        Me.sfdChroma.FileName = "chroma.sqlite3"

        ' ── frmMain ───────────────────────────────────────────────────────────
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7F, 15F)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1100, 680)
        Me.MinimumSize = New System.Drawing.Size(820, 500)
        Me.Controls.Add(Me.splitMain)
        Me.Controls.Add(Me.pnlSearch)
        Me.Controls.Add(Me.pnlTop)
        Me.Controls.Add(Me.menuStrip)
        Me.Controls.Add(Me.statusStrip)
        Me.MainMenuStrip = Me.menuStrip
        Me.Text = "ChromaDB Editor — ERP SQL Knowledge Base"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen

        ' ── ResumeLayout ──────────────────────────────────────────────────────
        Me.menuStrip.ResumeLayout(False)
        Me.menuStrip.PerformLayout()
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.pnlSearch.ResumeLayout(False)
        Me.pnlSearch.PerformLayout()
        CType(Me.numUltimos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitMain.Panel1.ResumeLayout(False)
        Me.splitMain.Panel2.ResumeLayout(False)
        CType(Me.splitMain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitMain.ResumeLayout(False)
        CType(Me.dgvRecords, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlIdRow.ResumeLayout(False)
        Me.pnlIdRow.PerformLayout()
        Me.pnlTopContent.ResumeLayout(False)
        Me.pnlTopContent.PerformLayout()
        Me.pnlButtons.ResumeLayout(False)
        Me.pnlDetail.ResumeLayout(False)
        Me.statusStrip.ResumeLayout(False)
        Me.statusStrip.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    ' ── Declaraciones de controles ────────────────────────────────────────────
    Friend WithEvents menuStrip        As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuArchivo       As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuAbrir         As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSep1          As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuSalir         As System.Windows.Forms.ToolStripMenuItem

    Friend WithEvents pnlTop           As System.Windows.Forms.Panel
    Friend WithEvents lblDbPath        As System.Windows.Forms.Label
    Friend WithEvents btnAbrirDb       As System.Windows.Forms.Button

    Friend WithEvents pnlSearch        As System.Windows.Forms.Panel
    Friend WithEvents lblBuscar        As System.Windows.Forms.Label
    Friend WithEvents txtBuscar        As System.Windows.Forms.TextBox
    Friend WithEvents btnBuscar        As System.Windows.Forms.Button
    Friend WithEvents btnTodos         As System.Windows.Forms.Button
    Friend WithEvents lblUltimos       As System.Windows.Forms.Label
    Friend WithEvents numUltimos       As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnUltimos       As System.Windows.Forms.Button

    Friend WithEvents splitMain        As System.Windows.Forms.SplitContainer
    Friend WithEvents dgvRecords       As System.Windows.Forms.DataGridView
    Friend WithEvents colNum           As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colPregunta      As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colSqlPreview    As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFecha         As System.Windows.Forms.DataGridViewTextBoxColumn

    Friend WithEvents pnlDetail        As System.Windows.Forms.Panel
    Friend WithEvents pnlButtons       As System.Windows.Forms.Panel
    Friend WithEvents btnGuardar       As System.Windows.Forms.Button
    Friend WithEvents btnEliminar      As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar       As System.Windows.Forms.Button
    Friend WithEvents pnlTopContent    As System.Windows.Forms.Panel
    Friend WithEvents pnlIdRow         As System.Windows.Forms.Panel
    Friend WithEvents lblIdTitle       As System.Windows.Forms.Label
    Friend WithEvents lblIdVal         As System.Windows.Forms.Label
    Friend WithEvents lblPregTitle     As System.Windows.Forms.Label
    Friend WithEvents txtPregunta      As System.Windows.Forms.TextBox
    Friend WithEvents lblSqlTitle      As System.Windows.Forms.Label
    Friend WithEvents txtSql           As System.Windows.Forms.TextBox

    Friend WithEvents statusStrip      As System.Windows.Forms.StatusStrip
    Friend WithEvents lblStatus        As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblSep           As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblCount         As System.Windows.Forms.ToolStripStatusLabel

    Friend ofd          As System.Windows.Forms.OpenFileDialog
    Friend ofdJsonl     As System.Windows.Forms.OpenFileDialog
    Friend sfdJsonl     As System.Windows.Forms.SaveFileDialog
    Friend ofdChroma    As System.Windows.Forms.OpenFileDialog
    Friend sfdChroma    As System.Windows.Forms.SaveFileDialog

    Friend WithEvents mnuHerramientas  As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuImpJsonl      As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuExpJsonl      As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSep2          As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuImpChroma     As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuExpChroma     As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSep3          As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuTokens        As System.Windows.Forms.ToolStripMenuItem

End Class
