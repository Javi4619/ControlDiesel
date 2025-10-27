Imports System.Data
Imports System.Data.Common
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.IO
Imports ClosedXML
Imports ClosedXML.Excel
Imports DocumentFormat.OpenXml.Office
Imports Excel = Microsoft.Office.Interop.Excel

Public Class OP_CaptureRecordSimple

    ' --- Instancias de clases existentes ---
    Dim Machines As New CL_Machines
    Dim Operators As New CL_Operators
    Dim TankDiesel As New CL_TankDiesel
    Dim ConsumptionRecord As New CL_DieselConsumption

    ' --- Variables de control ---
    Dim G_ControlType As Integer = 0 ' 1=Kilómetros / 2=Horas
    Dim G_ControlName As String = ""
    Dim G_CurrentCounter As Decimal = 0
    Dim G_CounterX As Char = ""
    Dim G_CurrentLitersCounter As Decimal = 0
    Private DB_Connection As SqlConnection = New SqlConnection(My.Settings.ConnectionString)

    ' Control del modo edición
    Private ModoEdicion As Boolean = False

    ' Identificador del registro que se edita actualmente
    Private RECID_Actual As Integer = 0

    ' Datos del tanque antes de editar (para revertir litros)
    Private TankID_Anterior As Integer = 0
    Private Litros_Anterior As Decimal = 0

    Public Enum TankOption As Byte
        Principal = 1
        Secundario = 2
        Movil = 3
    End Enum

    Private Sub OP_CaptureRecordSimple_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InicializarFormulario()

    End Sub


    Private Sub InicializarFormulario()
        CargarCombos()
        RB_MainTank.Tag = TankOption.Principal
        RB_SecondaryTank.Tag = TankOption.Secundario
        RB_Movil.Tag = TankOption.Movil
        RB_MainTank.Checked = True

        DTP_Fecha.Value = DateTime.Now
        TB_Litros.Clear()
        TB_CuentaLitros.Clear()
        TB_Horometro.Clear()
        TB_Rendimiento.Clear()
        TB_Diferencia.Clear()
        TB_Observacion.Clear()
        TB_Tanque.Clear()
        PN_Tanque.BackColor = Color.White
        DGV_Registros.AllowUserToAddRows = False



        ' Cargar saldo de tanque
        ActualizarSaldoTanque()
    End Sub

    Private Sub CargarCombos()
        Try
            ' 🔸 Limpiar todos los combos
            CB_Maquina.Items.Clear()
            CB_Maquina_h.Items.Clear()
            CB_Operador.Items.Clear()
            CB_Operador_h.Items.Clear()

            ' 🟦 Cargar lista de máquinas
            Dim maquinas As DataTable = Machines.GetListOfMachines()

            ' Agregar opción general al combo del historial
            CB_Maquina_h.Items.Add("Todas")

            For Each row As DataRow In maquinas.Rows
                ' row(0) = ID, row(2) = Nombre máquina (por tu estructura conocida)
                Dim textoMaquina As String = $"{row(0)} - {row(2)}"
                CB_Maquina.Items.Add(textoMaquina)
                CB_Maquina_h.Items.Add(textoMaquina)
            Next

            CB_Maquina.Text = "Selecciona una máquina"
            CB_Maquina_h.SelectedIndex = 0

            ' 🟩 Cargar lista de operadores
            Dim operadores As DataTable = Operators.GetListOfOperators()

            ' Agregar opción general al combo del historial
            CB_Operador_h.Items.Add("Todos")

            For Each row As DataRow In operadores.Rows
                ' row(0) = ID, row(1..3) = Nombre completo
                Dim textoOperador As String = $"{row(0)} - {row(1)} {row(2)} {row(3)}"
                CB_Operador.Items.Add(textoOperador)
                CB_Operador_h.Items.Add(textoOperador)
            Next

            CB_Operador.Text = "Selecciona un operador"
            CB_Operador_h.SelectedIndex = 0

        Catch ex As Exception
            MessageBox.Show($"Error al cargar los catálogos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub CB_Maquina_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CB_Maquina.SelectedIndexChanged
        Dim partes = CB_Maquina.SelectedItem.ToString().Split(" - ")
        If partes.Length = 0 Then Exit Sub

        Machines.MACHID = CInt(partes(0))
        Dim info As DataTable = Machines.GetMachineDetails()

        For Each r As DataRow In info.Rows
            G_ControlType = CInt(r(4)) ' 1=KM / 2=HRS
            G_ControlName = r(5).ToString()
            G_CurrentCounter = CDec(r(6))
            G_CounterX = If(IsDBNull(r(10)), vbNullChar, r(10))

            LB_Info.Text = $"Último {G_ControlName}: {G_CurrentCounter:N2}"

            If G_ControlType = 1 Then
                LB_UnidadMedida.Text = "KM"
                LB_LabelHorometro.Text = "Kilometraje actual"
            Else
                LB_UnidadMedida.Text = "HRS"
                LB_LabelHorometro.Text = "Horómetro actual"
            End If
        Next
    End Sub


    Private Sub TB_Litros_Leave(sender As Object, e As EventArgs) Handles TB_Litros.Leave, TB_CuentaLitros.Leave, TB_Horometro.Leave
        CalcularRendimiento()
    End Sub

    Private Sub CalcularRendimiento()
        Dim litros, cuentaLitros, horometro As Decimal

        ' Validaciones básicas
        If Not Decimal.TryParse(TB_Litros.Text, litros) OrElse litros <= 0 Then Exit Sub
        If Not Decimal.TryParse(TB_CuentaLitros.Text, cuentaLitros) Then Exit Sub
        If Not Decimal.TryParse(TB_Horometro.Text, horometro) Then horometro = 0

        ' Obtener cuenta litros anterior
        Dim cuentaAnterior As Decimal = ConsumptionRecord.GetLastLitersCounter()
        If cuentaAnterior = 0D Then cuentaAnterior = TankDiesel.GetFirstLitersCounter()

        Dim diferenciaLitros = cuentaLitros - (cuentaAnterior + litros)
        TB_Diferencia.Text = diferenciaLitros.ToString("N2")

        ' Observación por diferencia
        If Math.Abs(diferenciaLitros) <= 0.1D Then
            TB_Observacion.Text = "OK"
        Else
            TB_Observacion.Text = "⚠️ Diferencia detectada"
        End If

        ' Calcular rendimiento
        Dim rendimiento As Decimal = 0
        If G_CounterX = "X" AndAlso horometro > 0 AndAlso G_CurrentCounter > 0 Then
            Dim delta = horometro - G_CurrentCounter
            If delta > 0 Then
                rendimiento = If(G_ControlType = 1, delta / litros, litros / delta)
            End If
        End If

        TB_Rendimiento.Text = rendimiento.ToString("N2")

        ActualizarSaldoTanque()
    End Sub

    ' -----------------------------
    ' 🔹 GUARDADO
    ' -----------------------------
    Private Sub BT_Guardar_Click(sender As Object, e As EventArgs) Handles BT_Guardar.Click
        Try
            ' ---------------- VALIDACIÓN INICIAL ----------------
            If CB_Maquina.SelectedItem Is Nothing OrElse CB_Operador.SelectedItem Is Nothing Then
                MessageBox.Show("Seleccione máquina y operador.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If String.IsNullOrWhiteSpace(TB_Litros.Text) OrElse String.IsNullOrWhiteSpace(TB_CuentaLitros.Text) Then
                MessageBox.Show("Ingrese los litros y la cuenta de litros.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' ---------------- PARSEO DE COMBOS ----------------
            Dim partesMaq = CB_Maquina.SelectedItem.ToString().Split("-"c)
            Dim partesOp = CB_Operador.SelectedItem.ToString().Split("-"c)

            If partesMaq.Length < 2 OrElse partesOp.Length < 2 Then
                MessageBox.Show("Formato inválido en máquina u operador.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim IdMaquina As Integer = CInt(partesMaq(0).Trim())
            Dim NombreMaquina As String = partesMaq(1).Trim()
            Dim IdOperador As Integer = CInt(partesOp(0).Trim())
            Dim NombreOperador As String = partesOp(1).Trim()

            Dim saldoActual As Decimal = TankDiesel.GetTankBalance(CInt(GetSelectedOption()))
            Dim nuevoSaldo As Decimal = Math.Max(0, CDec(saldoActual) - CDec(TB_Litros.Text))


            ' ---------------- CONSULTA TYPEID / TYPENAME ----------------
            Dim typeId As Integer = 0
            Dim typeName As String = ""

            Try
                Using cmd As New SqlCommand("
                SELECT M.TYPEID, T.TYPENAME 
                FROM MD_Machines M 
                INNER JOIN MD_MachineTypes T ON M.TYPEID = T.TYPEID 
                WHERE M.MACHID = @id", DB_Connection)

                    cmd.Parameters.AddWithValue("@id", IdMaquina)

                    If DB_Connection.State <> ConnectionState.Open Then DB_Connection.Open()
                    Using rd As SqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            typeId = Convert.ToInt32(rd("TYPEID"))
                            typeName = rd("TYPENAME").ToString()
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error al obtener tipo de máquina: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If DB_Connection.State = ConnectionState.Open Then DB_Connection.Close()
            End Try

            ' ---------------- ASIGNACIÓN DE DATOS AL OBJETO ----------------
            ConsumptionRecord.RECDATE = DTP_Fecha.Value
            ConsumptionRecord.TYPEID = typeId
            ConsumptionRecord.TYPENAME = typeName
            ConsumptionRecord.MACHID = IdMaquina
            ConsumptionRecord.MACHNAME = NombreMaquina
            ConsumptionRecord.OPERID = IdOperador
            ConsumptionRecord.OPERNAME = NombreOperador
            ConsumptionRecord.RECCOLOL = CDec(G_CurrentLitersCounter)
            ConsumptionRecord.RECCOLIT = CDec(TB_CuentaLitros.Text)
            ConsumptionRecord.RECLOAD = If(String.IsNullOrEmpty(TB_Litros.Text), 0, CDec(TB_Litros.Text))
            ConsumptionRecord.RECCOLIT = If(String.IsNullOrEmpty(TB_CuentaLitros.Text), 0, CDec(TB_CuentaLitros.Text))
            ConsumptionRecord.RECCOOLD = G_CurrentCounter
            ConsumptionRecord.RECCOUNT = If(String.IsNullOrEmpty(TB_Horometro.Text), 0, CDec(TB_Horometro.Text))
            ConsumptionRecord.RECPERF = If(String.IsNullOrEmpty(TB_Rendimiento.Text), 0, CDec(TB_Rendimiento.Text))
            ConsumptionRecord.RECDIFFE = CDec(TB_Diferencia.Text)
            ConsumptionRecord.RECCHECK = saldoActual
            ConsumptionRecord.RECUOM = "LITROS"
            ConsumptionRecord.TankID = CInt(GetSelectedOption())
            ConsumptionRecord.TANKSTOL = saldoActual
            ConsumptionRecord.TANKSTAT = nuevoSaldo

            ' ---------------- GUARDADO DEL REGISTRO ----------------
            If ConsumptionRecord.InsertRecordOfConsumption() Then

                ' 🔸 ACTUALIZAR CONTADOR DE MÁQUINA
                UpdateMachineCounter(ConsumptionRecord.MACHID, ConsumptionRecord.RECCOUNT)

                ' 🔸 ACTUALIZAR ÚLTIMO OPERADOR
                UpdateMachineOperator(ConsumptionRecord.MACHID, ConsumptionRecord.OPERID)


                TankDiesel.UpdateTankBalance(ConsumptionRecord.TankID, nuevoSaldo)

                ' 🔸 REFRESCAR FORMULARIO / HISTORIAL
                InicializarFormulario()


                MessageBox.Show("Registro guardado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("No se pudo guardar el registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If DB_Connection.State = ConnectionState.Open Then DB_Connection.Close()
        End Try
    End Sub


    Private Function GetSelectedOption() As TankOption
        Dim rbs = New RadioButton() {RB_MainTank, RB_SecondaryTank, RB_Movil}
        Dim sel = rbs.FirstOrDefault(Function(r) r.Checked)
        Return If(sel?.Tag IsNot Nothing, CType(sel.Tag, TankOption), TankOption.Principal)
    End Function

    Private Sub ActualizarSaldoTanque()
        Dim saldo As Decimal = TankDiesel.GetTankBalance(1)
        If saldo = 0D Then saldo = TankDiesel.GetTankLoadQuantity()
        TB_Tanque.Text = saldo.ToString("N2")

        If saldo <= 7000 Then
            PN_Tanque.BackColor = Color.Red
        ElseIf saldo < 10000 Then
            PN_Tanque.BackColor = Color.Orange
        Else
            PN_Tanque.BackColor = Color.GreenYellow
        End If
    End Sub




    Private Sub BT_Buscar_Click(sender As Object, e As EventArgs) Handles BT_Buscar.Click

        Try
            Dim fechaDesde As Date = DTP_Desde.Value
            Dim fechaHasta As Date = DTP_Hasta.Value

            Dim idMaquina As Integer = 0
            Dim idOperador As Integer = 0

            If CB_Maquina_h.SelectedIndex > 0 Then
                idMaquina = Val(Split(CB_Maquina_h.Text, "-")(0).Trim())
            End If
            If CB_Operador_h.SelectedIndex > 0 Then
                idOperador = Val(Split(CB_Operador_h.Text, "-")(0).Trim())
            End If

            Dim dt As DataTable = TankDiesel.GetHistorial(fechaDesde, fechaHasta, idMaquina, idOperador)

            DGV_Registros.DataSource = dt
            DGV_Registros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            DGV_Registros.ReadOnly = True
            DGV_Registros.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No se encontraron registros con los filtros seleccionados.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error al cargar historial: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub BT_LimpiarHistorial_Click(sender As Object, e As EventArgs) Handles BT_LimpiarHistorial.Click

        CB_Maquina_h.SelectedIndex = 0
        CB_Operador_h.SelectedIndex = 0
        DTP_Desde.Value = DateTime.Now.AddMonths(-1)
        DTP_Hasta.Value = DateTime.Now
        DGV_Registros.DataSource = Nothing

    End Sub

    Private Sub BT_Exportar_Click(sender As Object, e As EventArgs) Handles BT_Exportar.Click

        If DGV_Registros Is Nothing OrElse DGV_Registros.Rows.Count = 0 Then
            MessageBox.Show("No hay datos para exportar.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Title = "Exportar historial a Excel"
            sfd.Filter = "Archivo de Excel (*.xlsx)|*.xlsx"
            sfd.FileName = "Historial_Diesel_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".xlsx"

            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    ExportDataGridViewToXlsx(DGV_Registros, sfd.FileName)
                    MessageBox.Show("Exportación completada correctamente.", "Excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Error al exportar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    Public Sub ExportDataGridViewToXlsx(dgv As DataGridView, filePath As String)
        Dim wb As New XLWorkbook()
        Dim ws As IXLWorksheet = wb.Worksheets.Add("Historial")

        ' --- Encabezados ---
        For c As Integer = 0 To dgv.Columns.Count - 1
            ws.Cell(1, c + 1).Value = dgv.Columns(c).HeaderText
            ws.Cell(1, c + 1).Style.Font.Bold = True
            ws.Cell(1, c + 1).Style.Fill.BackgroundColor = XLColor.SteelBlue
            ws.Cell(1, c + 1).Style.Font.FontColor = XLColor.White
            ws.Cell(1, c + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
        Next

        ' --- Datos ---
        For r As Integer = 0 To dgv.Rows.Count - 1
            For c As Integer = 0 To dgv.Columns.Count - 1
                Dim val = dgv.Rows(r).Cells(c).Value
                If val Is Nothing OrElse IsDBNull(val) Then
                    ws.Cell(r + 2, c + 1).Value = ""
                Else

                    ws.Cell(r + 2, c + 1).Value = val.ToString()
                End If
            Next
        Next

        ' --- Autoajustar columnas y formato ---
        ws.Columns().AdjustToContents()
        ws.Rows(1).Height = 20
        ws.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thin
        ws.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Hair

        ' --- Guardar archivo ---
        wb.SaveAs(filePath)
    End Sub

    Private Sub RB_Tanque_CheckedChanged(sender As Object, e As EventArgs) _
    Handles RB_MainTank.CheckedChanged, RB_SecondaryTank.CheckedChanged, RB_Movil.CheckedChanged

        If Not CType(sender, RadioButton).Checked Then Exit Sub

        Dim tankId As Integer = 0
        If RB_MainTank.Checked Then tankId = 1
        If RB_SecondaryTank.Checked Then tankId = 2
        If RB_Movil.Checked Then tankId = 3


        Dim clsTank As New CL_TankDiesel()
        Dim saldo As Decimal = clsTank.ObtenerSaldoTanque(tankId)

        TB_Tanque.Text = saldo.ToString("#,##0.00")


        PN_Tanque.BackColor = If(saldo > 0, Color.LightGreen, Color.LightCoral)
    End Sub

    Private Sub DGV_Registros_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_Registros.CellContentClick

        If e.RowIndex < 0 Then Exit Sub

        ' Columna Editar
        ''If e.ColumnIndex = DGV_Registros.Columns("Editar").Index Then
        ''    Dim id As Integer = Convert.ToInt32(DGV_Registros.Rows(e.RowIndex).Cells("ID").Value)

        '' 🔸 Cargar los datos
        'CargarRegistroParaEdicion(id)
        '    TabMain.SelectedTab = TabCaptura
        '    ModoEdicion = True
        'End If

        If DGV_Registros.Columns(e.ColumnIndex).Name = "Eliminar" Then
            Dim id As Integer = Convert.ToInt32(DGV_Registros.Rows(e.RowIndex).Cells("ID").Value)
            EliminarRegistro(id)
        End If

    End Sub

    Private Sub CargarRegistroParaEdicion(id As Integer)
        Try
            Dim query As String = "
            SELECT RECID, RECDATE, OPERID, MACHID, RECLOAD, RECCOUNT, TankID, TANKSTAT
            FROM OP_RecordsOfLoad
            WHERE RECID = @id"

            Using cmd As New SqlCommand(query, DB_Connection)
                cmd.Parameters.AddWithValue("@id", id)

                If DB_Connection.State <> ConnectionState.Open Then DB_Connection.Open()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        ' 🔸 Llenar controles
                        DTP_Fecha.Value = reader("RECDATE")
                        CB_Operador.SelectedIndex = BuscarIndiceCombo(CB_Operador, reader("OPERID"))
                        CB_Maquina.SelectedIndex = BuscarIndiceCombo(CB_Maquina, reader("MACHID"))
                        TB_Litros.Text = reader("RECLOAD").ToString()
                        TB_Horometro.Text = reader("RECCOUNT").ToString()
                        TankID_Anterior = Convert.ToInt32(reader("TankID"))
                        Litros_Anterior = Convert.ToDecimal(reader("RECLOAD"))

                        ' Seleccionar tanque
                        If TankID_Anterior = 1 Then RB_MainTank.Checked = True
                        If TankID_Anterior = 2 Then RB_SecondaryTank.Checked = True
                        If TankID_Anterior = 3 Then RB_Movil.Checked = True

                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al cargar registro: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function BuscarIndiceCombo(cmb As ComboBox, id As Integer) As Integer
        For i As Integer = 0 To cmb.Items.Count - 1
            If cmb.Items(i).ToString().StartsWith(id & " -") Then
                Return i
            End If
        Next
        Return -1
    End Function

    Private Sub EliminarRegistro(recId As Integer)
        If MessageBox.Show("¿Seguro que deseas eliminar este registro?",
                       "Confirmar eliminación", MessageBoxButtons.YesNo,
                       MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub

        Try
            Dim litros As Decimal = 0D
            Dim tankId As Integer = 0
            Dim saldoActual As Decimal = 0D

            Using conn As New SqlConnection(My.Settings.ConnectionString)
                conn.Open()


                Dim selectQuery As String = "SELECT RECLOAD, TankID FROM OP_RecordsOfLoad WHERE RECID=@id"
                Using cmd As New SqlCommand(selectQuery, conn)
                    cmd.Parameters.AddWithValue("@id", recId)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            litros = Convert.ToDecimal(reader("RECLOAD"))
                            tankId = Convert.ToInt32(reader("TankID"))
                        End If
                    End Using
                End Using

                If tankId = 0 Then
                    Throw New Exception("❌ No se pudo determinar el tanque asociado al registro.")
                End If


                Dim saldoQuery As String = "SELECT TOP 1 TANKBALA FROM OP_TankInformation WHERE TANKORIG=@tank ORDER BY TANKDATE DESC"
                Using cmd As New SqlCommand(saldoQuery, conn)
                    cmd.Parameters.AddWithValue("@tank", tankId)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        saldoActual = Convert.ToDecimal(result)
                    End If
                End Using


                Dim nuevoSaldo As Decimal = saldoActual + litros


                Dim updateQuery As String = "UPDATE OP_TankInformation SET TANKBALA = @nuevoSaldo WHERE TANKORIG = @tank"
                Using cmd As New SqlCommand(updateQuery, conn)
                    cmd.Parameters.AddWithValue("@nuevoSaldo", nuevoSaldo)
                    cmd.Parameters.AddWithValue("@tank", tankId)
                    cmd.ExecuteNonQuery()
                End Using


                Dim deleteQuery As String = "DELETE FROM OP_RecordsOfLoad WHERE RECID = @id"
                Using cmd As New SqlCommand(deleteQuery, conn)
                    cmd.Parameters.AddWithValue("@id", recId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("✅ Registro eliminado y saldo revertido correctamente.",
                        "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ActualizarSaldoTanque()

        Catch ex As Exception
            MessageBox.Show("Error al eliminar registro: " & ex.Message,
                        "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        InicializarFormulario()

    End Sub




    Public Sub UpdateMachineCounter(machineId As Integer, newCounter As Decimal)
        Try
            If DB_Connection.State <> ConnectionState.Open Then DB_Connection.Open()
            Dim cmd As New SqlCommand("UPDATE MD_Machines SET COUNTER = @counter WHERE MACHID = @id", DB_Connection)
            cmd.Parameters.AddWithValue("@counter", newCounter)
            cmd.Parameters.AddWithValue("@id", machineId)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("Error al actualizar contador de máquina: " & ex.Message)
        Finally
            If DB_Connection.State = ConnectionState.Open Then DB_Connection.Close()
        End Try
    End Sub


    Private Sub UpdateMachineOperator(machineId As Integer, operatorId As Integer)
        Try
            If DB_Connection.State <> ConnectionState.Open Then DB_Connection.Open()
            Dim cmd As New SqlCommand("
            UPDATE MD_Machines
            SET LASTOPER = @oper
            WHERE MACHID = @id", DB_Connection)
            cmd.Parameters.AddWithValue("@oper", operatorId)
            cmd.Parameters.AddWithValue("@id", machineId)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("Error al actualizar operador: " & ex.Message)
        Finally
            If DB_Connection.State = ConnectionState.Open Then DB_Connection.Close()
        End Try
    End Sub


End Class
