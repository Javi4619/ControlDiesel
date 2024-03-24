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
        GB_MainFields.SuspendLayout()
        CType(DGV_DisplayTankInformation, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GB_MainFields
        ' 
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
        GB_MainFields.Location = New Point(21, 40)
        GB_MainFields.Name = "GB_MainFields"
        GB_MainFields.Size = New Size(1189, 486)
        GB_MainFields.TabIndex = 0
        GB_MainFields.TabStop = False
        GB_MainFields.Text = "Registro de pipas"
        ' 
        ' TB_LitersBalance
        ' 
        TB_LitersBalance.Location = New Point(196, 162)
        TB_LitersBalance.Name = "TB_LitersBalance"
        TB_LitersBalance.Size = New Size(125, 27)
        TB_LitersBalance.TabIndex = 7
        TB_LitersBalance.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_LitersBalance
        ' 
        LB_LitersBalance.AutoSize = True
        LB_LitersBalance.Location = New Point(30, 162)
        LB_LitersBalance.Name = "LB_LitersBalance"
        LB_LitersBalance.Size = New Size(160, 20)
        LB_LitersBalance.TabIndex = 6
        LB_LitersBalance.Text = "Saldo anterior en litros"
        ' 
        ' TB_Comment
        ' 
        TB_Comment.Location = New Point(160, 203)
        TB_Comment.Name = "TB_Comment"
        TB_Comment.Size = New Size(476, 27)
        TB_Comment.TabIndex = 9
        ' 
        ' LB_Comment
        ' 
        LB_Comment.AutoSize = True
        LB_Comment.Location = New Point(31, 203)
        LB_Comment.Name = "LB_Comment"
        LB_Comment.Size = New Size(87, 20)
        LB_Comment.TabIndex = 8
        LB_Comment.Text = "Comentario"
        ' 
        ' DGV_DisplayTankInformation
        ' 
        DGV_DisplayTankInformation.AllowUserToAddRows = False
        DGV_DisplayTankInformation.AllowUserToDeleteRows = False
        DGV_DisplayTankInformation.AllowUserToOrderColumns = True
        DGV_DisplayTankInformation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DGV_DisplayTankInformation.Location = New Point(30, 288)
        DGV_DisplayTankInformation.Name = "DGV_DisplayTankInformation"
        DGV_DisplayTankInformation.ReadOnly = True
        DGV_DisplayTankInformation.RowHeadersWidth = 51
        DGV_DisplayTankInformation.RowTemplate.Height = 29
        DGV_DisplayTankInformation.Size = New Size(1136, 173)
        DGV_DisplayTankInformation.TabIndex = 11
        ' 
        ' BT_SaveTank
        ' 
        BT_SaveTank.Image = My.Resources.Resources.save_icon
        BT_SaveTank.ImageAlign = ContentAlignment.TopLeft
        BT_SaveTank.Location = New Point(535, 247)
        BT_SaveTank.Name = "BT_SaveTank"
        BT_SaveTank.Size = New Size(101, 35)
        BT_SaveTank.TabIndex = 10
        BT_SaveTank.Text = "Guardar"
        BT_SaveTank.TextAlign = ContentAlignment.MiddleRight
        BT_SaveTank.UseVisualStyleBackColor = True
        ' 
        ' TB_LitersCounter
        ' 
        TB_LitersCounter.Location = New Point(159, 116)
        TB_LitersCounter.Name = "TB_LitersCounter"
        TB_LitersCounter.Size = New Size(125, 27)
        TB_LitersCounter.TabIndex = 5
        TB_LitersCounter.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_LitersCounter
        ' 
        LB_LitersCounter.AutoSize = True
        LB_LitersCounter.Location = New Point(30, 116)
        LB_LitersCounter.Name = "LB_LitersCounter"
        LB_LitersCounter.Size = New Size(92, 20)
        LB_LitersCounter.TabIndex = 4
        LB_LitersCounter.Text = "Cuenta litros"
        ' 
        ' TB_TotalLoadQuantity
        ' 
        TB_TotalLoadQuantity.Location = New Point(159, 72)
        TB_TotalLoadQuantity.Name = "TB_TotalLoadQuantity"
        TB_TotalLoadQuantity.Size = New Size(125, 27)
        TB_TotalLoadQuantity.TabIndex = 3
        TB_TotalLoadQuantity.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_TotalLoadQuantity
        ' 
        LB_TotalLoadQuantity.AutoSize = True
        LB_TotalLoadQuantity.Location = New Point(30, 75)
        LB_TotalLoadQuantity.Name = "LB_TotalLoadQuantity"
        LB_TotalLoadQuantity.Size = New Size(110, 20)
        LB_TotalLoadQuantity.TabIndex = 2
        LB_TotalLoadQuantity.Text = "Litros cargados"
        ' 
        ' DTP_TankDate
        ' 
        DTP_TankDate.Location = New Point(159, 31)
        DTP_TankDate.Name = "DTP_TankDate"
        DTP_TankDate.Size = New Size(295, 27)
        DTP_TankDate.TabIndex = 1
        ' 
        ' LB_TankDate
        ' 
        LB_TankDate.AutoSize = True
        LB_TankDate.Location = New Point(30, 36)
        LB_TankDate.Name = "LB_TankDate"
        LB_TankDate.Size = New Size(123, 20)
        LB_TankDate.TabIndex = 0
        LB_TankDate.Text = "Fecha de registro"
        ' 
        ' OP_TankRegistration
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonHighlight
        ClientSize = New Size(1846, 754)
        Controls.Add(GB_MainFields)
        Name = "OP_TankRegistration"
        Text = "OP_TankRegistration"
        WindowState = FormWindowState.Maximized
        GB_MainFields.ResumeLayout(False)
        GB_MainFields.PerformLayout()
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
End Class
