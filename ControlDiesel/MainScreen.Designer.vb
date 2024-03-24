<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainScreen
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        MenuStrip1 = New MenuStrip()
        SistemaToolStripMenuItem = New ToolStripMenuItem()
        IngresarToolStripMenuItem = New ToolStripMenuItem()
        SalirToolStripMenuItem = New ToolStripMenuItem()
        DatosMaestrosToolStripMenuItem = New ToolStripMenuItem()
        OperadoresToolStripMenuItem = New ToolStripMenuItem()
        MaquinasToolStripMenuItem = New ToolStripMenuItem()
        TiposDeMaquinasToolStripMenuItem = New ToolStripMenuItem()
        RegistroDeMaquinasToolStripMenuItem = New ToolStripMenuItem()
        DatosDeOperadoresToolStripMenuItem = New ToolStripMenuItem()
        OperaciónToolStripMenuItem = New ToolStripMenuItem()
        RegistroDeConsumoToolStripMenuItem = New ToolStripMenuItem()
        RegistroDePipaToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {SistemaToolStripMenuItem, DatosMaestrosToolStripMenuItem, OperaciónToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1239, 28)
        MenuStrip1.TabIndex = 1
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' SistemaToolStripMenuItem
        ' 
        SistemaToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {IngresarToolStripMenuItem, SalirToolStripMenuItem})
        SistemaToolStripMenuItem.Name = "SistemaToolStripMenuItem"
        SistemaToolStripMenuItem.Size = New Size(75, 24)
        SistemaToolStripMenuItem.Text = "Sistema"
        ' 
        ' IngresarToolStripMenuItem
        ' 
        IngresarToolStripMenuItem.Name = "IngresarToolStripMenuItem"
        IngresarToolStripMenuItem.Size = New Size(224, 26)
        IngresarToolStripMenuItem.Text = "Ingresar"
        ' 
        ' SalirToolStripMenuItem
        ' 
        SalirToolStripMenuItem.Name = "SalirToolStripMenuItem"
        SalirToolStripMenuItem.Size = New Size(224, 26)
        SalirToolStripMenuItem.Text = "Salir..."
        ' 
        ' DatosMaestrosToolStripMenuItem
        ' 
        DatosMaestrosToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {OperadoresToolStripMenuItem, MaquinasToolStripMenuItem})
        DatosMaestrosToolStripMenuItem.Name = "DatosMaestrosToolStripMenuItem"
        DatosMaestrosToolStripMenuItem.Size = New Size(126, 24)
        DatosMaestrosToolStripMenuItem.Text = "Datos Maestros"
        ' 
        ' OperadoresToolStripMenuItem
        ' 
        OperadoresToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DatosDeOperadoresToolStripMenuItem})
        OperadoresToolStripMenuItem.Name = "OperadoresToolStripMenuItem"
        OperadoresToolStripMenuItem.Size = New Size(170, 26)
        OperadoresToolStripMenuItem.Text = "Operadores"
        ' 
        ' MaquinasToolStripMenuItem
        ' 
        MaquinasToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {TiposDeMaquinasToolStripMenuItem, RegistroDeMaquinasToolStripMenuItem})
        MaquinasToolStripMenuItem.Name = "MaquinasToolStripMenuItem"
        MaquinasToolStripMenuItem.Size = New Size(170, 26)
        MaquinasToolStripMenuItem.Text = "Maquinas"
        ' 
        ' TiposDeMaquinasToolStripMenuItem
        ' 
        TiposDeMaquinasToolStripMenuItem.Name = "TiposDeMaquinasToolStripMenuItem"
        TiposDeMaquinasToolStripMenuItem.Size = New Size(236, 26)
        TiposDeMaquinasToolStripMenuItem.Text = "Tipos de Maquinas"
        ' 
        ' RegistroDeMaquinasToolStripMenuItem
        ' 
        RegistroDeMaquinasToolStripMenuItem.Name = "RegistroDeMaquinasToolStripMenuItem"
        RegistroDeMaquinasToolStripMenuItem.Size = New Size(236, 26)
        RegistroDeMaquinasToolStripMenuItem.Text = "Registro de Maquinas"
        ' 
        ' DatosDeOperadoresToolStripMenuItem
        ' 
        DatosDeOperadoresToolStripMenuItem.Name = "DatosDeOperadoresToolStripMenuItem"
        DatosDeOperadoresToolStripMenuItem.Size = New Size(234, 26)
        DatosDeOperadoresToolStripMenuItem.Text = "Datos de Operadores"
        ' 
        ' OperaciónToolStripMenuItem
        ' 
        OperaciónToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {RegistroDeConsumoToolStripMenuItem, RegistroDePipaToolStripMenuItem})
        OperaciónToolStripMenuItem.Name = "OperaciónToolStripMenuItem"
        OperaciónToolStripMenuItem.Size = New Size(92, 24)
        OperaciónToolStripMenuItem.Text = "Operación"
        ' 
        ' RegistroDeConsumoToolStripMenuItem
        ' 
        RegistroDeConsumoToolStripMenuItem.Name = "RegistroDeConsumoToolStripMenuItem"
        RegistroDeConsumoToolStripMenuItem.Size = New Size(232, 26)
        RegistroDeConsumoToolStripMenuItem.Text = "Registro de consumo"
        ' 
        ' RegistroDePipaToolStripMenuItem
        ' 
        RegistroDePipaToolStripMenuItem.Name = "RegistroDePipaToolStripMenuItem"
        RegistroDePipaToolStripMenuItem.Size = New Size(232, 26)
        RegistroDePipaToolStripMenuItem.Text = "Registro de pipa"
        ' 
        ' MainScreen
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1239, 536)
        Controls.Add(MenuStrip1)
        IsMdiContainer = True
        MainMenuStrip = MenuStrip1
        MaximizeBox = False
        MinimizeBox = False
        Name = "MainScreen"
        Text = "Control de Diesel"
        WindowState = FormWindowState.Maximized
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents SistemaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents IngresarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalirToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DatosMaestrosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OperadoresToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DatosDeOperadoresToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MaquinasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TiposDeMaquinasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RegistroDeMaquinasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OperaciónToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RegistroDeConsumoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RegistroDePipaToolStripMenuItem As ToolStripMenuItem
End Class
