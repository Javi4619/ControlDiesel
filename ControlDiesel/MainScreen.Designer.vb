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
        DatosDeOperadoresToolStripMenuItem = New ToolStripMenuItem()
        MaquinasToolStripMenuItem = New ToolStripMenuItem()
        TiposDeMaquinasToolStripMenuItem = New ToolStripMenuItem()
        RegistroDeMaquinasToolStripMenuItem = New ToolStripMenuItem()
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
        MenuStrip1.Padding = New Padding(5, 2, 0, 2)
        MenuStrip1.Size = New Size(1084, 24)
        MenuStrip1.TabIndex = 1
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' SistemaToolStripMenuItem
        ' 
        SistemaToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {IngresarToolStripMenuItem, SalirToolStripMenuItem})
        SistemaToolStripMenuItem.Name = "SistemaToolStripMenuItem"
        SistemaToolStripMenuItem.Size = New Size(60, 20)
        SistemaToolStripMenuItem.Text = "Sistema"
        ' 
        ' IngresarToolStripMenuItem
        ' 
        IngresarToolStripMenuItem.Name = "IngresarToolStripMenuItem"
        IngresarToolStripMenuItem.Size = New Size(116, 22)
        IngresarToolStripMenuItem.Text = "Ingresar"
        ' 
        ' SalirToolStripMenuItem
        ' 
        SalirToolStripMenuItem.Name = "SalirToolStripMenuItem"
        SalirToolStripMenuItem.Size = New Size(116, 22)
        SalirToolStripMenuItem.Text = "Salir..."
        ' 
        ' DatosMaestrosToolStripMenuItem
        ' 
        DatosMaestrosToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {OperadoresToolStripMenuItem, MaquinasToolStripMenuItem})
        DatosMaestrosToolStripMenuItem.Name = "DatosMaestrosToolStripMenuItem"
        DatosMaestrosToolStripMenuItem.Size = New Size(100, 20)
        DatosMaestrosToolStripMenuItem.Text = "Datos Maestros"
        ' 
        ' OperadoresToolStripMenuItem
        ' 
        OperadoresToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DatosDeOperadoresToolStripMenuItem})
        OperadoresToolStripMenuItem.Name = "OperadoresToolStripMenuItem"
        OperadoresToolStripMenuItem.Size = New Size(180, 22)
        OperadoresToolStripMenuItem.Text = "Operadores"
        ' 
        ' DatosDeOperadoresToolStripMenuItem
        ' 
        DatosDeOperadoresToolStripMenuItem.Name = "DatosDeOperadoresToolStripMenuItem"
        DatosDeOperadoresToolStripMenuItem.Size = New Size(184, 22)
        DatosDeOperadoresToolStripMenuItem.Text = "Datos de Operadores"
        ' 
        ' MaquinasToolStripMenuItem
        ' 
        MaquinasToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {TiposDeMaquinasToolStripMenuItem, RegistroDeMaquinasToolStripMenuItem})
        MaquinasToolStripMenuItem.Name = "MaquinasToolStripMenuItem"
        MaquinasToolStripMenuItem.Size = New Size(180, 22)
        MaquinasToolStripMenuItem.Text = "Maquinas"
        ' 
        ' TiposDeMaquinasToolStripMenuItem
        ' 
        TiposDeMaquinasToolStripMenuItem.Name = "TiposDeMaquinasToolStripMenuItem"
        TiposDeMaquinasToolStripMenuItem.Size = New Size(188, 22)
        TiposDeMaquinasToolStripMenuItem.Text = "Tipos de Maquinas"
        ' 
        ' RegistroDeMaquinasToolStripMenuItem
        ' 
        RegistroDeMaquinasToolStripMenuItem.Name = "RegistroDeMaquinasToolStripMenuItem"
        RegistroDeMaquinasToolStripMenuItem.Size = New Size(188, 22)
        RegistroDeMaquinasToolStripMenuItem.Text = "Registro de Maquinas"
        ' 
        ' OperaciónToolStripMenuItem
        ' 
        OperaciónToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {RegistroDeConsumoToolStripMenuItem, RegistroDePipaToolStripMenuItem})
        OperaciónToolStripMenuItem.Name = "OperaciónToolStripMenuItem"
        OperaciónToolStripMenuItem.Size = New Size(74, 20)
        OperaciónToolStripMenuItem.Text = "Operación"
        ' 
        ' RegistroDeConsumoToolStripMenuItem
        ' 
        RegistroDeConsumoToolStripMenuItem.Name = "RegistroDeConsumoToolStripMenuItem"
        RegistroDeConsumoToolStripMenuItem.Size = New Size(186, 22)
        RegistroDeConsumoToolStripMenuItem.Text = "Registro de consumo"
        ' 
        ' RegistroDePipaToolStripMenuItem
        ' 
        RegistroDePipaToolStripMenuItem.Name = "RegistroDePipaToolStripMenuItem"
        RegistroDePipaToolStripMenuItem.Size = New Size(186, 22)
        RegistroDePipaToolStripMenuItem.Text = "Registro de pipa"
        ' 
        ' MainScreen
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1084, 402)
        Controls.Add(MenuStrip1)
        IsMdiContainer = True
        MainMenuStrip = MenuStrip1
        Margin = New Padding(3, 2, 3, 2)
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
