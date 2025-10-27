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
    Private _records As DataTable
    Private _btnExportar As Button
    Private _panelFiltros As FlowLayoutPanel
    Private _dtpDesde As DateTimePicker
    Private _dtpHasta As DateTimePicker
    Private _cbTipo As ComboBox
    Private _txtBuscar As TextBox
    Private _btnFiltrar As Button
    Private _btnLimpiar As Button
    Private _btnEliminar As Button

    'IDs de items a modificar
    Private Shared ListofItems As New List(Of Integer)()
    Public Enum TankOption As Byte
        Principal = 1
        Secundario = 2
        Movil = 3
    End Enum

    Private _capturaCreada As Boolean = False

    Private Sub OP_CaptureRecords_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RB_MainTank.Tag = TankOption.Principal
        RB_SecondaryTank.Tag = TankOption.Secundario
        RBMovil.Tag = TankOption.Movil
        RB_MainTank.Checked = True

        CrearBarraDeFiltros()

        _dtpDesde.Value = Date.Today.AddDays(-7)
        _dtpHasta.Value = Date.Today

        InitializationOfFields()

        ' Dock para ubicar el layout correctamente
        GB_CaptureData.Dock = DockStyle.Bottom
        GB_CaptureData.Height = 330
        GB_CaptureData.Visible = True
        GB_CaptureData.BringToFront()

        DGV_DisplayData.Dock = DockStyle.Fill
        DGV_DisplayData.SendToBack()
    End Sub



    Private Sub CrearBarraDeFiltros()
        _panelFiltros = New FlowLayoutPanel() With {
        .Dock = DockStyle.Top,
        .Height = 40,
        .Padding = New Padding(8, 6, 8, 6),
        .AutoSize = False,
        .BackColor = Color.FromArgb(245, 245, 245),
        .WrapContents = False
    }

        Dim lblDesde As New Label() With {.Text = "Desde:", .AutoSize = True, .Margin = New Padding(0, 10, 4, 0)}
        _dtpDesde = New DateTimePicker() With {.Format = DateTimePickerFormat.Short, .Width = 110}
        Dim lblHasta As New Label() With {.Text = "Hasta:", .AutoSize = True, .Margin = New Padding(12, 10, 4, 0)}
        _dtpHasta = New DateTimePicker() With {.Format = DateTimePickerFormat.Short, .Width = 110}

        Dim lblTipo As New Label() With {.Text = "Tipo:", .AutoSize = True, .Margin = New Padding(12, 10, 4, 0)}
        _cbTipo = New ComboBox() With {.Width = 160, .DropDownStyle = ComboBoxStyle.DropDownList}
        _cbTipo.Items.Add("(Todos)")
        _cbTipo.SelectedIndex = 0

        Dim lblBuscar As New Label() With {.Text = "Buscar:", .AutoSize = True, .Margin = New Padding(12, 10, 4, 0)}
        _txtBuscar = New TextBox() With {.Width = 180}

        _btnFiltrar = New Button() With {.Text = "Aplicar", .Width = 80, .Margin = New Padding(12, 6, 0, 0)}
        _btnLimpiar = New Button() With {.Text = "Limpiar", .Width = 80, .Margin = New Padding(6, 6, 0, 0)}
        _btnEliminar = New Button() With {.Text = "Eliminar seleccionados", .Width = 160, .Margin = New Padding(12, 6, 0, 0)}
        _btnExportar = New Button() With {.Text = "Exportar", .Width = 90, .Margin = New Padding(6, 6, 0, 0)}


        AddHandler _btnFiltrar.Click, AddressOf AplicarFiltro
        AddHandler _btnLimpiar.Click, AddressOf LimpiarFiltro
        AddHandler _btnEliminar.Click, AddressOf EliminarSeleccionados
        AddHandler _btnExportar.Click, AddressOf ExportarAExcel_Click

        Controls.Add(_panelFiltros)
        _panelFiltros.BringToFront()

        _panelFiltros.Controls.AddRange(New Control() {
        lblDesde, _dtpDesde, lblHasta, _dtpHasta,
        lblTipo, _cbTipo, lblBuscar, _txtBuscar, _btnFiltrar, _btnLimpiar, _btnEliminar, _btnExportar
    })

    End Sub
    Private Sub ExportarAExcel_Click(sender As Object, e As EventArgs)
        If DGV_DisplayData.DataSource Is Nothing Then
            MessageBox.Show("No hay datos para exportar.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' Tomamos la vista (con filtros aplicados) y la convertimos a DataTable
        Dim view As DataView = TryCast(DGV_DisplayData.DataSource, DataView)
        Dim dt As DataTable
        If view IsNot Nothing Then
            dt = view.ToTable()
        Else
            ' Por si algún día enlazas directo el DataTable
            dt = TryCast(DGV_DisplayData.DataSource, DataTable)
            If dt Is Nothing Then
                MessageBox.Show("Fuente de datos no soportada.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If

        ' Diálogo guardar
        Using sfd As New SaveFileDialog()
            sfd.Title = "Exportar registros"
            sfd.Filter = "Excel (*.xlsx)|*.xlsx|CSV (*.csv)|*.csv"
            sfd.FileName = "consumos_" & DateTime.Now.ToString("yyyyMMdd_HHmm")
            If sfd.ShowDialog() <> DialogResult.OK Then Return

            Try
                Dim ext = IO.Path.GetExtension(sfd.FileName).ToLowerInvariant()
                If ext = ".xlsx" Then
                    ExportToXlsx(dt, sfd.FileName) ' requiere ClosedXML
                Else
                    ExportToCsv(dt, sfd.FileName)  ' universal
                End If
                MessageBox.Show("Archivo exportado: " & sfd.FileName, "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Error al exportar: " & ex.Message, "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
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

    Private Sub ExportToXlsx(dt As DataTable, path As String)
        Using wb As New ClosedXML.Excel.XLWorkbook()
            Dim ws = wb.Worksheets.Add("Consumos")
            ' Inserta la tabla con encabezados
            ws.Cell(1, 1).InsertTable(dt, "Consumos", True)

            ' Ajuste simple: auto-ajustar ancho columnas
            ws.Columns().AdjustToContents()

            wb.SaveAs(path)
        End Using
    End Sub


    Private Sub ExportToCsv(dt As DataTable, path As String)
        Using sw As New IO.StreamWriter(path, False, System.Text.Encoding.UTF8)
            ' Encabezados
            Dim headers = dt.Columns.Cast(Of DataColumn)().
            Select(Function(c) CsvEscape(c.ColumnName))
            sw.WriteLine(String.Join(",", headers))

            ' Filas
            For Each r As DataRow In dt.Rows
                Dim cells = dt.Columns.Cast(Of DataColumn)().
                Select(Function(c) CsvEscape(If(r(c), "")))
                sw.WriteLine(String.Join(",", cells))
            Next
        End Using
    End Sub

    Private Function CsvEscape(v As Object) As String
        Dim s As String = If(v Is Nothing OrElse v Is DBNull.Value, "", v.ToString())
        s = s.Replace("""", """""")            ' duplica comillas
        If s.Contains(",") OrElse s.Contains("""") OrElse s.Contains(vbCr) OrElse s.Contains(vbLf) Then
            s = """" & s & """"
        End If
        Return s
    End Function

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

    Private Function TryGetDec(tb As TextBox, ByRef result As Decimal) As Boolean
        Return Decimal.TryParse(tb.Text,
                            Globalization.NumberStyles.Number,
                            Globalization.CultureInfo.CurrentCulture,
                            result)
    End Function
    Private Function ValidarYCalcular(ByRef msgError As String) As Boolean
        msgError = ""

        PN_ColorIndicator.BackColor = Color.White

        Dim counterLiters As Decimal
        Dim litersQty As Decimal
        Dim counterValue As Decimal

        If String.IsNullOrWhiteSpace(TB_CounterLiters.Text) _
       OrElse Not TryGetDec(TB_CounterLiters, counterLiters) Then
            msgError = "Ingresa un valor numérico en 'Cuenta litros'."
            Return False
        End If

        If String.IsNullOrWhiteSpace(TB_LitersQuantity.Text) _
       OrElse Not TryGetDec(TB_LitersQuantity, litersQty) Then
            msgError = "Ingresa un valor numérico en 'Litros cargados'."
            Return False
        End If

        Dim needCounter As Boolean = (G_CounterX = "X")
        If needCounter Then
            If String.IsNullOrWhiteSpace(TB_CounterValue.Text) _
           OrElse Not TryGetDec(TB_CounterValue, counterValue) Then
                msgError = "Ingresa un valor numérico en 'Horómetro/Kilometraje'."
                Return False
            End If
        Else
            counterValue = 0D
        End If

        If litersQty <= 0D Then
            msgError = "Los litros cargados deben ser mayores que 0."
            Return False
        End If

        ' OJO: mantengo tu comparación original; si quieres compararla contra el último cuenta-litros, cambia esta regla.
        If counterLiters <= G_CurrentCounter Then
            msgError = "El contador actual debe ser mayor al registro anterior."
            Return False
        End If

        ' ----- Cálculo de diferencias -----
        Dim tempLitersCounter As Decimal = ConsumptionRecord.GetLastLitersCounter()
        If tempLitersCounter = 0D Then tempLitersCounter = TankDielel.GetFirstLitersCounter()

        Dim calculation As Decimal = counterLiters - tempLitersCounter

        If calculation = litersQty Then
            TB_DifferenceValue.Text = "0"
            TB_ValueVerification.Text = tempLitersCounter.ToString("N2")
            PN_ColorIndicator.BackColor = Color.GreenYellow
        Else
            Dim expected As Decimal = tempLitersCounter + litersQty
            TB_DifferenceValue.Text = (counterLiters - expected).ToString("N2")
            TB_ValueVerification.Text = tempLitersCounter.ToString("N2")
            PN_ColorIndicator.BackColor = Color.Red
        End If

        ' ----- Cálculo de rendimiento -----
        Dim performance As Decimal = 0D
        If needCounter Then
            If G_ControlType = 1 Then
                ' Km/L
                Dim delta As Decimal = counterValue - G_CurrentCounter
                If delta > 0D AndAlso litersQty > 0D Then
                    performance = delta / litersQty
                Else
                    performance = 0D
                End If
            Else
                ' L/Hr
                Dim delta As Decimal = counterValue - G_CurrentCounter
                If delta > 0D Then
                    performance = litersQty / delta
                Else
                    performance = 0D
                End If
            End If
        End If

        TB_PerformanceValue.Text = performance.ToString("N2")

        ' Refresca semáforo del tanque
        TankBalanceCheck()

        Return True
    End Function




    Private Sub TB_CounterLiters_Leave(sender As Object, e As EventArgs) Handles TB_CounterLiters.Leave
        Dim err As String = ""
        ' No interrumpas al usuario con un MessageBox aquí; solo calcula si se puede
        ValidarYCalcular(err)
    End Sub


    Private Sub TankBalanceCheck()
        Dim TankBalance As Decimal = 0.0


        TankBalance = TankDielel.GetTankBalance(1)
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


    'Private Sub DisplayRecords()
    '    Dim opt As TankOption = GetSelectedOption()
    '    _records = ConsumptionRecord.GetConsumptionRecords()

    '    ' --- TRIM a todas las columnas string (muy importante por NCHAR) ---
    '    For Each c As DataColumn In _records.Columns
    '        If c.DataType Is GetType(String) Then
    '            For Each r As DataRow In _records.Rows
    '                If Not r.IsNull(c) Then r(c) = r(c).ToString().Trim()
    '            Next
    '        End If
    '    Next

    '    ' Habilitar edición en memoria
    '    With _records.DefaultView
    '        .AllowEdit = True
    '        .AllowNew = False
    '        .AllowDelete = True
    '    End With

    '    ' Todas editables menos la PK
    '    For Each c As DataColumn In _records.Columns
    '        c.ReadOnly = False
    '    Next
    '    If _records.Columns.Contains("RECID") Then _records.Columns("RECID").ReadOnly = True

    '    ' Enlaza SIEMPRE a la DefaultView para que RowFilter afecte al grid
    '    DGV_DisplayData.AutoGenerateColumns = True
    '    DGV_DisplayData.DataSource = _records.DefaultView

    '    ' Grid settings
    '    DGV_DisplayData.ReadOnly = False
    '    DGV_DisplayData.AllowUserToAddRows = False
    '    DGV_DisplayData.AllowUserToDeleteRows = True
    '    DGV_DisplayData.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2
    '    DGV_DisplayData.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    '    DGV_DisplayData.MultiSelect = True

    '    DGV_DisplayData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
    '    DGV_DisplayData.AutoResizeColumns()
    '    DGV_DisplayData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

    '    FormatoDecimales()

    '    ' Rellenar combo de tipos si ya existe
    '    If _cbTipo IsNot Nothing Then
    '        _cbTipo.BeginUpdate()
    '        _cbTipo.Items.Clear()
    '        _cbTipo.Items.Add("(Todos)")
    '        _cbTipo.SelectedIndex = 0
    '        RellenarComboTipos()
    '        _cbTipo.EndUpdate()
    '    End If
    'End Sub


    Private Sub AplicarFiltro(sender As Object, e As EventArgs)
        If _records Is Nothing OrElse _records.DefaultView Is Nothing Then
            MessageBox.Show("No hay registros cargados para filtrar.", "Filtro", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim filtros As New List(Of String)

        ' --- Filtro por rango de fechas ---
        If _records.Columns.Contains("Fecha y hora") Then
            Dim desde As Date = _dtpDesde.Value.Date
            Dim hasta As Date = _dtpHasta.Value.Date

            If hasta < desde Then
                MessageBox.Show("La fecha 'Hasta' no puede ser menor que 'Desde'.", "Filtro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            filtros.Add(String.Format("Fecha y hora >= #{0:MM/dd/yyyy}# AND Fecha y hora < #{1:MM/dd/yyyy}#", desde, hasta.AddDays(1)))
        End If

        ' --- Filtro por tipo ---
        If _records.Columns.Contains("TYPENAME") AndAlso _cbTipo IsNot Nothing AndAlso _cbTipo.SelectedIndex > 0 Then
            filtros.Add(String.Format("TYPENAME = '{0}'", EscaparRowFilter(_cbTipo.SelectedItem.ToString())))
        End If

        ' --- Filtro de texto libre ---
        Dim q As String = If(_txtBuscar IsNot Nothing, _txtBuscar.Text.Trim(), "")
        If q <> "" Then
            Dim safeText = EscaparRowFilter(q)
            Dim partes As New List(Of String)
            If _records.Columns.Contains("MACHNAME") Then partes.Add(String.Format("MACHNAME LIKE '%{0}%'", safeText))
            If _records.Columns.Contains("OPERNAME") Then partes.Add(String.Format("OPERNAME LIKE '%{0}%'", safeText))
            If partes.Count > 0 Then filtros.Add("(" & String.Join(" OR ", partes) & ")")
        End If

        ' --- Aplicar los filtros ---
        _records.DefaultView.RowFilter = String.Join(" AND ", filtros)

        If filtros.Count > 0 Then
            MessageBox.Show("Filtro aplicado (" & filtros.Count & " condición(es)).", "Filtro", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Sin filtros activos. Mostrando todos los registros.", "Filtro", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub




    Private Sub LimpiarFiltro(sender As Object, e As EventArgs)
        If _records Is Nothing OrElse _records.DefaultView Is Nothing Then Return

        _records.DefaultView.RowFilter = ""

        _txtBuscar.Text = ""
        If _cbTipo IsNot Nothing Then _cbTipo.SelectedIndex = 0
        _dtpDesde.Value = Date.Today.AddDays(-7)
        _dtpHasta.Value = Date.Today

        MessageBox.Show("Filtros limpiados. Mostrando todos los registros.", "Filtro", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


    Private Function EscaparRowFilter(s As String) As String
        Return s.Replace("[", "[[").Replace("]", "]]").Replace("*", "[*]").Replace("%", "[%]").Replace("'", "''")
    End Function

    Private Sub RellenarComboTipos()
        If _records Is Nothing OrElse Not _records.Columns.Contains("TYPENAME") Then Return
        Dim ya As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each r As DataRow In _records.Rows
            Dim t As String = If(TryCast(r("TYPENAME"), String), "").Trim()
            If t <> "" AndAlso ya.Add(t) Then _cbTipo.Items.Add(t)
        Next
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

        'DisplayRecords()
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

                    TankDielel.TANKBALA = CDec(DisplayedRow.Cells(15).Value)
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

    Private Sub DGV_DisplayData_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) _
    Handles DGV_DisplayData.DataBindingComplete

        For Each col As DataGridViewColumn In DGV_DisplayData.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next


        If DGV_DisplayData.Columns.Contains("RECID") Then
            DGV_DisplayData.Columns("RECID").ReadOnly = True
        End If
    End Sub

    Private Sub DGV_DisplayData_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) _
    Handles DGV_DisplayData.DataError
        e.ThrowException = False
    End Sub

    Private Sub FormatoDecimales()
        Dim decCols As String() = {
        "RECLOAD", "RECCOOLD", "RECCOUNT", "RECCOLOL", "RECCOLIT",
        "RECCHECK", "RECDIFFE", "RECPERF", "TANKSTOL", "TANKSTAT"
    }

        For Each colName As String In decCols
            If DGV_DisplayData.Columns.Contains(colName) Then
                With DGV_DisplayData.Columns(colName).DefaultCellStyle
                    .Format = "N2"
                    .Alignment = DataGridViewContentAlignment.MiddleRight
                End With
            End If
        Next
    End Sub

    Private Sub EliminarSeleccionados(sender As Object, e As EventArgs)
        If DGV_DisplayData.SelectedRows.Count = 0 Then
            MessageBox.Show("Selecciona al menos una fila.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If MessageBox.Show("¿Eliminar los registros seleccionados?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Dim cm As New CL_Machines
        cm.DB_Connection.Open()
        Dim tx = cm.DB_Connection.BeginTransaction()

        Try
            Dim ids As New HashSet(Of Integer)
            For Each r As DataGridViewRow In DGV_DisplayData.SelectedRows
                If DGV_DisplayData.Columns.Contains("RECID") AndAlso r.Cells("RECID").Value IsNot Nothing Then
                    Dim id As Integer = Convert.ToInt32(r.Cells("RECID").Value)
                    If id > 0 Then ids.Add(id)
                End If
            Next

            Dim consumo As New CL_DieselConsumption
            For Each id In ids
                consumo.DeleteRecordOfConsumptionTransaction(cm.DB_Connection, tx, id) ' <-- tu método DAL
            Next

            tx.Commit()
            cm.DB_Connection.Close()

            ' Quitar de la vista actual
            For Each r As DataGridViewRow In DGV_DisplayData.SelectedRows
                DGV_DisplayData.Rows.Remove(r)
            Next

            MessageBox.Show("Registros eliminados.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            tx.Rollback()
            cm.DB_Connection.Close()
            MessageBox.Show("Error al eliminar: " & ex.Message, "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub BT_SaveData_Click(sender As Object, e As EventArgs) Handles BT_SaveData.Click
        Dim ConsumptionRecord As New CL_DieselConsumption

        Dim err As String = ""
        If Not ValidarYCalcular(err) Then
            MessageBox.Show(err, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2) (opcional) valida también selección de combos
        If CB_MachinesList.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione una máquina.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If CB_OperatorsList.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione un operador.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If CB_MachinesList.SelectedIndex <> -1 Then
            If CB_OperatorsList.SelectedIndex <> -1 Then
                Dim SelectedMachine As String() = CB_MachinesList.SelectedItem.Split(" - ")
                Dim SelectedOperator As String() = CB_OperatorsList.SelectedItem.Split(" - ")

                If TB_CounterValue.Text <> "" AndAlso TB_LitersQuantity.Text <> "" AndAlso TB_CounterLiters.Text <> "" Then
                    Machines.MACHID = SelectedMachine(0)

                    Dim MachineDetails As DataTable = Machines.GetMachineDetails()
                    For Each SelectedMachineItem As DataRow In MachineDetails.Rows
                        ' --- Datos base ---
                        ConsumptionRecord.RECDATE = _dtpFechaEvento.Value            ' <<< FECHA/HORA ELEGIDA
                        ConsumptionRecord.TYPEID = CInt(SelectedMachineItem(1))
                        ConsumptionRecord.TYPENAME = SelectedMachineItem(3).ToString().Trim()
                        ConsumptionRecord.OPERID = CInt(SelectedOperator(0))
                        ConsumptionRecord.OPERNAME = SelectedOperator(1).ToString().Trim()
                        ConsumptionRecord.MACHID = CInt(SelectedMachineItem(0))
                        ConsumptionRecord.MACHNAME = SelectedMachineItem(2).ToString().Trim()
                        ConsumptionRecord.RECLOAD = CDec(TB_LitersQuantity.Text)
                        ConsumptionRecord.RECCOLOL = G_CurrentLitersCounter

                        If G_CounterX = "X" Then
                            ConsumptionRecord.RECCOOLD = CDec(G_CurrentCounter)
                            ConsumptionRecord.RECCOUNT = CDec(TB_CounterValue.Text)
                        Else
                            ConsumptionRecord.RECCOOLD = 0D
                            ConsumptionRecord.RECCOUNT = 0D
                        End If

                        ConsumptionRecord.RECUOM = If(CInt(SelectedMachineItem(4)) = 1, "KMS", "HRS")

                        ConsumptionRecord.RECCOLIT = CDec(TB_CounterLiters.Text)
                        ConsumptionRecord.RECCHECK = CDec(TB_ValueVerification.Text)
                        ConsumptionRecord.RECDIFFE = CDec(TB_DifferenceValue.Text)
                        ConsumptionRecord.RECPERF = CDec(TB_PerformanceValue.Text)
                        ConsumptionRecord.TANKSTOL = CDec(TB_TankQuantity.Text)
                        ConsumptionRecord.TANKSTAT = CDec(TB_TankQuantity.Text) - CDec(TB_LitersQuantity.Text)

                        ' --- TankID desde los radio buttons ---
                        ConsumptionRecord.TankID = CInt(GetSelectedOption())         ' <<< 1, 2 o 3

                        ' --- Guardar ---
                        If ConsumptionRecord.InsertRecordOfConsumption() Then
                            ' Actualizaciones relacionadas
                            TankDielel.TANKBALA = Math.Max(0D, ConsumptionRecord.TANKSTAT)
                            'TankDielel.UpdateTankBalance(1)

                            Machines.COUNTER = If(G_CounterX = "X", CDec(TB_CounterValue.Text), 0D)
                            Machines.UpdateMachineCounter()

                            Machines.LASTOPER = SelectedOperator(0)
                            Machines.UpdateMachineOperator()

                            ' Limpia/Refresca
                            InitializationOfFields()
                            'DisplayRecords()
                        Else
                            MessageBox.Show("No se pudo insertar el registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    Next

                Else
                    MessageBox.Show("Verifique que los campos hayan sido completados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If

            Else
                MessageBox.Show("Seleccione un operador.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If
        Else
            MessageBox.Show("Seleccione una máquina.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub


End Class