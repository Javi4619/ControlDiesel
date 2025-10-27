<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MD_MachinesData
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MD_MachinesData))
        GB_Machines = New GroupBox()
        Num_METAX = New NumericUpDown()
        Label3 = New Label()
        NUD_CurrentContador = New NumericUpDown()
        Label2 = New Label()
        CB_CounterX = New CheckBox()
        CB_MachineControlType = New ComboBox()
        CB_MachineType = New ComboBox()
        TB_ID = New TextBox()
        Label1 = New Label()
        DGV_DisplayData = New DataGridView()
        CBI_Edit = New DataGridViewImageColumn()
        CBI_Delete = New DataGridViewImageColumn()
        BT_Save = New Button()
        LB_AM = New Label()
        LB_AP = New Label()
        TB_MachineName = New TextBox()
        LB_Name = New Label()
        btnReport = New Button()
        GB_Machines.SuspendLayout()
        CType(Num_METAX, ComponentModel.ISupportInitialize).BeginInit()
        CType(NUD_CurrentContador, ComponentModel.ISupportInitialize).BeginInit()
        CType(DGV_DisplayData, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GB_Machines
        ' 
        GB_Machines.Controls.Add(btnReport)
        GB_Machines.Controls.Add(Num_METAX)
        GB_Machines.Controls.Add(Label3)
        GB_Machines.Controls.Add(NUD_CurrentContador)
        GB_Machines.Controls.Add(Label2)
        GB_Machines.Controls.Add(CB_CounterX)
        GB_Machines.Controls.Add(CB_MachineControlType)
        GB_Machines.Controls.Add(CB_MachineType)
        GB_Machines.Controls.Add(TB_ID)
        GB_Machines.Controls.Add(Label1)
        GB_Machines.Controls.Add(DGV_DisplayData)
        GB_Machines.Controls.Add(BT_Save)
        GB_Machines.Controls.Add(LB_AM)
        GB_Machines.Controls.Add(LB_AP)
        GB_Machines.Controls.Add(TB_MachineName)
        GB_Machines.Controls.Add(LB_Name)
        GB_Machines.Location = New Point(12, 12)
        GB_Machines.Name = "GB_Machines"
        GB_Machines.Size = New Size(1287, 618)
        GB_Machines.TabIndex = 1
        GB_Machines.TabStop = False
        GB_Machines.Text = "Registro de Operadores"
        ' 
        ' Num_METAX
        ' 
        Num_METAX.DecimalPlaces = 2
        Num_METAX.Location = New Point(555, 22)
        Num_METAX.Maximum = New Decimal(New Integer() {1661992959, 1808227885, 5, 0})
        Num_METAX.Name = "Num_METAX"
        Num_METAX.Size = New Size(302, 23)
        Num_METAX.TabIndex = 12
        Num_METAX.ThousandsSeparator = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(515, 25)
        Label3.Name = "Label3"
        Label3.Size = New Size(34, 15)
        Label3.TabIndex = 11
        Label3.Text = "Meta"
        ' 
        ' NUD_CurrentContador
        ' 
        NUD_CurrentContador.DecimalPlaces = 2
        NUD_CurrentContador.Location = New Point(166, 153)
        NUD_CurrentContador.Maximum = New Decimal(New Integer() {1661992959, 1808227885, 5, 0})
        NUD_CurrentContador.Name = "NUD_CurrentContador"
        NUD_CurrentContador.Size = New Size(302, 23)
        NUD_CurrentContador.TabIndex = 4
        NUD_CurrentContador.ThousandsSeparator = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(24, 161)
        Label2.Name = "Label2"
        Label2.Size = New Size(138, 15)
        Label2.TabIndex = 10
        Label2.Text = "Valor actual del contador"
        ' 
        ' CB_CounterX
        ' 
        CB_CounterX.AutoSize = True
        CB_CounterX.Location = New Point(33, 199)
        CB_CounterX.Name = "CB_CounterX"
        CB_CounterX.Size = New Size(150, 19)
        CB_CounterX.TabIndex = 5
        CB_CounterX.Text = "¿Cuenta con Contador?"
        CB_CounterX.UseVisualStyleBackColor = True
        ' 
        ' CB_MachineControlType
        ' 
        CB_MachineControlType.FormattingEnabled = True
        CB_MachineControlType.Location = New Point(166, 119)
        CB_MachineControlType.Name = "CB_MachineControlType"
        CB_MachineControlType.Size = New Size(302, 23)
        CB_MachineControlType.TabIndex = 3
        ' 
        ' CB_MachineType
        ' 
        CB_MachineType.FormattingEnabled = True
        CB_MachineType.Location = New Point(166, 88)
        CB_MachineType.Name = "CB_MachineType"
        CB_MachineType.Size = New Size(302, 23)
        CB_MachineType.TabIndex = 2
        ' 
        ' TB_ID
        ' 
        TB_ID.Location = New Point(166, 22)
        TB_ID.Name = "TB_ID"
        TB_ID.ReadOnly = True
        TB_ID.Size = New Size(302, 23)
        TB_ID.TabIndex = 0
        TB_ID.Text = "0"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(24, 28)
        Label1.Name = "Label1"
        Label1.Size = New Size(18, 15)
        Label1.TabIndex = 6
        Label1.Text = "ID"
        ' 
        ' DGV_DisplayData
        ' 
        DGV_DisplayData.AllowUserToAddRows = False
        DGV_DisplayData.AllowUserToDeleteRows = False
        DGV_DisplayData.AllowUserToResizeRows = False
        DGV_DisplayData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DGV_DisplayData.Columns.AddRange(New DataGridViewColumn() {CBI_Edit, CBI_Delete})
        DGV_DisplayData.Dock = DockStyle.Bottom
        DGV_DisplayData.Location = New Point(3, 266)
        DGV_DisplayData.MultiSelect = False
        DGV_DisplayData.Name = "DGV_DisplayData"
        DGV_DisplayData.ReadOnly = True
        DGV_DisplayData.RowTemplate.Height = 25
        DGV_DisplayData.ScrollBars = ScrollBars.Vertical
        DGV_DisplayData.Size = New Size(1281, 349)
        DGV_DisplayData.TabIndex = 5
        ' 
        ' CBI_Edit
        ' 
        CBI_Edit.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        CBI_Edit.HeaderText = ""
        CBI_Edit.Image = CType(resources.GetObject("CBI_Edit.Image"), Image)
        CBI_Edit.Name = "CBI_Edit"
        CBI_Edit.ReadOnly = True
        CBI_Edit.ToolTipText = "Editar"
        CBI_Edit.Width = 5
        ' 
        ' CBI_Delete
        ' 
        CBI_Delete.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        CBI_Delete.HeaderText = ""
        CBI_Delete.Image = CType(resources.GetObject("CBI_Delete.Image"), Image)
        CBI_Delete.Name = "CBI_Delete"
        CBI_Delete.ReadOnly = True
        CBI_Delete.ToolTipText = "Eliminar"
        CBI_Delete.Width = 5
        ' 
        ' BT_Save
        ' 
        BT_Save.BackColor = SystemColors.ButtonFace
        BT_Save.Image = My.Resources.Resources.save_icon
        BT_Save.ImageAlign = ContentAlignment.MiddleLeft
        BT_Save.Location = New Point(342, 216)
        BT_Save.Name = "BT_Save"
        BT_Save.Size = New Size(94, 29)
        BT_Save.TabIndex = 4
        BT_Save.Text = "Guardar"
        BT_Save.TextAlign = ContentAlignment.MiddleRight
        BT_Save.UseVisualStyleBackColor = False
        ' 
        ' LB_AM
        ' 
        LB_AM.AutoSize = True
        LB_AM.Location = New Point(24, 124)
        LB_AM.Name = "LB_AM"
        LB_AM.Size = New Size(99, 15)
        LB_AM.TabIndex = 3
        LB_AM.Text = "Tipo de Contador"
        ' 
        ' LB_AP
        ' 
        LB_AP.AutoSize = True
        LB_AP.Location = New Point(24, 92)
        LB_AP.Name = "LB_AP"
        LB_AP.Size = New Size(109, 15)
        LB_AP.TabIndex = 2
        LB_AP.Text = "Tipo de Maquinaria"
        ' 
        ' TB_MachineName
        ' 
        TB_MachineName.Location = New Point(166, 54)
        TB_MachineName.Name = "TB_MachineName"
        TB_MachineName.Size = New Size(302, 23)
        TB_MachineName.TabIndex = 1
        ' 
        ' LB_Name
        ' 
        LB_Name.AutoSize = True
        LB_Name.Location = New Point(24, 60)
        LB_Name.Name = "LB_Name"
        LB_Name.Size = New Size(51, 15)
        LB_Name.TabIndex = 0
        LB_Name.Text = "Nombre"
        ' 
        ' btnReport
        ' 
        btnReport.Location = New Point(474, 219)
        btnReport.Name = "btnReport"
        btnReport.Size = New Size(75, 23)
        btnReport.TabIndex = 13
        btnReport.Text = "Reporte"
        btnReport.UseVisualStyleBackColor = True
        ' 
        ' MD_MachinesData
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonHighlight
        ClientSize = New Size(1490, 654)
        Controls.Add(GB_Machines)
        Name = "MD_MachinesData"
        Text = "MD_MachinesData"
        WindowState = FormWindowState.Maximized
        GB_Machines.ResumeLayout(False)
        GB_Machines.PerformLayout()
        CType(Num_METAX, ComponentModel.ISupportInitialize).EndInit()
        CType(NUD_CurrentContador, ComponentModel.ISupportInitialize).EndInit()
        CType(DGV_DisplayData, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GB_Machines As GroupBox
    Friend WithEvents TB_ID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents DGV_DisplayData As DataGridView
    Friend WithEvents CBI_Edit As DataGridViewImageColumn
    Friend WithEvents CBI_Delete As DataGridViewImageColumn
    Friend WithEvents BT_Save As Button
    Friend WithEvents LB_AM As Label
    Friend WithEvents LB_AP As Label
    Friend WithEvents TB_MachineName As TextBox
    Friend WithEvents LB_Name As Label
    Friend WithEvents CB_MachineType As ComboBox
    Friend WithEvents CB_MachineControlType As ComboBox
    Friend WithEvents CB_CounterX As CheckBox
    Friend WithEvents Label2 As Label
    Friend WithEvents NUD_CurrentContador As NumericUpDown
    Friend WithEvents Label3 As Label
    Friend WithEvents Num_METAX As NumericUpDown
    Friend WithEvents btnReport As Button
End Class
