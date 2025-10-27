Imports System.Data.Common
Imports System.Data.SqlClient

Public Class CL_TankDiesel
    Public DB_Connection As SqlConnection
    Public DB_Command As SqlCommand
    Public DB_Reader As SqlDataReader

    Dim _TANKID As Object
    Dim _TANKDATE As Object
    Dim _TANKLOAD As Object
    Dim _TANKCOUN As Object
    Dim _TANKCOMM As Object
    Dim _TANKBALA As Object
    Dim _TANKORIG As Object

    Public Property TANKID As Object
        Get
            Return _TANKID
        End Get
        Set(value As Object)
            _TANKID = value
        End Set
    End Property

    Public Property TANKDATE As Object
        Get
            Return _TANKDATE
        End Get
        Set(value As Object)
            _TANKDATE = value
        End Set
    End Property

    Public Property TANKLOAD As Object
        Get
            Return _TANKLOAD
        End Get
        Set(value As Object)
            _TANKLOAD = value
        End Set
    End Property

    Public Property TANKCOUN As Object
        Get
            Return _TANKCOUN
        End Get
        Set(value As Object)
            _TANKCOUN = value
        End Set
    End Property

    Public Property TANKCOMM As Object
        Get
            Return _TANKCOMM
        End Get
        Set(value As Object)
            _TANKCOMM = value
        End Set
    End Property

    Public Property TANKBALA As Object
        Get
            Return _TANKBALA
        End Get
        Set(value As Object)
            _TANKBALA = value
        End Set
    End Property
    Public Property TANKORIG As Object
        Get
            Return _TANKORIG
        End Get
        Set(value As Object)
            _TANKORIG = value
        End Set
    End Property

    Sub New()
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
    End Sub

    Public Function GetTankBalance(tankId As Integer) As Decimal
        Dim saldo As Decimal = 0
        Try
            If DB_Connection.State <> ConnectionState.Open Then DB_Connection.Open()
            Dim cmd As New SqlCommand("SEL_GETTANKBALANCE", DB_Connection)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@TANKORIG", tankId)

            Dim result = cmd.ExecuteScalar()
            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                saldo = Convert.ToDecimal(result)
            End If
        Catch ex As Exception
            MsgBox("Error al obtener saldo del tanque: " & ex.Message)
        Finally
            If DB_Connection.State = ConnectionState.Open Then DB_Connection.Close()
        End Try
        Return saldo
    End Function

    Public Function GetTankLoadQuantity() As Decimal
        Dim LitersCounter As Decimal = 0.0

        Try
            DB_Command = New SqlCommand With {
                .CommandText = "SEL_GETTANKQUANTITY",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Reader = DB_Command.ExecuteReader()

            Dim LocalTable As New DataTable

            LocalTable.Load(DB_Reader)

            For Each row As DataRow In LocalTable.Rows
                LitersCounter = row(0)
            Next

            DB_Reader.Close()
            DB_Connection.Close()
            Return LitersCounter
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " GetTankBalance()")
        End Try
    End Function

    Public Sub UpdateTankBalance(tankId As Integer, nuevoSaldo As Decimal)
        Try
            If DB_Connection.State <> ConnectionState.Open Then DB_Connection.Open()
            Dim cmd As New SqlCommand("UPD_UPDATETANKBALANCE", DB_Connection)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@TANKBALA", nuevoSaldo)
            cmd.Parameters.AddWithValue("@TANKORIG", tankId)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("Error al actualizar saldo: " & ex.Message)
        Finally
            If DB_Connection.State = ConnectionState.Open Then DB_Connection.Close()
        End Try
    End Sub

    Public Function UpdateTankBalanceTransaction(sqlConnection, transaction) As Boolean
        Try
            DB_Command = New SqlCommand With {
                .CommandText = "UPD_UPDATETANKBALANCE",
                .CommandType = CommandType.StoredProcedure,
                .Transaction = transaction
            }
            'sqlConnection.Open()
            DB_Command.Connection = sqlConnection
            DB_Command.Parameters.AddWithValue("TANKBALA", TANKBALA)
            DB_Command.ExecuteNonQuery()

            'sqlConnection.Close()
            Return True

        Catch ex As Exception
            'sqlConnection.Close()
            Throw New Exception("Ocurrio el siguiente error: " & ex.Message & " UpdateTankBalance()")
        End Try
    End Function

    Public Function InsertTankLoad() As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "INS_TANKLOAD",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("TANKDATE", _TANKDATE)
            DB_Command.Parameters.AddWithValue("TANKLOAD", _TANKLOAD)
            DB_Command.Parameters.AddWithValue("TANKCOUN", _TANKCOUN)
            DB_Command.Parameters.AddWithValue("TANKBALA", _TANKBALA)
            DB_Command.Parameters.AddWithValue("TANKCOMM", _TANKCOMM)
            DB_Command.Parameters.AddWithValue("TANKORIG", _TANKORIG)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " InsertTankLoad()")
        End Try
        Return F_Resutl
    End Function

    Public Function GetTankInformation() As DataTable

        Try
            DB_Command = New SqlCommand With {
            .CommandText = "SEL_TANKINFORMATION",
            .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            'DB_Command.Parameters.AddWithValue("", )
            DB_Reader = DB_Command.ExecuteReader()

            Dim QueryTable As New DataTable
            QueryTable.Load(DB_Reader)
            DB_Reader.Close()
            DB_Connection.Close()

            Return QueryTable
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " GetTankInformation()")
        End Try

    End Function

    Public Function GetFirstLitersCounter() As Decimal
        Dim LitersCounter As Decimal = 0.0

        Try
            DB_Command = New SqlCommand With {
                .CommandText = "SEL_GETFIRSTLITERSCOUNTER",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Reader = DB_Command.ExecuteReader()

            Dim LocalTable As New DataTable

            LocalTable.Load(DB_Reader)

            For Each row As DataRow In LocalTable.Rows
                LitersCounter = row(0)
            Next

            DB_Reader.Close()
            DB_Connection.Close()
            Return LitersCounter
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " GetFirstLitersCounter()")
        End Try
    End Function

    Public Function DeleteTankLoad(ByVal TankID As Integer) As Boolean
        Try
            DB_Command = New SqlCommand With {
                .CommandText = "DEL_TANKLOAD",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("TANKID", TankID)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrió el siguiente error: " & ex.Message & " DeleteTankLoad()")
            Return False
        End Try
    End Function


    Public Function AjustarBalancePorConsumo(tankId As Integer, litros As Decimal, esReversion As Boolean) As Boolean
        Try
            ' Obtener saldo actual del tanque
            Dim cmdSel As New SqlCommand("SELECT TANKBALA FROM OP_TankInformation WHERE TANKORIG = @ID", DB_Connection)
            cmdSel.Parameters.AddWithValue("@ID", tankId)
            DB_Connection.Open()
            Dim result = cmdSel.ExecuteScalar()
            DB_Connection.Close()

            If result Is Nothing OrElse IsDBNull(result) Then
                Throw New Exception($"No existe información del tanque seleccionado (ID {tankId}).")
            End If

            Dim saldoActual As Decimal = CDec(result)
            Dim nuevoSaldo As Decimal

            If esReversion Then
                ' Si eliminamos o revertimos, devolvemos litros al tanque
                nuevoSaldo = saldoActual + litros
            Else
                ' Si consumimos, restamos litros
                If saldoActual <= 0 Then
                    Throw New Exception($"El tanque ID {tankId} no tiene litros disponibles.")
                End If
                If saldoActual < litros Then
                    Throw New Exception($"Saldo insuficiente. El tanque ID {tankId} solo tiene {saldoActual:N2} L.")
                End If
                nuevoSaldo = saldoActual - litros
            End If

            ' Actualizar saldo
            Dim cmdUpd As New SqlCommand("UPDATE OP_TankInformation SET TANKBALA = @NuevoSaldo WHERE TANKORIG = @ID", DB_Connection)
            cmdUpd.Parameters.AddWithValue("@NuevoSaldo", nuevoSaldo)
            cmdUpd.Parameters.AddWithValue("@ID", tankId)
            DB_Connection.Open()
            cmdUpd.ExecuteNonQuery()
            DB_Connection.Close()
            Return True

        Catch ex As Exception
            DB_Connection.Close()
            Throw New Exception("Error en AjustarBalancePorConsumo(): " & ex.Message)
        End Try
    End Function

    Public Function GetHistorial(Optional fechaDesde As Date = Nothing,
                                 Optional fechaHasta As Date = Nothing,
                                 Optional idMaquina As Integer = 0,
                                 Optional idOperador As Integer = 0,
                                 Optional tankId As Integer = 0) As DataTable

        Dim dt As New DataTable()

        Try
            Dim query As String =
                "SELECT 
                    RECID AS [ID],
                    CONVERT(VARCHAR, RECDATE, 103) AS [Fecha],
                    ISNULL(OPERNAME,'Sin operador') AS [Operador],
                    ISNULL(MACHNAME,'Sin máquina') AS [Máquina],
                    ISNULL(TYPENAME,'Sin tipo') AS [Tipo de unidad],
                    FORMAT(ISNULL(Litros,0),'#,0.00') AS [Litros],
                    FORMAT(ISNULL(HorometroActual,0),'#,0.00') AS [Horómetro actual],
                    FORMAT(ISNULL(HorometroAnterior,0),'#,0.00') AS [Horómetro anterior],
                    FORMAT(ISNULL([HRS/KMS],0),'#,0.00') AS [HRS/KMS],
                    FORMAT(ISNULL([REND],0),'#,0.00') AS [Rendimiento],
                    [OBS] AS [Observaciones],
                    Origen AS [Tanque]
                 FROM vOP_RecordsOfLoad_Calculado
                 WHERE 1=1 "

            ' 🔹 Filtros dinámicos
            If fechaDesde <> Date.MinValue AndAlso fechaHasta <> Date.MinValue Then
                query &= $" AND CONVERT(date, RECDATE) BETWEEN '{fechaDesde:yyyy-MM-dd}' AND '{fechaHasta:yyyy-MM-dd}'"
            End If

            If idMaquina > 0 Then
                query &= $" AND ISNULL(MACHID,0) = {idMaquina}"
            End If

            If idOperador > 0 Then
                query &= $" AND ISNULL(OPERID,0) = {idOperador}"
            End If

            If tankId > 0 Then
                query &= $" AND ISNULL(TankID,0) = {tankId}"
            End If

            query &= " ORDER BY RECDATE DESC"

            Using da As New SqlDataAdapter(query, DB_Connection)
                da.Fill(dt)
            End Using

        Catch ex As Exception
            Throw New Exception("Error al obtener el historial: " & ex.Message)
        End Try

        Return dt
    End Function

    Public Function ObtenerSaldoTanque(tankOrig As Integer) As Decimal
        Dim saldo As Decimal = 0

        Try
            If DB_Connection.State <> ConnectionState.Open Then
                DB_Connection.Open()
            End If

            Dim query As String = "
            SELECT TOP 1 TANKBALA 
            FROM OP_TankInformation 
            WHERE TANKORIG = @id 
            ORDER BY TANKDATE DESC"

            Using cmd As New SqlCommand(query, DB_Connection)
                cmd.Parameters.AddWithValue("@id", tankOrig)

                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    saldo = Convert.ToDecimal(result)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al obtener saldo: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally

        End Try

        Return saldo
    End Function



End Class

