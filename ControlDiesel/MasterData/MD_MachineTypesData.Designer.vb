<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MD_MachineTypesData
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MD_MachineTypesData))
        GB_MachineTypes = New GroupBox()
        DGV_DisplayData = New DataGridView()
        CBI_Edit = New DataGridViewImageColumn()
        CBI_Delete = New DataGridViewImageColumn()
        BT_Save = New Button()
        TB_ID = New TextBox()
        Label1 = New Label()
        TB_MachineTypeName = New TextBox()
        LB_Name = New Label()
        GB_MachineTypes.SuspendLayout()
        CType(DGV_DisplayData, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GB_MachineTypes
        ' 
        GB_MachineTypes.Controls.Add(DGV_DisplayData)
        GB_MachineTypes.Controls.Add(BT_Save)
        GB_MachineTypes.Controls.Add(TB_ID)
        GB_MachineTypes.Controls.Add(Label1)
        GB_MachineTypes.Controls.Add(TB_MachineTypeName)
        GB_MachineTypes.Controls.Add(LB_Name)
        GB_MachineTypes.Location = New Point(12, 12)
        GB_MachineTypes.Name = "GB_MachineTypes"
        GB_MachineTypes.Size = New Size(919, 457)
        GB_MachineTypes.TabIndex = 0
        GB_MachineTypes.TabStop = False
        GB_MachineTypes.Text = "Registro de Tipo de Maquinaria"
        ' 
        ' DGV_DisplayData
        ' 
        DGV_DisplayData.AllowUserToAddRows = False
        DGV_DisplayData.AllowUserToDeleteRows = False
        DGV_DisplayData.AllowUserToResizeRows = False
        DGV_DisplayData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DGV_DisplayData.Columns.AddRange(New DataGridViewColumn() {CBI_Edit, CBI_Delete})
        DGV_DisplayData.Dock = DockStyle.Bottom
        DGV_DisplayData.Location = New Point(3, 144)
        DGV_DisplayData.MultiSelect = False
        DGV_DisplayData.Name = "DGV_DisplayData"
        DGV_DisplayData.ReadOnly = True
        DGV_DisplayData.RowTemplate.Height = 25
        DGV_DisplayData.ScrollBars = ScrollBars.Vertical
        DGV_DisplayData.Size = New Size(913, 310)
        DGV_DisplayData.TabIndex = 12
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
        BT_Save.Location = New Point(336, 98)
        BT_Save.Name = "BT_Save"
        BT_Save.Size = New Size(94, 29)
        BT_Save.TabIndex = 2
        BT_Save.Text = "Guardar"
        BT_Save.TextAlign = ContentAlignment.MiddleRight
        BT_Save.UseVisualStyleBackColor = False
        ' 
        ' TB_ID
        ' 
        TB_ID.Location = New Point(128, 27)
        TB_ID.Name = "TB_ID"
        TB_ID.ReadOnly = True
        TB_ID.Size = New Size(302, 23)
        TB_ID.TabIndex = 0
        TB_ID.Text = "0"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(18, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(18, 15)
        Label1.TabIndex = 10
        Label1.Text = "ID"
        ' 
        ' TB_MachineTypeName
        ' 
        TB_MachineTypeName.Location = New Point(128, 59)
        TB_MachineTypeName.Name = "TB_MachineTypeName"
        TB_MachineTypeName.Size = New Size(302, 23)
        TB_MachineTypeName.TabIndex = 1
        ' 
        ' LB_Name
        ' 
        LB_Name.AutoSize = True
        LB_Name.Location = New Point(18, 63)
        LB_Name.Name = "LB_Name"
        LB_Name.Size = New Size(51, 15)
        LB_Name.TabIndex = 8
        LB_Name.Text = "Nombre"
        ' 
        ' MD_MachineTypesData
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonHighlight
        ClientSize = New Size(1105, 611)
        Controls.Add(GB_MachineTypes)
        Name = "MD_MachineTypesData"
        Text = "MD_MachineTypes"
        WindowState = FormWindowState.Maximized
        GB_MachineTypes.ResumeLayout(False)
        GB_MachineTypes.PerformLayout()
        CType(DGV_DisplayData, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GB_MachineTypes As GroupBox
    Friend WithEvents TB_ID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TB_MachineTypeName As TextBox
    Friend WithEvents LB_Name As Label
    Friend WithEvents BT_Save As Button
    Friend WithEvents DGV_DisplayData As DataGridView
    Friend WithEvents CBI_Edit As DataGridViewImageColumn
    Friend WithEvents CBI_Delete As DataGridViewImageColumn
End Class
