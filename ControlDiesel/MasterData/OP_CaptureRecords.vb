Imports System.Globalization
Imports System.Text.RegularExpressions

Public Class OP_CaptureRecords
    Dim Machines As New CL_Machines
    Dim Operators As New CL_Operators
    Dim ConsumptionRecord As New CL_DieselConsumption
    Dim TankDielel As New CL_TankDiesel
    Dim G_ControlType As Integer = 0 'Kilometros/Horas
    Dim G_ControlName As String = ""
    Dim G_CounterOld As Decimal = 0.0 'Kilometros/Horometro
    Dim G_CurrentCounter As Decimal = 0.0 'Kilometros/Horometro
    Dim G_CounterX As Char = ""
    Dim G_CurrentLitersCounter As Decimal = 0.0

    'IDs de items a modificar
    Private Shared ListofItems As New List(Of Integer)()
    Public Enum TankOption As Byte
        Principal = 1
        Secundario = 2
        Movil = 3
    End Enum

    Private Sub OP_CaptureRecords_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RB_MainTank.Tag = TankOption.Principal
        RB_SecondaryTank.Tag = TankOption.Secundario
        RBMovil.Tag = TankOption.Movil
        RB_MainTank.Checked = True ' Valor por defecto
        InitializationOfFields()
    End Sub



    Private Sub CB_MachinesList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CB_MachinesList.SelectedIndexChanged
        Dim Items As String() = CB_MachinesList.SelectedItem.split(" - ")
        'Items(0) 'Machine ID
        Machines.MACHID = Items(0)

        Dim MachineDetails As DataTable = Machines.GetMachineDetails()
        For Each Item As Object In MachineDetails.Rows
            'Values under machine image
            LB_LastOperatorName.Text = "Operador: " & Item(7).ToString.Trim() & " " & Item(8).ToString.Trim() & " " & Item(9).ToString.Trim()
            LB_CounterValue.Text = Item(5).ToString.Trim() & ": " & CDec(Item(6)).ToString("###,###,###.##")
            G_ControlType = Item(4) 'Tipo de control
            G_ControlName = Item(5).ToString 'Horometro/Kilometraje
            G_CurrentCounter = CDec(Item(6)) 'Value Horometro/Kilometraje
            G_CounterX = Item(10).ToString 'Con/sin horometro/kilometraje

            If G_CounterX = vbNullChar Then
                TB_CounterValue.Enabled = False
                TB_CounterValue.Text = "0"
                TB_CounterValue.TextAlign = HorizontalAlignment.Center
            Else
                TB_CounterValue.Enabled = True
                TB_CounterValue.Text = ""
                TB_CounterValue.TextAlign = HorizontalAlignment.Right
            End If

            'Under definition
            Select Case Items(0)
                Case 1
                    PB_MachinePicture.Image = My.Resources._1
                Case 2
                    PB_MachinePicture.Image = My.Resources._2
                Case 3
                    PB_MachinePicture.Image = My.Resources.Ejemplo
            End Select

            If G_ControlType = 1 Then 'Kilometros
                LB_SetCounterValue.Text = "Kilómetraje"
                LB_UnitOfMeasure.Text = "KM"
            Else 'Horas
                LB_SetCounterValue.Text = "Horómetro"
                LB_UnitOfMeasure.Text = "HRS"
            End If
        Next

        TankBalanceCheck()
    End Sub

    Private Sub BT_SaveData_Click(sender As Object, e As EventArgs) Handles BT_SaveData.Click
        Dim ConsumptionRecord As New CL_DieselConsumption

        If CB_MachinesList.SelectedIndex <> -1 Then
            If CB_OperatorsList.SelectedIndex <> -1 Then
                Dim SelectedMachine As String() = CB_MachinesList.SelectedItem.split(" - ")
                Dim SelectedOperator As String() = CB_OperatorsList.SelectedItem.split(" - ")

                If TB_CounterValue.Text <> "" And TB_LitersQuantity.Text <> "" And TB_CounterLiters.Text <> "" Then
                    'Items(0) 'Machine ID
                    Machines.MACHID = SelectedMachine(0)

                    Dim MachineDetails As DataTable = Machines.GetMachineDetails()
                    For Each SelectedMachineItem As Object In MachineDetails.Rows
                        ConsumptionRecord.TYPEID = SelectedMachineItem(1)
                        ConsumptionRecord.TYPENAME = SelectedMachineItem(3).ToString.Trim()
                        ConsumptionRecord.OPERID = CInt(SelectedOperator(0))
                        ConsumptionRecord.OPERNAME = SelectedOperator(1).ToString.Trim()
                        ConsumptionRecord.MACHID = SelectedMachineItem(0)
                        ConsumptionRecord.MACHNAME = SelectedMachineItem(2).ToString.Trim()
                        ConsumptionRecord.RECLOAD = CDec(TB_LitersQuantity.Text.ToString)
                        ConsumptionRecord.RECCOLOL = G_CurrentLitersCounter
                        If G_CounterX = "X" Then
                            ConsumptionRecord.RECCOOLD = CDec(G_CurrentCounter)
                            ConsumptionRecord.RECCOUNT = CDec(TB_CounterValue.Text.ToString)
                        Else
                            ConsumptionRecord.RECCOOLD = 0.0
                            ConsumptionRecord.RECCOUNT = 0.0
                        End If
                        If SelectedMachineItem(4) = 1 Then
                            ConsumptionRecord.RECUOM = "KMS"
                        Else
                            ConsumptionRecord.RECUOM = "HRS"
                        End If
                        ConsumptionRecord.RECCOLIT = CDec(TB_CounterLiters.Text.ToString)
                        ConsumptionRecord.RECCHECK = CDec(TB_ValueVerification.Text.ToString)
                        ConsumptionRecord.RECDIFFE = CDec(TB_DifferenceValue.Text.ToString)
                        ConsumptionRecord.RECPERF = CDec(TB_PerformanceValue.Text.ToString)
                        ConsumptionRecord.TANKSTOL = CDec(TB_TankQuantity.Text.ToString)
                        ConsumptionRecord.TANKSTAT = CDec(TB_TankQuantity.Text.ToString) - CDec(TB_LitersQuantity.Text)
                        If ConsumptionRecord.InsertRecordOfConsumption() Then
                            If CDec(TB_TankQuantity.Text) > 0 Then
                                TankDielel.TANKBALA = CDec(TB_TankQuantity.Text) - CDec(TB_LitersQuantity.Text)
                            Else
                                TankDielel.TANKBALA = 0.0
                            End If
                            TankDielel.UpdateTankBalance()
                            Machines.COUNTER = CDec(TB_CounterValue.Text)
                            Machines.UpdateMachineCounter()
                            Machines.LASTOPER = SelectedOperator(0)
                            Machines.UpdateMachineOperator()
                            InitializationOfFields()
                        End If

                        DisplayRecords()
                    Next
                Else
                    MessageBox.Show("Verique que los campos hayan sido completados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
            Else
                MessageBox.Show("Seleccione un operador.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If
        Else
            MessageBox.Show("Seleccione una maquina.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

    End Sub

    ' Esta función filtra los caracteres permitidos en el TextBox
    Private Function FiltrarCaracteresNumericos(ByRef textBox As TextBox, ByVal e As KeyPressEventArgs) As Boolean
        ' Lista de caracteres permitidos
        Dim caracteresPermitidos As String = "0123456789,."

        ' Verificar si el carácter presionado está en la lista de permitidos
        If Not (caracteresPermitidos.Contains(e.KeyChar) OrElse e.KeyChar = ChrW(Keys.Back) OrElse e.KeyChar = ChrW(Keys.Delete)) Then
            ' Si no está permitido, cancelar la entrada del carácter
            e.Handled = True
            Return False
        End If

        Return True
    End Function

    Private Sub TB_CounterValue_KeyPress(sender As Object, e As EventArgs)

        FiltrarCaracteresNumericos(DirectCast(sender, TextBox), e)
    End Sub

    Private Sub TB_LitersQuantity_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TB_LitersQuantity.KeyPress
        FiltrarCaracteresNumericos(DirectCast(sender, TextBox), e)
    End Sub

    Private Sub TB_CounterLiters_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TB_CounterLiters.KeyPress
        FiltrarCaracteresNumericos(DirectCast(sender, TextBox), e)
    End Sub

    Private Sub TB_CounterLiters_Leave(sender As Object, e As EventArgs) Handles TB_CounterLiters.Leave

        'Realizar comprobación sumando litros cargados más último valor de cuenta litros y debe coincidir con valor de cuenta litros 
        Dim Calculation As Decimal = 0.0
        Dim PerformanceCalculation As Decimal = 0.0

        'Verificación de diferencias
        'TB_CounterValue - Kilometraje/horometro
        'TB_LitersQuantity - cantidad de litros cargados
        'TB_CounterLiters - cuenta litros

        If CDec(TB_CounterLiters.Text) > G_CurrentCounter Then
            If TB_CounterValue.Text <> "" And TB_LitersQuantity.Text <> "" And TB_CounterLiters.Text <> "" Then
                Dim Temp_LitersCounter As Decimal = ConsumptionRecord.GetLastLitersCounter()
                'Cuenta litros inicial
                If Temp_LitersCounter = 0.0 Then
                    Temp_LitersCounter = TankDielel.GetFirstLitersCounter()
                End If

                'Cuenta litros capturado - último cuenta litros
                Calculation = CDec(TB_CounterLiters.Text) - Temp_LitersCounter

                'Si la carga no tiene diferencias
                If Calculation = CDec(TB_LitersQuantity.Text) Then
                    TB_DifferenceValue.Text = 0
                    TB_ValueVerification.Text = Temp_LitersCounter
                    PN_ColorIndicator.BackColor = Color.GreenYellow
                Else
                    'En caso de una diferencia se muestra
                    TB_DifferenceValue.Text = CDec(TB_CounterLiters.Text) - (Temp_LitersCounter + CDec(TB_LitersQuantity.Text))
                    TB_ValueVerification.Text = Temp_LitersCounter
                    PN_ColorIndicator.BackColor = Color.Red
                End If
            End If

            'Si funciona horometro/kilometraje
            If G_CounterX = "X" Then
                'Kilometros
                If G_ControlType = 1 Then
                    'Para kilómetros por litro = (km actual - km carga anterior )/ litros
                    PerformanceCalculation = (CDec(TB_CounterValue.Text) - G_CurrentCounter) / CDec(TB_LitersQuantity.Text)
                    TB_PerformanceValue.Text = PerformanceCalculation.ToString("###,###,###.##")
                Else 'Horas
                    'cuando son por horas son litros/hora = 200 litros /( horometro actual - horometro carga anterior )
                    PerformanceCalculation = CDec(TB_LitersQuantity.Text) / (CDec(TB_CounterValue.Text) - G_CurrentCounter)
                    TB_PerformanceValue.Text = PerformanceCalculation.ToString("###,###,###.##")
                End If
            Else
                PerformanceCalculation = 0.0
                TB_PerformanceValue.Text = "0"
            End If

            TankBalanceCheck()

        Else
            MessageBox.Show("El contador actual debe ser mayor al registro anterior.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub TankBalanceCheck()
        Dim TankBalance As Decimal = 0.0


        TankBalance = TankDielel.GetTankBalance()
        If TankBalance = 0.0 Then
            TankBalance = TankDielel.GetTankLoadQuantity()
            TB_TankQuantity.Text = TankBalance.ToString("###,###,###.##")
        Else
            TB_TankQuantity.Text = TankBalance.ToString("###,###,###.##")
        End If
        If TankBalance <= 7000.0 Then
            TB_TankQuantity.BackColor = Color.Red
        ElseIf TankBalance > 7000.0 And TankBalance < 10000.0 Then
            TB_TankQuantity.BackColor = Color.Orange
        Else
            TB_TankQuantity.BackColor = Color.GreenYellow
        End If
    End Sub



    ''' <summary>
    ''' obtenemos nuevo valor 
    ''' </summary>
    ''' <returns></returns>
    Private Function GetSelectedOption() As TankOption
        Dim rbs = New RadioButton() {RB_MainTank, RB_SecondaryTank, RBMovil}
        Dim rbSel = rbs.FirstOrDefault(Function(r) r.Checked)
        If rbSel Is Nothing OrElse rbSel.Tag Is Nothing Then Return TankOption.Principal
        Return CType(rbSel.Tag, TankOption)
    End Function


    Private Sub DisplayRecords()
    Dim opt As TankOption = GetSelectedOption()
        Dim records As DataTable = ConsumptionRecord.GetConsupmtionRecords(opt)

        DGV_DisplayData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
    DGV_DisplayData.AutoResizeColumns()
    DGV_DisplayData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
    DGV_DisplayData.DataSource = records
End Sub

    Private Sub InitializationOfFields()
        Dim ListOfMachines As DataTable = Machines.GetListOfMachines()
        Dim Temp_LitersCountes As Decimal = 0.0

        CB_MachinesList.Items.Clear()
        For Each Item As Object In ListOfMachines.Rows
            CB_MachinesList.Items.Add(Item(0) & " - " & Item(3).ToString.Trim() & " - " & Item(2).ToString.Trim())
        Next

        CB_MachinesList.Text = "Elija un equipo"

        CB_OperatorsList.Items.Clear()
        Dim ListOfOperators As DataTable = Operators.GetListOfOperators()
        For Each Item As Object In ListOfOperators.Rows
            CB_OperatorsList.Items.Add(Item(0) & " - " & Item(1).ToString.Trim() & " " & Item(2).ToString.Trim() & " " & Item(3).ToString.Trim())
        Next

        CB_OperatorsList.Text = "Seleccione un operador"

        TB_CounterValue.Enabled = True
        TB_CounterValue.Text = ""
        TB_LitersQuantity.Text = ""
        TB_CounterLiters.Text = ""
        TB_ValueVerification.Text = ""
        TB_DifferenceValue.Text = ""
        TB_PerformanceValue.Text = ""
        TB_TankQuantity.Text = ""
        TB_TankQuantity.BackColor = Color.White

        LB_LastOperatorName.Text = "..."
        LB_CounterValue.Text = "..."

        PN_ColorIndicator.BackColor = Color.White

        PB_MachinePicture.Image = Nothing

        If ConsumptionRecord.GetLastLitersCounter() <> 0.0 Then
            LB_LastLitersCounter.Text = "Último Cuenta Litros: " + ConsumptionRecord.GetLastLitersCounter().ToString("###,###,###.##") + " Litros"
            G_CurrentLitersCounter = ConsumptionRecord.GetLastLitersCounter()
        Else
            G_CurrentLitersCounter = TankDielel.GetFirstLitersCounter()
            LB_LastLitersCounter.Text = "Último Cuenta Litros: " + G_CurrentLitersCounter.ToString("###,###,###.##") + " Litros"
        End If

        TankBalanceCheck()

        DisplayRecords()
    End Sub

    ' Función para agregar valores al arreglo
    Private Sub AgregarValorAlArreglo(ByVal valor As Integer)
        ListofItems.Add(valor)
    End Sub

    ' Función para devolver los valores del arreglo en una variable tipo arreglo de enteros
    Private Function ObtenerValoresDelArreglo() As Integer()
        Return ListofItems.ToArray()
    End Function

    Private Sub BT_UpdateChanges_Click(sender As Object, e As EventArgs) Handles BT_UpdateChanges.Click
        Dim WithCounter As Char = ""
        Dim DisplayedRow As New DataGridViewRow()
        Dim MachineDetails As New CL_Machines
        Dim MachineDetailsTable As New DataTable
        Dim ListOfRows As Object = ObtenerValoresDelArreglo()
        Dim CalculatedValues As New DataTable

        'Si hay registros modificados
        If ListOfRows.length() > 0 Then
            'Por cada linea modificada
            RemoveDuplicatesInArray()
            MachineDetails.DB_Connection.Open()
            Dim transaction = MachineDetails.DB_Connection.BeginTransaction()
            Try
                For Each Item As Integer In ObtenerValoresDelArreglo().ToList
                    DisplayedRow = DGV_DisplayData.Rows(Item)

                    MachineDetails.MACHID = CInt(DisplayedRow.Cells(3).Value)
                    MachineDetailsTable = MachineDetails.GetMachineDetailsTransaction(MachineDetails.DB_Connection, transaction)

                    For Each Machine As DataRow In MachineDetailsTable.Rows
                        G_ControlType = Machine(4) 'Tipo de control
                        G_ControlName = Machine(5).ToString.Trim() 'Texto Horometro/Kilometraje
                        G_CurrentCounter = CDec(Machine(6)) 'Value Horometro/Kilometraje
                        G_CounterX = Machine(10).ToString 'Con/sin horometro/kilometraje
                        CalculatedValues = CalculationOfDifferencePerformance(DisplayedRow.Cells(6).Value, DisplayedRow.Cells(7).Value, DisplayedRow.Cells(5).Value, DisplayedRow.Cells(9).Value, DisplayedRow.Cells(10).Value)
                        For Each CalculateValue As DataRow In CalculatedValues.Rows
                            DisplayedRow.Cells(11).Value = CalculateValue(0) 'RECCHECK
                            DisplayedRow.Cells(12).Value = CalculateValue(1) 'RECDIFFE
                            DisplayedRow.Cells(13).Value = CalculateValue(2) 'RECPERF
                        Next
                        MachineDetails.MACHID = Machine(0)
                        If G_CounterX = "X" Then
                            MachineDetails.COUNTER = CDec(DisplayedRow.Cells(7).Value)
                        Else
                            MachineDetails.COUNTER = 0.0
                        End If
                        MachineDetails.UpdateMachineCounterTransaction(MachineDetails.DB_Connection, transaction)
                    Next

                    'calcular diferencia entre cantidad nueva y anterior

                    Dim DisplayDisplayedRow As New CL_DieselConsumption(
                        DisplayedRow.Cells(0).Value,'RECID
                        DisplayedRow.Cells(1).Value,'RECDATE
                        DisplayedRow.Cells(2).Value,'TYPENAME
                        DisplayedRow.Cells(3).Value,'MACHID
                        DisplayedRow.Cells(4).Value,'MACHNAME
                        DisplayedRow.Cells(5).Value,'RECLOAD
                        DisplayedRow.Cells(6).Value,'RECCOOLD
                        DisplayedRow.Cells(7).Value,'RECCOUNT
                        DisplayedRow.Cells(8).Value,'RECUOM
                        DisplayedRow.Cells(9).Value,'RECCOLOL
                        DisplayedRow.Cells(10).Value,'RECCOLIT
                        DisplayedRow.Cells(11).Value,'RECCHECK
                        DisplayedRow.Cells(12).Value,'RECDIFFE
                        DisplayedRow.Cells(13).Value,'RECPERF
                        DisplayedRow.Cells(14).Value,'TANKSTOL
                        DisplayedRow.Cells(15).Value,'TANKSTAT
                        DisplayedRow.Cells(16).Value 'OPERNAME
                        )

                    TankDielel.TANKBALA = CDec(DGV_DisplayData.Rows(0).Cells(15).Value)
                    TankDielel.UpdateTankBalanceTransaction(MachineDetails.DB_Connection, transaction)

                    DisplayDisplayedRow.UpdateRecordOfConsumptionTransaction(MachineDetails.DB_Connection, transaction)
                    DGV_DisplayData.Rows(Item).Cells(0).Style.BackColor = Color.White
                Next

                MessageBox.Show("Los registros fueron actualizados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                transaction.Commit()
                MachineDetails.DB_Connection.Close()
                ReDim ListOfRows(-1)
                InitializationOfFields()

            Catch ex As Exception
                transaction.Rollback()
                MachineDetails.DB_Connection.Close()
                MsgBox(ex.Message)
            End Try
        End If

    End Sub

    Private Sub RemoveDuplicatesInArray()

        Dim Temp As New List(Of Integer)
        Dim Temp2 As New List(Of Integer)
        Dim TempListOfValues As New List(Of Integer)

        For Each Item As Integer In ListofItems.ToList
            Temp.Add(Item)
        Next

        Temp2 = Temp.Distinct().ToList

        For Each item As Integer In Temp2
            TempListOfValues.Add(item)
        Next

        ListofItems = TempListOfValues

    End Sub

    Private Sub BT_Refresh_Click(sender As Object, e As EventArgs) Handles BT_Refresh.Click
        InitializationOfFields()
    End Sub

    Private Function CalculationOfDifferencePerformance(ByVal OldCounterValue As Decimal, ByVal CounterValue As Decimal, ByVal LitersQuantity As Decimal, ByVal OldCounterLiters As Decimal, ByVal CounterLiters As Decimal) As DataTable
        Dim CalculatedValues As New DataTable
        Dim CalculatedRow As DataRow = CalculatedValues.NewRow

        CalculatedValues.Columns.Add("VerificationValue", GetType(Decimal))
        CalculatedValues.Columns.Add("DifferenceValue", GetType(Decimal))
        CalculatedValues.Columns.Add("PerformanceValue", GetType(Decimal))

        'Realizar comprobación sumando litros cargados más último valor de cuenta litros y debe coincidir con valor de cuenta litros 
        Dim Calculation As Decimal = 0.0
        Dim PerformanceCalculation As Decimal = 0.0

        'Verificación de diferencias
        'TB_CounterValue - Kilometraje/horometro
        'TB_LitersQuantity - cantidad de litros cargados
        'TB_CounterLiters - cuenta litros

        If OldCounterValue <> 0.0 And CounterValue <> 0.0 And LitersQuantity <> 0.0 And OldCounterLiters <> 0.0 And CounterLiters <> 0.0 Then

            'Cuenta litros capturado - último cuenta litros
            Calculation = CounterLiters - OldCounterLiters

            'Si la carga no tiene diferencias
            If Calculation = LitersQuantity Then
                'TB_DifferenceValue.Text = 0
                'TB_ValueVerification.Text = CounterLiters
                CalculatedRow("VerificationValue") = CounterLiters
                CalculatedRow("DifferenceValue") = 0.0
                'PN_ColorIndicator.BackColor = Color.GreenYellow
            Else
                'En caso de una diferencia se muestra
                'TB_DifferenceValue.Text = Math.Abs(Temp_LitersCounter - CounterLiters)
                'TB_ValueVerification.Text = CounterLiters
                CalculatedRow("VerificationValue") = OldCounterLiters + LitersQuantity
                CalculatedRow("DifferenceValue") = Math.Abs(CalculatedRow("VerificationValue") - CounterLiters)
                'PN_ColorIndicator.BackColor = Color.Red
            End If
        Else
            CalculatedRow("VerificationValue") = CounterLiters
            CalculatedRow("DifferenceValue") = 0.0
        End If

        'Si funciona horometro/kilometraje
        If G_CounterX = "X" Then
            'Kilometros
            If G_ControlType = 1 Then
                'Para kilómetros por litro = (km actual - km carga anterior )/ litros
                'PerformanceCalculation = (CounterValue - G_Counter) / LitersQuantity
                CalculatedRow("PerformanceValue") = (CounterValue - OldCounterValue) / LitersQuantity
                'TB_PerformanceValue.Text = PerformanceCalculation.ToString("###,###,###.##")
            Else 'Horas
                'cuando son por horas son litros/hora = 200 litros /( horometro actual - horometro carga anterior )
                'PerformanceCalculation = LitersQuantity / (CounterValue - G_Counter)
                Dim dividend As Decimal = CounterValue - OldCounterValue
                If dividend > 0 Then
                    CalculatedRow("PerformanceValue") = LitersQuantity / (CounterValue - OldCounterValue)
                Else
                    CalculatedRow("PerformanceValue") = 0.0
                End If

                'TB_PerformanceValue.Text = PerformanceCalculation.ToString("###,###,###.##")
            End If
        Else
            CalculatedRow("PerformanceValue") = 0.0
        End If

        CalculatedValues.Rows.Add(CalculatedRow)

        Return CalculatedValues
    End Function

    Private Sub DGV_DisplayData_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_DisplayData.CellEndEdit

        AgregarValorAlArreglo(e.RowIndex)
        DGV_DisplayData.Rows(e.RowIndex).Cells(0).Style.BackColor = Color.OrangeRed

    End Sub

    Private Sub GB_CaptureData_Enter(sender As Object, e As EventArgs) Handles GB_CaptureData.Enter

    End Sub

    Private Sub RB_MainTank_CheckedChanged(sender As Object, e As EventArgs) Handles RB_MainTank.CheckedChanged
        InitializationOfFields()
    End Sub

    Private Sub DGV_DisplayData_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles DGV_DisplayData.DataBindingComplete
        DGV_DisplayData.Columns(0).ReadOnly = True
        DGV_DisplayData.Columns(1).ReadOnly = True
        DGV_DisplayData.Columns(2).ReadOnly = True
        DGV_DisplayData.Columns(3).ReadOnly = True
        DGV_DisplayData.Columns(4).ReadOnly = True
        'DGV_DisplayData.Columns(6).ReadOnly = True
        DGV_DisplayData.Columns(8).ReadOnly = True
        DGV_DisplayData.Columns(9).ReadOnly = True
        'DGV_DisplayData.Columns(14).ReadOnly = True
        'DGV_DisplayData.Columns(15).ReadOnly = True

        DGV_DisplayData.Columns(0).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(1).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(2).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(3).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(4).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(5).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(6).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(7).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(8).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(9).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(10).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(11).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(12).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(13).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(14).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(15).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(16).SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub
End Class