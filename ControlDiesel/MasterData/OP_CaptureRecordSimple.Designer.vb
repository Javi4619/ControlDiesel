<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OP_CaptureRecordSimple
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        GB_DatosBase = New GroupBox()
        lblFecha = New Label()
        DTP_Fecha = New DateTimePicker()
        lblOperador = New Label()
        CB_Operador = New ComboBox()
        lblMaquina = New Label()
        CB_Maquina = New ComboBox()
        lblTanque = New Label()
        RB_MainTank = New RadioButton()
        RB_SecondaryTank = New RadioButton()
        RB_Movil = New RadioButton()
        GB_Consumo = New GroupBox()
        lblLitros = New Label()
        TB_Litros = New TextBox()
        lblCuenta = New Label()
        TB_CuentaLitros = New TextBox()
        LB_LabelHorometro = New Label()
        TB_Horometro = New TextBox()
        LB_UnidadMedida = New Label()
        LB_Info = New Label()
        GB_Resultados = New GroupBox()
        lblDif = New Label()
        TB_Diferencia = New TextBox()
        lblRend = New Label()
        TB_Rendimiento = New TextBox()
        lblObs = New Label()
        TB_Observacion = New TextBox()
        lblTanq = New Label()
        TB_Tanque = New TextBox()
        PN_Tanque = New Panel()
        BT_Guardar = New Button()
        BT_Limpiar = New Button()
        TabMain = New TabControl()
        TabCaptura = New TabPage()
        TabHistorial = New TabPage()
        pnlInferior = New Panel()
        DGV_Registros = New DataGridView()
        pnlFiltros = New Panel()
        lblDesde_h = New Label()
        BT_Exportar = New Button()
        DTP_Desde = New DateTimePicker()
        BT_LimpiarHistorial = New Button()
        lblHasta_h = New Label()
        DTP_Hasta = New DateTimePicker()
        BT_Buscar = New Button()
        lblOperador_h = New Label()
        lblMaquina_h = New Label()
        CB_Operador_h = New ComboBox()
        CB_Maquina_h = New ComboBox()
        Eliminar = New DataGridViewImageColumn()
        GB_DatosBase.SuspendLayout()
        GB_Consumo.SuspendLayout()
        GB_Resultados.SuspendLayout()
        TabMain.SuspendLayout()
        TabCaptura.SuspendLayout()
        TabHistorial.SuspendLayout()
        pnlInferior.SuspendLayout()
        CType(DGV_Registros, ComponentModel.ISupportInitialize).BeginInit()
        pnlFiltros.SuspendLayout()
        SuspendLayout()
        ' 
        ' GB_DatosBase
        ' 
        GB_DatosBase.Controls.Add(lblFecha)
        GB_DatosBase.Controls.Add(DTP_Fecha)
        GB_DatosBase.Controls.Add(lblOperador)
        GB_DatosBase.Controls.Add(CB_Operador)
        GB_DatosBase.Controls.Add(lblMaquina)
        GB_DatosBase.Controls.Add(CB_Maquina)
        GB_DatosBase.Controls.Add(lblTanque)
        GB_DatosBase.Controls.Add(RB_MainTank)
        GB_DatosBase.Controls.Add(RB_SecondaryTank)
        GB_DatosBase.Controls.Add(RB_Movil)
        GB_DatosBase.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point)
        GB_DatosBase.ForeColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        GB_DatosBase.Location = New Point(20, 20)
        GB_DatosBase.Name = "GB_DatosBase"
        GB_DatosBase.Size = New Size(820, 120)
        GB_DatosBase.TabIndex = 0
        GB_DatosBase.TabStop = False
        GB_DatosBase.Text = "Datos Generales"
        ' 
        ' lblFecha
        ' 
        lblFecha.Location = New Point(11, 25)
        lblFecha.Name = "lblFecha"
        lblFecha.Size = New Size(83, 23)
        lblFecha.TabIndex = 0
        lblFecha.Text = "Fecha:"
        ' 
        ' DTP_Fecha
        ' 
        DTP_Fecha.Format = DateTimePickerFormat.Short
        DTP_Fecha.Location = New Point(100, 25)
        DTP_Fecha.Name = "DTP_Fecha"
        DTP_Fecha.Size = New Size(120, 25)
        DTP_Fecha.TabIndex = 1
        ' 
        ' lblOperador
        ' 
        lblOperador.Location = New Point(254, 27)
        lblOperador.Name = "lblOperador"
        lblOperador.Size = New Size(100, 23)
        lblOperador.TabIndex = 2
        lblOperador.Text = "Operador:"
        ' 
        ' CB_Operador
        ' 
        CB_Operador.DropDownStyle = ComboBoxStyle.DropDownList
        CB_Operador.Location = New Point(360, 25)
        CB_Operador.Name = "CB_Operador"
        CB_Operador.Size = New Size(250, 25)
        CB_Operador.TabIndex = 3
        ' 
        ' lblMaquina
        ' 
        lblMaquina.Location = New Point(6, 65)
        lblMaquina.Name = "lblMaquina"
        lblMaquina.Size = New Size(77, 23)
        lblMaquina.TabIndex = 4
        lblMaquina.Text = "Máquina:"
        ' 
        ' CB_Maquina
        ' 
        CB_Maquina.DropDownStyle = ComboBoxStyle.DropDownList
        CB_Maquina.Location = New Point(100, 65)
        CB_Maquina.Name = "CB_Maquina"
        CB_Maquina.Size = New Size(250, 25)
        CB_Maquina.TabIndex = 5
        ' 
        ' lblTanque
        ' 
        lblTanque.Location = New Point(360, 65)
        lblTanque.Name = "lblTanque"
        lblTanque.Size = New Size(70, 23)
        lblTanque.TabIndex = 6
        lblTanque.Text = "Tanque:"
        ' 
        ' RB_MainTank
        ' 
        RB_MainTank.Location = New Point(440, 68)
        RB_MainTank.Name = "RB_MainTank"
        RB_MainTank.Size = New Size(94, 24)
        RB_MainTank.TabIndex = 7
        RB_MainTank.Text = "Principal"
        ' 
        ' RB_SecondaryTank
        ' 
        RB_SecondaryTank.Location = New Point(540, 68)
        RB_SecondaryTank.Name = "RB_SecondaryTank"
        RB_SecondaryTank.Size = New Size(104, 24)
        RB_SecondaryTank.TabIndex = 8
        RB_SecondaryTank.Text = "Secundario"
        ' 
        ' RB_Movil
        ' 
        RB_Movil.Location = New Point(650, 68)
        RB_Movil.Name = "RB_Movil"
        RB_Movil.Size = New Size(104, 24)
        RB_Movil.TabIndex = 9
        RB_Movil.Text = "Móvil"
        ' 
        ' GB_Consumo
        ' 
        GB_Consumo.Controls.Add(lblLitros)
        GB_Consumo.Controls.Add(TB_Litros)
        GB_Consumo.Controls.Add(lblCuenta)
        GB_Consumo.Controls.Add(TB_CuentaLitros)
        GB_Consumo.Controls.Add(LB_LabelHorometro)
        GB_Consumo.Controls.Add(TB_Horometro)
        GB_Consumo.Controls.Add(LB_UnidadMedida)
        GB_Consumo.Controls.Add(LB_Info)
        GB_Consumo.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point)
        GB_Consumo.ForeColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        GB_Consumo.Location = New Point(20, 160)
        GB_Consumo.Name = "GB_Consumo"
        GB_Consumo.Size = New Size(820, 150)
        GB_Consumo.TabIndex = 1
        GB_Consumo.TabStop = False
        GB_Consumo.Text = "Datos de Consumo"
        ' 
        ' lblLitros
        ' 
        lblLitros.Location = New Point(20, 35)
        lblLitros.Name = "lblLitros"
        lblLitros.Size = New Size(100, 23)
        lblLitros.TabIndex = 0
        lblLitros.Text = "Litros cargados:"
        ' 
        ' TB_Litros
        ' 
        TB_Litros.Location = New Point(150, 30)
        TB_Litros.Name = "TB_Litros"
        TB_Litros.Size = New Size(120, 25)
        TB_Litros.TabIndex = 1
        TB_Litros.TextAlign = HorizontalAlignment.Right
        ' 
        ' lblCuenta
        ' 
        lblCuenta.Location = New Point(20, 75)
        lblCuenta.Name = "lblCuenta"
        lblCuenta.Size = New Size(100, 23)
        lblCuenta.TabIndex = 2
        lblCuenta.Text = "Cuenta litros:"
        ' 
        ' TB_CuentaLitros
        ' 
        TB_CuentaLitros.Location = New Point(150, 70)
        TB_CuentaLitros.Name = "TB_CuentaLitros"
        TB_CuentaLitros.Size = New Size(120, 25)
        TB_CuentaLitros.TabIndex = 3
        TB_CuentaLitros.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_LabelHorometro
        ' 
        LB_LabelHorometro.Location = New Point(320, 35)
        LB_LabelHorometro.Name = "LB_LabelHorometro"
        LB_LabelHorometro.Size = New Size(100, 23)
        LB_LabelHorometro.TabIndex = 4
        LB_LabelHorometro.Text = "Horómetro / Km actual:"
        ' 
        ' TB_Horometro
        ' 
        TB_Horometro.Location = New Point(500, 30)
        TB_Horometro.Name = "TB_Horometro"
        TB_Horometro.Size = New Size(120, 25)
        TB_Horometro.TabIndex = 5
        TB_Horometro.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_UnidadMedida
        ' 
        LB_UnidadMedida.Location = New Point(630, 35)
        LB_UnidadMedida.Name = "LB_UnidadMedida"
        LB_UnidadMedida.Size = New Size(100, 23)
        LB_UnidadMedida.TabIndex = 6
        LB_UnidadMedida.Text = "HRS/KM"
        ' 
        ' LB_Info
        ' 
        LB_Info.ForeColor = Color.Gray
        LB_Info.Location = New Point(320, 75)
        LB_Info.Name = "LB_Info"
        LB_Info.Size = New Size(100, 23)
        LB_Info.TabIndex = 7
        LB_Info.Text = "Último contador: ..."
        ' 
        ' GB_Resultados
        ' 
        GB_Resultados.Controls.Add(lblDif)
        GB_Resultados.Controls.Add(TB_Diferencia)
        GB_Resultados.Controls.Add(lblRend)
        GB_Resultados.Controls.Add(TB_Rendimiento)
        GB_Resultados.Controls.Add(lblObs)
        GB_Resultados.Controls.Add(TB_Observacion)
        GB_Resultados.Controls.Add(lblTanq)
        GB_Resultados.Controls.Add(TB_Tanque)
        GB_Resultados.Controls.Add(PN_Tanque)
        GB_Resultados.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point)
        GB_Resultados.ForeColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        GB_Resultados.Location = New Point(20, 330)
        GB_Resultados.Name = "GB_Resultados"
        GB_Resultados.Size = New Size(820, 160)
        GB_Resultados.TabIndex = 2
        GB_Resultados.TabStop = False
        GB_Resultados.Text = "Resultados del Cálculo"
        ' 
        ' lblDif
        ' 
        lblDif.Location = New Point(20, 35)
        lblDif.Name = "lblDif"
        lblDif.Size = New Size(100, 23)
        lblDif.TabIndex = 0
        lblDif.Text = "Diferencia (Cuenta L):"
        ' 
        ' TB_Diferencia
        ' 
        TB_Diferencia.Location = New Point(180, 30)
        TB_Diferencia.Name = "TB_Diferencia"
        TB_Diferencia.ReadOnly = True
        TB_Diferencia.Size = New Size(120, 25)
        TB_Diferencia.TabIndex = 1
        TB_Diferencia.TextAlign = HorizontalAlignment.Right
        ' 
        ' lblRend
        ' 
        lblRend.Location = New Point(20, 75)
        lblRend.Name = "lblRend"
        lblRend.Size = New Size(100, 23)
        lblRend.TabIndex = 2
        lblRend.Text = "Rendimiento:"
        ' 
        ' TB_Rendimiento
        ' 
        TB_Rendimiento.Location = New Point(180, 70)
        TB_Rendimiento.Name = "TB_Rendimiento"
        TB_Rendimiento.ReadOnly = True
        TB_Rendimiento.Size = New Size(120, 25)
        TB_Rendimiento.TabIndex = 3
        TB_Rendimiento.TextAlign = HorizontalAlignment.Right
        ' 
        ' lblObs
        ' 
        lblObs.Location = New Point(350, 35)
        lblObs.Name = "lblObs"
        lblObs.Size = New Size(100, 23)
        lblObs.TabIndex = 4
        lblObs.Text = "Observación:"
        ' 
        ' TB_Observacion
        ' 
        TB_Observacion.Location = New Point(450, 30)
        TB_Observacion.Name = "TB_Observacion"
        TB_Observacion.ReadOnly = True
        TB_Observacion.Size = New Size(300, 25)
        TB_Observacion.TabIndex = 5
        ' 
        ' lblTanq
        ' 
        lblTanq.Location = New Point(350, 75)
        lblTanq.Name = "lblTanq"
        lblTanq.Size = New Size(100, 23)
        lblTanq.TabIndex = 6
        lblTanq.Text = "Saldo Tanque:"
        ' 
        ' TB_Tanque
        ' 
        TB_Tanque.Location = New Point(460, 70)
        TB_Tanque.Name = "TB_Tanque"
        TB_Tanque.ReadOnly = True
        TB_Tanque.Size = New Size(120, 25)
        TB_Tanque.TabIndex = 7
        TB_Tanque.TextAlign = HorizontalAlignment.Right
        ' 
        ' PN_Tanque
        ' 
        PN_Tanque.BackColor = Color.White
        PN_Tanque.BorderStyle = BorderStyle.FixedSingle
        PN_Tanque.Location = New Point(590, 68)
        PN_Tanque.Name = "PN_Tanque"
        PN_Tanque.Size = New Size(30, 30)
        PN_Tanque.TabIndex = 8
        ' 
        ' BT_Guardar
        ' 
        BT_Guardar.BackColor = Color.SteelBlue
        BT_Guardar.ForeColor = Color.White
        BT_Guardar.Location = New Point(550, 520)
        BT_Guardar.Name = "BT_Guardar"
        BT_Guardar.Size = New Size(130, 35)
        BT_Guardar.TabIndex = 3
        BT_Guardar.Text = "Guardar Registro"
        BT_Guardar.UseVisualStyleBackColor = False
        ' 
        ' BT_Limpiar
        ' 
        BT_Limpiar.Location = New Point(701, 520)
        BT_Limpiar.Name = "BT_Limpiar"
        BT_Limpiar.Size = New Size(120, 35)
        BT_Limpiar.TabIndex = 4
        BT_Limpiar.Text = "Limpiar"
        ' 
        ' TabMain
        ' 
        TabMain.Controls.Add(TabCaptura)
        TabMain.Controls.Add(TabHistorial)
        TabMain.Dock = DockStyle.Fill
        TabMain.Location = New Point(0, 0)
        TabMain.Name = "TabMain"
        TabMain.SelectedIndex = 0
        TabMain.Size = New Size(880, 600)
        TabMain.TabIndex = 0
        ' 
        ' TabCaptura
        ' 
        TabCaptura.Controls.Add(GB_DatosBase)
        TabCaptura.Controls.Add(GB_Consumo)
        TabCaptura.Controls.Add(GB_Resultados)
        TabCaptura.Controls.Add(BT_Guardar)
        TabCaptura.Controls.Add(BT_Limpiar)
        TabCaptura.Location = New Point(4, 24)
        TabCaptura.Name = "TabCaptura"
        TabCaptura.Size = New Size(872, 572)
        TabCaptura.TabIndex = 0
        TabCaptura.Text = "Captura"
        ' 
        ' TabHistorial
        ' 
        TabHistorial.Controls.Add(pnlInferior)
        TabHistorial.Controls.Add(pnlFiltros)
        TabHistorial.Location = New Point(4, 24)
        TabHistorial.Name = "TabHistorial"
        TabHistorial.Size = New Size(872, 572)
        TabHistorial.TabIndex = 1
        TabHistorial.Text = "Historial"
        TabHistorial.UseVisualStyleBackColor = True
        ' 
        ' pnlInferior
        ' 
        pnlInferior.Controls.Add(DGV_Registros)
        pnlInferior.Location = New Point(8, 134)
        pnlInferior.Name = "pnlInferior"
        pnlInferior.Size = New Size(856, 389)
        pnlInferior.TabIndex = 1
        ' 
        ' DGV_Registros
        ' 
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = Color.SteelBlue
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        DGV_Registros.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        DGV_Registros.Columns.AddRange(New DataGridViewColumn() {Eliminar})
        DGV_Registros.EnableHeadersVisualStyles = False
        DGV_Registros.Location = New Point(3, 3)
        DGV_Registros.Name = "DGV_Registros"
        DGV_Registros.Size = New Size(850, 386)
        DGV_Registros.TabIndex = 0
        ' 
        ' pnlFiltros
        ' 
        pnlFiltros.Controls.Add(lblDesde_h)
        pnlFiltros.Controls.Add(BT_Exportar)
        pnlFiltros.Controls.Add(DTP_Desde)
        pnlFiltros.Controls.Add(BT_LimpiarHistorial)
        pnlFiltros.Controls.Add(lblHasta_h)
        pnlFiltros.Controls.Add(DTP_Hasta)
        pnlFiltros.Controls.Add(BT_Buscar)
        pnlFiltros.Controls.Add(lblOperador_h)
        pnlFiltros.Controls.Add(lblMaquina_h)
        pnlFiltros.Controls.Add(CB_Operador_h)
        pnlFiltros.Controls.Add(CB_Maquina_h)
        pnlFiltros.Location = New Point(8, 19)
        pnlFiltros.Name = "pnlFiltros"
        pnlFiltros.Size = New Size(856, 100)
        pnlFiltros.TabIndex = 2
        ' 
        ' lblDesde_h
        ' 
        lblDesde_h.Location = New Point(3, 6)
        lblDesde_h.Name = "lblDesde_h"
        lblDesde_h.Size = New Size(46, 23)
        lblDesde_h.TabIndex = 0
        lblDesde_h.Text = "Desde:"
        ' 
        ' BT_Exportar
        ' 
        BT_Exportar.Location = New Point(556, 53)
        BT_Exportar.Name = "BT_Exportar"
        BT_Exportar.Size = New Size(225, 32)
        BT_Exportar.TabIndex = 0
        BT_Exportar.Text = "Exportar"
        ' 
        ' DTP_Desde
        ' 
        DTP_Desde.Format = DateTimePickerFormat.Short
        DTP_Desde.Location = New Point(55, 6)
        DTP_Desde.Name = "DTP_Desde"
        DTP_Desde.Size = New Size(200, 23)
        DTP_Desde.TabIndex = 1
        ' 
        ' BT_LimpiarHistorial
        ' 
        BT_LimpiarHistorial.Location = New Point(681, 6)
        BT_LimpiarHistorial.Name = "BT_LimpiarHistorial"
        BT_LimpiarHistorial.Size = New Size(100, 32)
        BT_LimpiarHistorial.TabIndex = 0
        BT_LimpiarHistorial.Text = "Limpiar"
        ' 
        ' lblHasta_h
        ' 
        lblHasta_h.Location = New Point(261, 6)
        lblHasta_h.Name = "lblHasta_h"
        lblHasta_h.Size = New Size(47, 23)
        lblHasta_h.TabIndex = 2
        lblHasta_h.Text = "Hasta:"
        ' 
        ' DTP_Hasta
        ' 
        DTP_Hasta.Format = DateTimePickerFormat.Short
        DTP_Hasta.Location = New Point(325, 6)
        DTP_Hasta.Name = "DTP_Hasta"
        DTP_Hasta.Size = New Size(200, 23)
        DTP_Hasta.TabIndex = 3
        ' 
        ' BT_Buscar
        ' 
        BT_Buscar.Location = New Point(556, 6)
        BT_Buscar.Name = "BT_Buscar"
        BT_Buscar.Size = New Size(100, 32)
        BT_Buscar.TabIndex = 8
        BT_Buscar.Text = "Buscar"
        ' 
        ' lblOperador_h
        ' 
        lblOperador_h.Location = New Point(261, 56)
        lblOperador_h.Name = "lblOperador_h"
        lblOperador_h.Size = New Size(69, 23)
        lblOperador_h.TabIndex = 4
        lblOperador_h.Text = "Operador:"
        ' 
        ' lblMaquina_h
        ' 
        lblMaquina_h.Location = New Point(3, 56)
        lblMaquina_h.Name = "lblMaquina_h"
        lblMaquina_h.Size = New Size(46, 20)
        lblMaquina_h.TabIndex = 6
        lblMaquina_h.Text = "Máquina:"
        ' 
        ' CB_Operador_h
        ' 
        CB_Operador_h.DropDownStyle = ComboBoxStyle.DropDownList
        CB_Operador_h.Location = New Point(325, 56)
        CB_Operador_h.Name = "CB_Operador_h"
        CB_Operador_h.Size = New Size(200, 23)
        CB_Operador_h.TabIndex = 5
        ' 
        ' CB_Maquina_h
        ' 
        CB_Maquina_h.DropDownStyle = ComboBoxStyle.DropDownList
        CB_Maquina_h.Location = New Point(55, 53)
        CB_Maquina_h.Name = "CB_Maquina_h"
        CB_Maquina_h.Size = New Size(200, 23)
        CB_Maquina_h.TabIndex = 7
        ' 
        ' Eliminar
        ' 
        Eliminar.HeaderText = "Eliminar"
        Eliminar.Image = My.Resources.Resources.delete
        Eliminar.Name = "Eliminar"
        ' 
        ' OP_CaptureRecordSimple
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(880, 600)
        Controls.Add(TabMain)
        Name = "OP_CaptureRecordSimple"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Captura de Consumos de Combustible"
        GB_DatosBase.ResumeLayout(False)
        GB_Consumo.ResumeLayout(False)
        GB_Consumo.PerformLayout()
        GB_Resultados.ResumeLayout(False)
        GB_Resultados.PerformLayout()
        TabMain.ResumeLayout(False)
        TabCaptura.ResumeLayout(False)
        TabHistorial.ResumeLayout(False)
        pnlInferior.ResumeLayout(False)
        CType(DGV_Registros, ComponentModel.ISupportInitialize).EndInit()
        pnlFiltros.ResumeLayout(False)
        ResumeLayout(False)
    End Sub


    Friend WithEvents GB_DatosBase As GroupBox
    Friend WithEvents lblFecha As Label
    Friend WithEvents DTP_Fecha As DateTimePicker
    Friend WithEvents lblOperador As Label
    Friend WithEvents CB_Operador As ComboBox
    Friend WithEvents lblMaquina As Label
    Friend WithEvents CB_Maquina As ComboBox
    Friend WithEvents lblTanque As Label
    Friend WithEvents RB_MainTank As RadioButton
    Friend WithEvents RB_SecondaryTank As RadioButton
    Friend WithEvents RB_Movil As RadioButton
    Friend WithEvents GB_Consumo As GroupBox
    Friend WithEvents lblLitros As Label
    Friend WithEvents TB_Litros As TextBox
    Friend WithEvents lblCuenta As Label
    Friend WithEvents TB_CuentaLitros As TextBox
    Friend WithEvents LB_LabelHorometro As Label
    Friend WithEvents TB_Horometro As TextBox
    Friend WithEvents LB_UnidadMedida As Label
    Friend WithEvents LB_Info As Label
    Friend WithEvents GB_Resultados As GroupBox
    Friend WithEvents lblDif As Label
    Friend WithEvents TB_Diferencia As TextBox
    Friend WithEvents lblRend As Label
    Friend WithEvents TB_Rendimiento As TextBox
    Friend WithEvents lblObs As Label
    Friend WithEvents TB_Observacion As TextBox
    Friend WithEvents lblTanq As Label
    Friend WithEvents TB_Tanque As TextBox
    Friend WithEvents PN_Tanque As Panel
    Friend WithEvents BT_Guardar As Button
    Friend WithEvents BT_Limpiar As Button
    Friend WithEvents TabMain As TabControl
    Friend WithEvents TabCaptura As TabPage
    Friend WithEvents TabHistorial As TabPage
    Friend WithEvents DGV_Registros As DataGridView
    Friend WithEvents pnlInferior As Panel
    Friend WithEvents BT_Exportar As Button
    Friend WithEvents pnlFiltros As Panel
    Friend WithEvents lblDesde_h As Label
    Friend WithEvents DTP_Desde As DateTimePicker
    Friend WithEvents lblHasta_h As Label
    Friend WithEvents DTP_Hasta As DateTimePicker
    Friend WithEvents lblOperador_h As Label
    Friend WithEvents CB_Operador_h As ComboBox
    Friend WithEvents lblMaquina_h As Label
    Friend WithEvents CB_Maquina_h As ComboBox
    Friend WithEvents BT_Buscar As Button
    Friend WithEvents BT_LimpiarHistorial As Button
    Friend WithEvents Eliminar As DataGridViewImageColumn
End Class
