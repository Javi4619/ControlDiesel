<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MD_OperatorsData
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MD_OperatorsData))
        GB_Operators = New GroupBox()
        TB_ID = New TextBox()
        Label1 = New Label()
        DGV_DisplayData = New DataGridView()
        CBI_Edit = New DataGridViewImageColumn()
        CBI_Delete = New DataGridViewImageColumn()
        BT_Save = New Button()
        LB_AM = New Label()
        LB_AP = New Label()
        TB_OpSelast = New TextBox()
        TB_OpLastName = New TextBox()
        TB_OperName = New TextBox()
        LB_Name = New Label()
        Label2 = New Label()
        txtNickN = New TextBox()
        GB_Operators.SuspendLayout()
        CType(DGV_DisplayData, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GB_Operators
        ' 
        GB_Operators.Controls.Add(txtNickN)
        GB_Operators.Controls.Add(Label2)
        GB_Operators.Controls.Add(TB_ID)
        GB_Operators.Controls.Add(Label1)
        GB_Operators.Controls.Add(DGV_DisplayData)
        GB_Operators.Controls.Add(BT_Save)
        GB_Operators.Controls.Add(LB_AM)
        GB_Operators.Controls.Add(LB_AP)
        GB_Operators.Controls.Add(TB_OpSelast)
        GB_Operators.Controls.Add(TB_OpLastName)
        GB_Operators.Controls.Add(TB_OperName)
        GB_Operators.Controls.Add(LB_Name)
        GB_Operators.Location = New Point(12, 12)
        GB_Operators.Name = "GB_Operators"
        GB_Operators.Size = New Size(659, 625)
        GB_Operators.TabIndex = 0
        GB_Operators.TabStop = False
        GB_Operators.Text = "Registro de Operadores"
        ' 
        ' TB_ID
        ' 
        TB_ID.Location = New Point(134, 24)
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
        DGV_DisplayData.Location = New Point(3, 273)
        DGV_DisplayData.MultiSelect = False
        DGV_DisplayData.Name = "DGV_DisplayData"
        DGV_DisplayData.ReadOnly = True
        DGV_DisplayData.RowTemplate.Height = 25
        DGV_DisplayData.ScrollBars = ScrollBars.Vertical
        DGV_DisplayData.Size = New Size(653, 349)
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
        BT_Save.Location = New Point(342, 238)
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
        LB_AM.Text = "Apellido Materno"
        ' 
        ' LB_AP
        ' 
        LB_AP.AutoSize = True
        LB_AP.Location = New Point(26, 92)
        LB_AP.Name = "LB_AP"
        LB_AP.Size = New Size(95, 15)
        LB_AP.TabIndex = 2
        LB_AP.Text = "Apellido Paterno"
        ' 
        ' TB_OpSelast
        ' 
        TB_OpSelast.Location = New Point(134, 120)
        TB_OpSelast.Name = "TB_OpSelast"
        TB_OpSelast.Size = New Size(302, 23)
        TB_OpSelast.TabIndex = 3
        ' 
        ' TB_OpLastName
        ' 
        TB_OpLastName.Location = New Point(134, 88)
        TB_OpLastName.Name = "TB_OpLastName"
        TB_OpLastName.Size = New Size(302, 23)
        TB_OpLastName.TabIndex = 2
        ' 
        ' TB_OperName
        ' 
        TB_OperName.Location = New Point(134, 56)
        TB_OperName.Name = "TB_OperName"
        TB_OperName.Size = New Size(302, 23)
        TB_OperName.TabIndex = 1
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
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(24, 164)
        Label2.Name = "Label2"
        Label2.Size = New Size(63, 15)
        Label2.TabIndex = 7
        Label2.Text = "NickName"
        ' 
        ' txtNickN
        ' 
        txtNickN.Location = New Point(134, 156)
        txtNickN.Name = "txtNickN"
        txtNickN.Size = New Size(302, 23)
        txtNickN.TabIndex = 8
        ' 
        ' MD_OperatorsData
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonHighlight
        ClientSize = New Size(1237, 649)
        Controls.Add(GB_Operators)
        Name = "MD_OperatorsData"
        Text = "MD_OperatorsData"
        WindowState = FormWindowState.Maximized
        GB_Operators.ResumeLayout(False)
        GB_Operators.PerformLayout()
        CType(DGV_DisplayData, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GB_Operators As GroupBox
    Friend WithEvents LB_Name As Label
    Friend WithEvents LB_AP As Label
    Friend WithEvents TB_OperName As TextBox
    Friend WithEvents LB_AM As Label
    Friend WithEvents TB_OpSelast As TextBox
    Friend WithEvents TB_OpLastName As TextBox
    Friend WithEvents BT_Save As Button
    Friend WithEvents DGV_DisplayData As DataGridView
    Friend WithEvents TB_ID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents CBI_Edit As DataGridViewImageColumn
    Friend WithEvents CBI_Delete As DataGridViewImageColumn
    Friend WithEvents txtNickN As TextBox
    Friend WithEvents Label2 As Label
End Class
