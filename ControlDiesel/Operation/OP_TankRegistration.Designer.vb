<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OP_TankRegistration
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        GB_MainFields = New GroupBox()
        GroupBox1 = New GroupBox()
        RBMovil = New RadioButton()
        RB_SecondaryTank = New RadioButton()
        RB_MainTank = New RadioButton()
        TB_LitersBalance = New TextBox()
        LB_LitersBalance = New Label()
        TB_Comment = New TextBox()
        LB_Comment = New Label()
        DGV_DisplayTankInformation = New DataGridView()
        BT_SaveTank = New Button()
        TB_LitersCounter = New TextBox()
        LB_LitersCounter = New Label()
        TB_TotalLoadQuantity = New TextBox()
        LB_TotalLoadQuantity = New Label()
        DTP_TankDate = New DateTimePicker()
        LB_TankDate = New Label()
        Edit = New DataGridViewImageColumn()
        Delete = New DataGridViewImageColumn()
        GB_MainFields.SuspendLayout()
        GroupBox1.SuspendLayout()
        CType(DGV_DisplayTankInformation, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GB_MainFields
        ' 
        GB_MainFields.Controls.Add(GroupBox1)
        GB_MainFields.Controls.Add(TB_LitersBalance)
        GB_MainFields.Controls.Add(LB_LitersBalance)
        GB_MainFields.Controls.Add(TB_Comment)
        GB_MainFields.Controls.Add(LB_Comment)
        GB_MainFields.Controls.Add(DGV_DisplayTankInformation)
        GB_MainFields.Controls.Add(BT_SaveTank)
        GB_MainFields.Controls.Add(TB_LitersCounter)
        GB_MainFields.Controls.Add(LB_LitersCounter)
        GB_MainFields.Controls.Add(TB_TotalLoadQuantity)
        GB_MainFields.Controls.Add(LB_TotalLoadQuantity)
        GB_MainFields.Controls.Add(DTP_TankDate)
        GB_MainFields.Controls.Add(LB_TankDate)
        GB_MainFields.Location = New Point(18, 30)
        GB_MainFields.Margin = New Padding(3, 2, 3, 2)
        GB_MainFields.Name = "GB_MainFields"
        GB_MainFields.Padding = New Padding(3, 2, 3, 2)
        GB_MainFields.Size = New Size(1475, 516)
        GB_MainFields.TabIndex = 0
        GB_MainFields.TabStop = False
        GB_MainFields.Text = "Registro de pipas"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(RBMovil)
        GroupBox1.Controls.Add(RB_SecondaryTank)
        GroupBox1.Controls.Add(RB_MainTank)
        GroupBox1.Location = New Point(576, 21)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(444, 54)
        GroupBox1.TabIndex = 25
        GroupBox1.TabStop = False
        GroupBox1.Text = "Tanque"
        ' 
        ' RBMovil
        ' 
        RBMovil.AutoSize = True
        RBMovil.Location = New Point(299, 30)
        RBMovil.Name = "RBMovil"
        RBMovil.Size = New Size(96, 19)
        RBMovil.TabIndex = 2
        RBMovil.Text = "Tanque Movil"
        RBMovil.UseVisualStyleBackColor = True
        ' 
        ' RB_SecondaryTank
        ' 
        RB_SecondaryTank.AutoSize = True
        RB_SecondaryTank.Location = New Point(148, 30)
        RB_SecondaryTank.Name = "RB_SecondaryTank"
        RB_SecondaryTank.Size = New Size(125, 19)
        RB_SecondaryTank.TabIndex = 1
        RB_SecondaryTank.Text = "Tanque Secundario"
        RB_SecondaryTank.UseVisualStyleBackColor = True
        ' 
        ' RB_MainTank
        ' 
        RB_MainTank.AutoSize = True
        RB_MainTank.Checked = True
        RB_MainTank.Location = New Point(30, 28)
        RB_MainTank.Name = "RB_MainTank"
        RB_MainTank.Size = New Size(112, 19)
        RB_MainTank.TabIndex = 0
        RB_MainTank.TabStop = True
        RB_MainTank.Text = "Tanque Principal"
        RB_MainTank.UseVisualStyleBackColor = True
        ' 
        ' TB_LitersBalance
        ' 
        TB_LitersBalance.Location = New Point(172, 122)
        TB_LitersBalance.Margin = New Padding(3, 2, 3, 2)
        TB_LitersBalance.Name = "TB_LitersBalance"
        TB_LitersBalance.Size = New Size(110, 23)
        TB_LitersBalance.TabIndex = 7
        TB_LitersBalance.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_LitersBalance
        ' 
        LB_LitersBalance.AutoSize = True
        LB_LitersBalance.Location = New Point(26, 122)
        LB_LitersBalance.Name = "LB_LitersBalance"
        LB_LitersBalance.Size = New Size(125, 15)
        LB_LitersBalance.TabIndex = 6
        LB_LitersBalance.Text = "Saldo anterior en litros"
        ' 
        ' TB_Comment
        ' 
        TB_Comment.Location = New Point(140, 152)
        TB_Comment.Margin = New Padding(3, 2, 3, 2)
        TB_Comment.Name = "TB_Comment"
        TB_Comment.Size = New Size(417, 23)
        TB_Comment.TabIndex = 9
        ' 
        ' LB_Comment
        ' 
        LB_Comment.AutoSize = True
        LB_Comment.Location = New Point(27, 152)
        LB_Comment.Name = "LB_Comment"
        LB_Comment.Size = New Size(70, 15)
        LB_Comment.TabIndex = 8
        LB_Comment.Text = "Comentario"
        ' 
        ' DGV_DisplayTankInformation
        ' 
        DGV_DisplayTankInformation.AllowUserToAddRows = False
        DGV_DisplayTankInformation.AllowUserToDeleteRows = False
        DGV_DisplayTankInformation.AllowUserToOrderColumns = True
        DGV_DisplayTankInformation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DGV_DisplayTankInformation.Columns.AddRange(New DataGridViewColumn() {Edit, Delete})
        DGV_DisplayTankInformation.Location = New Point(26, 216)
        DGV_DisplayTankInformation.Margin = New Padding(3, 2, 3, 2)
        DGV_DisplayTankInformation.Name = "DGV_DisplayTankInformation"
        DGV_DisplayTankInformation.ReadOnly = True
        DGV_DisplayTankInformation.RowHeadersWidth = 51
        DGV_DisplayTankInformation.RowTemplate.Height = 29
        DGV_DisplayTankInformation.Size = New Size(907, 130)
        DGV_DisplayTankInformation.TabIndex = 11
        ' 
        ' BT_SaveTank
        ' 
        BT_SaveTank.Image = My.Resources.Resources.save_icon
        BT_SaveTank.ImageAlign = ContentAlignment.TopLeft
        BT_SaveTank.Location = New Point(576, 173)
        BT_SaveTank.Margin = New Padding(3, 2, 3, 2)
        BT_SaveTank.Name = "BT_SaveTank"
        BT_SaveTank.Size = New Size(88, 26)
        BT_SaveTank.TabIndex = 10
        BT_SaveTank.Text = "Guardar"
        BT_SaveTank.TextAlign = ContentAlignment.MiddleRight
        BT_SaveTank.UseVisualStyleBackColor = True
        ' 
        ' TB_LitersCounter
        ' 
        TB_LitersCounter.Location = New Point(139, 87)
        TB_LitersCounter.Margin = New Padding(3, 2, 3, 2)
        TB_LitersCounter.Name = "TB_LitersCounter"
        TB_LitersCounter.Size = New Size(110, 23)
        TB_LitersCounter.TabIndex = 5
        TB_LitersCounter.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_LitersCounter
        ' 
        LB_LitersCounter.AutoSize = True
        LB_LitersCounter.Location = New Point(26, 87)
        LB_LitersCounter.Name = "LB_LitersCounter"
        LB_LitersCounter.Size = New Size(74, 15)
        LB_LitersCounter.TabIndex = 4
        LB_LitersCounter.Text = "Cuenta litros"
        ' 
        ' TB_TotalLoadQuantity
        ' 
        TB_TotalLoadQuantity.Location = New Point(139, 54)
        TB_TotalLoadQuantity.Margin = New Padding(3, 2, 3, 2)
        TB_TotalLoadQuantity.Name = "TB_TotalLoadQuantity"
        TB_TotalLoadQuantity.Size = New Size(110, 23)
        TB_TotalLoadQuantity.TabIndex = 3
        TB_TotalLoadQuantity.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_TotalLoadQuantity
        ' 
        LB_TotalLoadQuantity.AutoSize = True
        LB_TotalLoadQuantity.Location = New Point(26, 56)
        LB_TotalLoadQuantity.Name = "LB_TotalLoadQuantity"
        LB_TotalLoadQuantity.Size = New Size(87, 15)
        LB_TotalLoadQuantity.TabIndex = 2
        LB_TotalLoadQuantity.Text = "Litros cargados"
        ' 
        ' DTP_TankDate
        ' 
        DTP_TankDate.Location = New Point(139, 23)
        DTP_TankDate.Margin = New Padding(3, 2, 3, 2)
        DTP_TankDate.Name = "DTP_TankDate"
        DTP_TankDate.Size = New Size(259, 23)
        DTP_TankDate.TabIndex = 1
        ' 
        ' LB_TankDate
        ' 
        LB_TankDate.AutoSize = True
        LB_TankDate.Location = New Point(26, 27)
        LB_TankDate.Name = "LB_TankDate"
        LB_TankDate.Size = New Size(97, 15)
        LB_TankDate.TabIndex = 0
        LB_TankDate.Text = "Fecha de registro"
        ' 
        ' Edit
        ' 
        Edit.HeaderText = "Editar"
        Edit.Image = My.Resources.Resources.edit
        Edit.Name = "Edit"
        Edit.ReadOnly = True
        ' 
        ' Delete
        ' 
        Delete.HeaderText = "Eliminar"
        Delete.Image = My.Resources.Resources.delete
        Delete.Name = "Delete"
        Delete.ReadOnly = True
        ' 
        ' OP_TankRegistration
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonHighlight
        ClientSize = New Size(1615, 566)
        Controls.Add(GB_MainFields)
        Margin = New Padding(3, 2, 3, 2)
        Name = "OP_TankRegistration"
        Text = "OP_TankRegistration"
        WindowState = FormWindowState.Maximized
        GB_MainFields.ResumeLayout(False)
        GB_MainFields.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(DGV_DisplayTankInformation, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GB_MainFields As GroupBox
    Friend WithEvents TB_TotalLoadQuantity As TextBox
    Friend WithEvents LB_TotalLoadQuantity As Label
    Friend WithEvents DTP_TankDate As DateTimePicker
    Friend WithEvents LB_TankDate As Label
    Friend WithEvents TB_LitersCounter As TextBox
    Friend WithEvents LB_LitersCounter As Label
    Friend WithEvents TB_Comment As TextBox
    Friend WithEvents LB_Comment As Label
    Friend WithEvents BT_SaveTank As Button
    Friend WithEvents DGV_DisplayTankInformation As DataGridView
    Friend WithEvents TB_LitersBalance As TextBox
    Friend WithEvents LB_LitersBalance As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RBMovil As RadioButton
    Friend WithEvents RB_SecondaryTank As RadioButton
    Friend WithEvents RB_MainTank As RadioButton
    Friend WithEvents Edit As DataGridViewImageColumn
    Friend WithEvents Delete As DataGridViewImageColumn
End Class
