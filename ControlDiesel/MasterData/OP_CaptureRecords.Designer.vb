<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OP_CaptureRecords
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(OP_CaptureRecords))
        LB_SelectMachine = New Label()
        CB_MachinesList = New ComboBox()
        LB_OperatorName = New Label()
        CB_OperatorsList = New ComboBox()
        PB_MachinePicture = New PictureBox()
        LB_SetCounterValue = New Label()
        TB_CounterValue = New TextBox()
        LB_LitersQuantity = New Label()
        TB_LitersQuantity = New TextBox()
        LB_CounterLiters = New Label()
        TB_CounterLiters = New TextBox()
        LB_Verification = New Label()
        TB_ValueVerification = New TextBox()
        PN_ColorIndicator = New Panel()
        LB_DifferenceValue = New Label()
        TB_DifferenceValue = New TextBox()
        LB_Calculation = New Label()
        TB_PerformanceValue = New TextBox()
        LB_TankStatus = New Label()
        TB_TankQuantity = New TextBox()
        GB_CaptureData = New GroupBox()
        BT_Refresh = New Button()
        LB_LastLitersCounter = New Label()
        LB_CounterValue = New Label()
        LB_LastOperatorName = New Label()
        LB_LastOperator = New Label()
        LB_Liters2 = New Label()
        LB_Liters = New Label()
        LB_UnitOfMeasure = New Label()
        BT_SaveData = New Button()
        GB_DisplayData = New GroupBox()
        DGV_DisplayData = New DataGridView()
        BT_UpdateChanges = New Button()
        CType(PB_MachinePicture, ComponentModel.ISupportInitialize).BeginInit()
        GB_CaptureData.SuspendLayout()
        GB_DisplayData.SuspendLayout()
        CType(DGV_DisplayData, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' LB_SelectMachine
        ' 
        LB_SelectMachine.AutoSize = True
        LB_SelectMachine.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LB_SelectMachine.Location = New Point(25, 41)
        LB_SelectMachine.Name = "LB_SelectMachine"
        LB_SelectMachine.Size = New Size(117, 20)
        LB_SelectMachine.TabIndex = 0
        LB_SelectMachine.Text = "Lista de equipos"
        ' 
        ' CB_MachinesList
        ' 
        CB_MachinesList.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        CB_MachinesList.FormattingEnabled = True
        CB_MachinesList.Location = New Point(148, 38)
        CB_MachinesList.Name = "CB_MachinesList"
        CB_MachinesList.Size = New Size(265, 28)
        CB_MachinesList.TabIndex = 1
        ' 
        ' LB_OperatorName
        ' 
        LB_OperatorName.AutoSize = True
        LB_OperatorName.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LB_OperatorName.Location = New Point(475, 41)
        LB_OperatorName.Name = "LB_OperatorName"
        LB_OperatorName.Size = New Size(143, 20)
        LB_OperatorName.TabIndex = 2
        LB_OperatorName.Text = "Lista de operadores:"
        ' 
        ' CB_OperatorsList
        ' 
        CB_OperatorsList.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        CB_OperatorsList.FormattingEnabled = True
        CB_OperatorsList.Location = New Point(624, 38)
        CB_OperatorsList.Name = "CB_OperatorsList"
        CB_OperatorsList.Size = New Size(364, 28)
        CB_OperatorsList.TabIndex = 3
        ' 
        ' PB_MachinePicture
        ' 
        PB_MachinePicture.BorderStyle = BorderStyle.Fixed3D
        PB_MachinePicture.Location = New Point(1037, 26)
        PB_MachinePicture.Name = "PB_MachinePicture"
        PB_MachinePicture.Size = New Size(374, 212)
        PB_MachinePicture.SizeMode = PictureBoxSizeMode.StretchImage
        PB_MachinePicture.TabIndex = 4
        PB_MachinePicture.TabStop = False
        ' 
        ' LB_SetCounterValue
        ' 
        LB_SetCounterValue.AutoSize = True
        LB_SetCounterValue.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LB_SetCounterValue.Location = New Point(25, 79)
        LB_SetCounterValue.Name = "LB_SetCounterValue"
        LB_SetCounterValue.Size = New Size(86, 20)
        LB_SetCounterValue.TabIndex = 5
        LB_SetCounterValue.Text = "Horometro:"
        ' 
        ' TB_CounterValue
        ' 
        TB_CounterValue.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        TB_CounterValue.Location = New Point(126, 76)
        TB_CounterValue.Name = "TB_CounterValue"
        TB_CounterValue.Size = New Size(129, 27)
        TB_CounterValue.TabIndex = 6
        TB_CounterValue.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_LitersQuantity
        ' 
        LB_LitersQuantity.AutoSize = True
        LB_LitersQuantity.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LB_LitersQuantity.Location = New Point(327, 79)
        LB_LitersQuantity.Name = "LB_LitersQuantity"
        LB_LitersQuantity.Size = New Size(110, 20)
        LB_LitersQuantity.TabIndex = 7
        LB_LitersQuantity.Text = "Litros cargados"
        ' 
        ' TB_LitersQuantity
        ' 
        TB_LitersQuantity.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        TB_LitersQuantity.Location = New Point(445, 76)
        TB_LitersQuantity.Name = "TB_LitersQuantity"
        TB_LitersQuantity.Size = New Size(99, 27)
        TB_LitersQuantity.TabIndex = 8
        TB_LitersQuantity.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_CounterLiters
        ' 
        LB_CounterLiters.AutoSize = True
        LB_CounterLiters.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LB_CounterLiters.Location = New Point(624, 112)
        LB_CounterLiters.Name = "LB_CounterLiters"
        LB_CounterLiters.Size = New Size(95, 20)
        LB_CounterLiters.TabIndex = 9
        LB_CounterLiters.Text = "Cuenta litros:"
        ' 
        ' TB_CounterLiters
        ' 
        TB_CounterLiters.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        TB_CounterLiters.Location = New Point(787, 105)
        TB_CounterLiters.Name = "TB_CounterLiters"
        TB_CounterLiters.Size = New Size(129, 27)
        TB_CounterLiters.TabIndex = 10
        TB_CounterLiters.TextAlign = HorizontalAlignment.Right
        ' 
        ' LB_Verification
        ' 
        LB_Verification.AutoSize = True
        LB_Verification.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LB_Verification.Location = New Point(25, 154)
        LB_Verification.Name = "LB_Verification"
        LB_Verification.Size = New Size(111, 20)
        LB_Verification.TabIndex = 11
        LB_Verification.Text = "Comprobación:"
        ' 
        ' TB_ValueVerification
        ' 
        TB_ValueVerification.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        TB_ValueVerification.Location = New Point(142, 151)
        TB_ValueVerification.Name = "TB_ValueVerification"
        TB_ValueVerification.ReadOnly = True
        TB_ValueVerification.Size = New Size(143, 27)
        TB_ValueVerification.TabIndex = 12
        TB_ValueVerification.TextAlign = HorizontalAlignment.Center
        ' 
        ' PN_ColorIndicator
        ' 
        PN_ColorIndicator.BackColor = Color.Lime
        PN_ColorIndicator.Location = New Point(307, 171)
        PN_ColorIndicator.Name = "PN_ColorIndicator"
        PN_ColorIndicator.Size = New Size(79, 10)
        PN_ColorIndicator.TabIndex = 13
        ' 
        ' LB_DifferenceValue
        ' 
        LB_DifferenceValue.AutoSize = True
        LB_DifferenceValue.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LB_DifferenceValue.Location = New Point(304, 150)
        LB_DifferenceValue.Name = "LB_DifferenceValue"
        LB_DifferenceValue.Size = New Size(77, 20)
        LB_DifferenceValue.TabIndex = 14
        LB_DifferenceValue.Text = "Diferencia"
        ' 
        ' TB_DifferenceValue
        ' 
        TB_DifferenceValue.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        TB_DifferenceValue.Location = New Point(392, 151)
        TB_DifferenceValue.Name = "TB_DifferenceValue"
        TB_DifferenceValue.ReadOnly = True
        TB_DifferenceValue.Size = New Size(75, 27)
        TB_DifferenceValue.TabIndex = 15
        TB_DifferenceValue.TextAlign = HorizontalAlignment.Center
        ' 
        ' LB_Calculation
        ' 
        LB_Calculation.AutoSize = True
        LB_Calculation.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LB_Calculation.Location = New Point(491, 154)
        LB_Calculation.Name = "LB_Calculation"
        LB_Calculation.Size = New Size(94, 20)
        LB_Calculation.TabIndex = 16
        LB_Calculation.Text = "Rendimiento"
        ' 
        ' TB_PerformanceValue
        ' 
        TB_PerformanceValue.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        TB_PerformanceValue.Location = New Point(591, 151)
        TB_PerformanceValue.Name = "TB_PerformanceValue"
        TB_PerformanceValue.ReadOnly = True
        TB_PerformanceValue.Size = New Size(103, 27)
        TB_PerformanceValue.TabIndex = 17
        TB_PerformanceValue.TextAlign = HorizontalAlignment.Center
        ' 
        ' LB_TankStatus
        ' 
        LB_TankStatus.AutoSize = True
        LB_TankStatus.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        LB_TankStatus.Location = New Point(711, 154)
        LB_TankStatus.Name = "LB_TankStatus"
        LB_TankStatus.Size = New Size(167, 20)
        LB_TankStatus.TabIndex = 18
        LB_TankStatus.Text = "Saldo de litros en pipa:"
        ' 
        ' TB_TankQuantity
        ' 
        TB_TankQuantity.BackColor = SystemColors.Window
        TB_TankQuantity.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        TB_TankQuantity.Location = New Point(884, 151)
        TB_TankQuantity.Name = "TB_TankQuantity"
        TB_TankQuantity.ReadOnly = True
        TB_TankQuantity.Size = New Size(97, 27)
        TB_TankQuantity.TabIndex = 19
        TB_TankQuantity.TextAlign = HorizontalAlignment.Center
        ' 
        ' GB_CaptureData
        ' 
        GB_CaptureData.Controls.Add(BT_Refresh)
        GB_CaptureData.Controls.Add(LB_LastLitersCounter)
        GB_CaptureData.Controls.Add(LB_CounterValue)
        GB_CaptureData.Controls.Add(LB_LastOperatorName)
        GB_CaptureData.Controls.Add(LB_LastOperator)
        GB_CaptureData.Controls.Add(PB_MachinePicture)
        GB_CaptureData.Controls.Add(LB_Liters2)
        GB_CaptureData.Controls.Add(LB_Liters)
        GB_CaptureData.Controls.Add(LB_UnitOfMeasure)
        GB_CaptureData.Controls.Add(BT_SaveData)
        GB_CaptureData.Controls.Add(LB_SelectMachine)
        GB_CaptureData.Controls.Add(CB_MachinesList)
        GB_CaptureData.Controls.Add(TB_TankQuantity)
        GB_CaptureData.Controls.Add(LB_OperatorName)
        GB_CaptureData.Controls.Add(LB_TankStatus)
        GB_CaptureData.Controls.Add(CB_OperatorsList)
        GB_CaptureData.Controls.Add(TB_PerformanceValue)
        GB_CaptureData.Controls.Add(LB_SetCounterValue)
        GB_CaptureData.Controls.Add(LB_Calculation)
        GB_CaptureData.Controls.Add(TB_CounterValue)
        GB_CaptureData.Controls.Add(TB_DifferenceValue)
        GB_CaptureData.Controls.Add(LB_LitersQuantity)
        GB_CaptureData.Controls.Add(LB_DifferenceValue)
        GB_CaptureData.Controls.Add(TB_LitersQuantity)
        GB_CaptureData.Controls.Add(PN_ColorIndicator)
        GB_CaptureData.Controls.Add(LB_CounterLiters)
        GB_CaptureData.Controls.Add(TB_ValueVerification)
        GB_CaptureData.Controls.Add(TB_CounterLiters)
        GB_CaptureData.Controls.Add(LB_Verification)
        GB_CaptureData.Location = New Point(21, 40)
        GB_CaptureData.Name = "GB_CaptureData"
        GB_CaptureData.Size = New Size(1431, 348)
        GB_CaptureData.TabIndex = 21
        GB_CaptureData.TabStop = False
        GB_CaptureData.Text = "Datos del consumo"
        ' 
        ' BT_Refresh
        ' 
        BT_Refresh.Image = CType(resources.GetObject("BT_Refresh.Image"), Image)
        BT_Refresh.Location = New Point(987, 147)
        BT_Refresh.Name = "BT_Refresh"
        BT_Refresh.Size = New Size(38, 35)
        BT_Refresh.TabIndex = 28
        BT_Refresh.UseVisualStyleBackColor = True
        ' 
        ' LB_LastLitersCounter
        ' 
        LB_LastLitersCounter.AutoSize = True
        LB_LastLitersCounter.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        LB_LastLitersCounter.Location = New Point(624, 79)
        LB_LastLitersCounter.Name = "LB_LastLitersCounter"
        LB_LastLitersCounter.Size = New Size(158, 20)
        LB_LastLitersCounter.TabIndex = 27
        LB_LastLitersCounter.Text = "Último Cuenta Litros:"
        ' 
        ' LB_CounterValue
        ' 
        LB_CounterValue.AutoSize = True
        LB_CounterValue.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        LB_CounterValue.Location = New Point(1037, 302)
        LB_CounterValue.Name = "LB_CounterValue"
        LB_CounterValue.Size = New Size(21, 20)
        LB_CounterValue.TabIndex = 26
        LB_CounterValue.Text = "..."
        ' 
        ' LB_LastOperatorName
        ' 
        LB_LastOperatorName.AutoSize = True
        LB_LastOperatorName.Location = New Point(1037, 269)
        LB_LastOperatorName.Name = "LB_LastOperatorName"
        LB_LastOperatorName.Size = New Size(18, 20)
        LB_LastOperatorName.TabIndex = 25
        LB_LastOperatorName.Text = "..."
        ' 
        ' LB_LastOperator
        ' 
        LB_LastOperator.AutoSize = True
        LB_LastOperator.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        LB_LastOperator.Location = New Point(1037, 241)
        LB_LastOperator.Name = "LB_LastOperator"
        LB_LastOperator.Size = New Size(120, 20)
        LB_LastOperator.TabIndex = 24
        LB_LastOperator.Text = "Último registro:"
        ' 
        ' LB_Liters2
        ' 
        LB_Liters2.AutoSize = True
        LB_Liters2.Location = New Point(914, 109)
        LB_Liters2.Name = "LB_Liters2"
        LB_Liters2.Size = New Size(45, 20)
        LB_Liters2.TabIndex = 23
        LB_Liters2.Text = "Litros"
        ' 
        ' LB_Liters
        ' 
        LB_Liters.AutoSize = True
        LB_Liters.Location = New Point(546, 79)
        LB_Liters.Name = "LB_Liters"
        LB_Liters.Size = New Size(45, 20)
        LB_Liters.TabIndex = 22
        LB_Liters.Text = "Litros"
        ' 
        ' LB_UnitOfMeasure
        ' 
        LB_UnitOfMeasure.AutoSize = True
        LB_UnitOfMeasure.Location = New Point(257, 79)
        LB_UnitOfMeasure.Name = "LB_UnitOfMeasure"
        LB_UnitOfMeasure.Size = New Size(48, 20)
        LB_UnitOfMeasure.TabIndex = 21
        LB_UnitOfMeasure.Text = "Horas"
        ' 
        ' BT_SaveData
        ' 
        BT_SaveData.BackColor = SystemColors.ButtonFace
        BT_SaveData.ForeColor = SystemColors.ControlText
        BT_SaveData.Image = My.Resources.Resources.save_icon
        BT_SaveData.ImageAlign = ContentAlignment.MiddleLeft
        BT_SaveData.Location = New Point(822, 203)
        BT_SaveData.Name = "BT_SaveData"
        BT_SaveData.Size = New Size(172, 39)
        BT_SaveData.TabIndex = 20
        BT_SaveData.Text = "Registrar Consumo"
        BT_SaveData.TextAlign = ContentAlignment.MiddleRight
        BT_SaveData.UseVisualStyleBackColor = False
        ' 
        ' GB_DisplayData
        ' 
        GB_DisplayData.Controls.Add(DGV_DisplayData)
        GB_DisplayData.Location = New Point(21, 394)
        GB_DisplayData.Name = "GB_DisplayData"
        GB_DisplayData.Size = New Size(1797, 333)
        GB_DisplayData.TabIndex = 22
        GB_DisplayData.TabStop = False
        GB_DisplayData.Text = "Registro de consumos de diesel"
        ' 
        ' DGV_DisplayData
        ' 
        DGV_DisplayData.AllowUserToAddRows = False
        DGV_DisplayData.AllowUserToDeleteRows = False
        DGV_DisplayData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DGV_DisplayData.Dock = DockStyle.Fill
        DGV_DisplayData.Location = New Point(3, 23)
        DGV_DisplayData.Name = "DGV_DisplayData"
        DGV_DisplayData.RowHeadersWidth = 51
        DGV_DisplayData.RowTemplate.Height = 29
        DGV_DisplayData.Size = New Size(1791, 307)
        DGV_DisplayData.TabIndex = 0
        ' 
        ' BT_UpdateChanges
        ' 
        BT_UpdateChanges.Image = CType(resources.GetObject("BT_UpdateChanges.Image"), Image)
        BT_UpdateChanges.Location = New Point(1748, 342)
        BT_UpdateChanges.Name = "BT_UpdateChanges"
        BT_UpdateChanges.Size = New Size(53, 46)
        BT_UpdateChanges.TabIndex = 23
        BT_UpdateChanges.UseVisualStyleBackColor = True
        ' 
        ' OP_CaptureRecords
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonHighlight
        ClientSize = New Size(1846, 754)
        Controls.Add(BT_UpdateChanges)
        Controls.Add(GB_DisplayData)
        Controls.Add(GB_CaptureData)
        Name = "OP_CaptureRecords"
        Text = "Captura de consumos de diesel"
        WindowState = FormWindowState.Maximized
        CType(PB_MachinePicture, ComponentModel.ISupportInitialize).EndInit()
        GB_CaptureData.ResumeLayout(False)
        GB_CaptureData.PerformLayout()
        GB_DisplayData.ResumeLayout(False)
        CType(DGV_DisplayData, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents LB_SelectMachine As Label
    Friend WithEvents CB_MachinesList As ComboBox
    Friend WithEvents LB_OperatorName As Label
    Friend WithEvents CB_OperatorsList As ComboBox
    Friend WithEvents PB_MachinePicture As PictureBox
    Friend WithEvents LB_SetCounterValue As Label
    Friend WithEvents TB_CounterValue As TextBox
    Friend WithEvents LB_LitersQuantity As Label
    Friend WithEvents TB_LitersQuantity As TextBox
    Friend WithEvents LB_CounterLiters As Label
    Friend WithEvents TB_CounterLiters As TextBox
    Friend WithEvents LB_Verification As Label
    Friend WithEvents TB_ValueVerification As TextBox
    Friend WithEvents PN_ColorIndicator As Panel
    Friend WithEvents LB_DifferenceValue As Label
    Friend WithEvents TB_DifferenceValue As TextBox
    Friend WithEvents LB_Calculation As Label
    Friend WithEvents TB_PerformanceValue As TextBox
    Friend WithEvents LB_TankStatus As Label
    Friend WithEvents TB_TankQuantity As TextBox
    Friend WithEvents GB_CaptureData As GroupBox
    Friend WithEvents BT_SaveData As Button
    Friend WithEvents LB_Liters2 As Label
    Friend WithEvents LB_Liters As Label
    Friend WithEvents LB_UnitOfMeasure As Label
    Friend WithEvents GB_DisplayData As GroupBox
    Friend WithEvents DGV_DisplayData As DataGridView
    Friend WithEvents LB_LastOperatorName As Label
    Friend WithEvents LB_LastOperator As Label
    Friend WithEvents LB_CounterValue As Label
    Friend WithEvents BT_UpdateChanges As Button
    Friend WithEvents LB_LastLitersCounter As Label
    Friend WithEvents BT_Refresh As Button
End Class
