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
        GB_Operators = New GroupBox()
        BT_SaveOperator = New Button()
        LB_AM = New Label()
        LB_AP = New Label()
        TB_OpSelast = New TextBox()
        TB_OpLastName = New TextBox()
        TB_OperName = New TextBox()
        LB_Name = New Label()
        GB_Operators.SuspendLayout()
        SuspendLayout()
        ' 
        ' GB_Operators
        ' 
        GB_Operators.Controls.Add(BT_SaveOperator)
        GB_Operators.Controls.Add(LB_AM)
        GB_Operators.Controls.Add(LB_AP)
        GB_Operators.Controls.Add(TB_OpSelast)
        GB_Operators.Controls.Add(TB_OpLastName)
        GB_Operators.Controls.Add(TB_OperName)
        GB_Operators.Controls.Add(LB_Name)
        GB_Operators.Location = New Point(10, 20)
        GB_Operators.Name = "GB_Operators"
        GB_Operators.Size = New Size(1044, 485)
        GB_Operators.TabIndex = 0
        GB_Operators.TabStop = False
        GB_Operators.Text = "Registro de Operadores"
        ' 
        ' BT_SaveOperator
        ' 
        BT_SaveOperator.Location = New Point(361, 126)
        BT_SaveOperator.Name = "BT_SaveOperator"
        BT_SaveOperator.Size = New Size(75, 23)
        BT_SaveOperator.TabIndex = 4
        BT_SaveOperator.Text = "Guardar"
        BT_SaveOperator.UseVisualStyleBackColor = True
        ' 
        ' LB_AM
        ' 
        LB_AM.AutoSize = True
        LB_AM.Location = New Point(24, 92)
        LB_AM.Name = "LB_AM"
        LB_AM.Size = New Size(99, 15)
        LB_AM.TabIndex = 3
        LB_AM.Text = "Apellido Materno"
        ' 
        ' LB_AP
        ' 
        LB_AP.AutoSize = True
        LB_AP.Location = New Point(26, 60)
        LB_AP.Name = "LB_AP"
        LB_AP.Size = New Size(95, 15)
        LB_AP.TabIndex = 2
        LB_AP.Text = "Apellido Paterno"
        ' 
        ' TB_OpSelast
        ' 
        TB_OpSelast.Location = New Point(134, 88)
        TB_OpSelast.Name = "TB_OpSelast"
        TB_OpSelast.Size = New Size(302, 23)
        TB_OpSelast.TabIndex = 1
        ' 
        ' TB_OpLastName
        ' 
        TB_OpLastName.Location = New Point(134, 56)
        TB_OpLastName.Name = "TB_OpLastName"
        TB_OpLastName.Size = New Size(302, 23)
        TB_OpLastName.TabIndex = 1
        ' 
        ' TB_OperName
        ' 
        TB_OperName.Location = New Point(134, 24)
        TB_OperName.Name = "TB_OperName"
        TB_OperName.Size = New Size(302, 23)
        TB_OperName.TabIndex = 1
        ' 
        ' LB_Name
        ' 
        LB_Name.AutoSize = True
        LB_Name.Location = New Point(24, 28)
        LB_Name.Name = "LB_Name"
        LB_Name.Size = New Size(51, 15)
        LB_Name.TabIndex = 0
        LB_Name.Text = "Nombre"
        ' 
        ' MD_OperatorsData
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonHighlight
        ClientSize = New Size(1237, 649)
        Controls.Add(GB_Operators)
        Name = "MD_OperatorsData"
        Text = "MD_OperatorsData"
        WindowState = FormWindowState.Maximized
        GB_Operators.ResumeLayout(False)
        GB_Operators.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GB_Operators As GroupBox
    Friend WithEvents LB_Name As Label
    Friend WithEvents LB_AP As Label
    Friend WithEvents TB_OperName As TextBox
    Friend WithEvents LB_AM As Label
    Friend WithEvents TB_OpSelast As TextBox
    Friend WithEvents TB_OpLastName As TextBox
    Friend WithEvents BT_SaveOperator As Button
End Class
