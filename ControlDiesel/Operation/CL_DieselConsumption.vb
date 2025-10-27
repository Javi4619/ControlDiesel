Imports System.Data.Common
Imports System.Data.SqlClient
Imports System.Runtime.Intrinsics.Arm
Imports System.Security.Cryptography

Public Class CL_DieselConsumption
    Public DB_Connection As SqlConnection
    Public DB_Command As SqlCommand
    Public DB_Reader As SqlDataReader
    Private ReadOnly _connString As String = ControlDiesel.My.MySettings.Default.ConnectionString

    Dim _RECID As Object
    Dim _RECDATE As Object
    Dim _TYPEID As Object
    Dim _TYPENAME As Object
    Dim _OPERID As Object
    Dim _OPERNAME As Object
    Dim _MACHID As Object
    Dim _MACHNAME As Object
    Dim _RECLOAD As Object
    Dim _RECCOOLD As Object
    Dim _RECCOUNT As Object
    Dim _RECUOM As Object
    Dim _RECCOLOL As Object
    Dim _RECCOLIT As Object
    Dim _RECCHECK As Object
    Dim _RECDIFFE As Object
    Dim _RECPERF As Object
    Dim _TANKSTOL As Object
    Dim _TANKSTAT As Object

    Public Property RECID As Object
        Get
            Return _RECID
        End Get
        Set(value As Object)
            _RECID = value
        End Set
    End Property

    Public Property RECDATE As Object
        Get
            Return _RECDATE
        End Get
        Set(value As Object)
            _RECDATE = value
        End Set
    End Property

    Public Property TYPEID As Object
        Get
            Return _TYPEID
        End Get
        Set(value As Object)
            _TYPEID = value
        End Set
    End Property

    Public Property TYPENAME As Object
        Get
            Return _TYPENAME
        End Get
        Set(value As Object)
            _TYPENAME = value
        End Set
    End Property

    Public Property OPERID As Object
        Get
            Return _OPERID
        End Get
        Set(value As Object)
            _OPERID = value
        End Set
    End Property

    Public Property OPERNAME As Object
        Get
            Return _OPERNAME
        End Get
        Set(value As Object)
            _OPERNAME = value
        End Set
    End Property

    Public Property MACHID As Object
        Get
            Return _MACHID
        End Get
        Set(value As Object)
            _MACHID = value
        End Set
    End Property

    Public Property MACHNAME As Object
        Get
            Return _MACHNAME
        End Get
        Set(value As Object)
            _MACHNAME = value
        End Set
    End Property

    Public Property RECLOAD As Object
        Get
            Return _RECLOAD
        End Get
        Set(value As Object)
            _RECLOAD = value
        End Set
    End Property

    Public Property RECCOOLD As Object
        Get
            Return _RECCOOLD
        End Get
        Set(value As Object)
            _RECCOOLD = value
        End Set
    End Property

    Public Property RECCOUNT As Object
        Get
            Return _RECCOUNT
        End Get
        Set(value As Object)
            _RECCOUNT = value
        End Set
    End Property

    Public Property RECUOM As Object
        Get
            Return _RECUOM
        End Get
        Set(value As Object)
            _RECUOM = value
        End Set
    End Property

    Public Property RECCOLOL As Object
        Get
            Return _RECCOLOL
        End Get
        Set(value As Object)
            _RECCOLOL = value
        End Set
    End Property

    Public Property RECCOLIT As Object
        Get
            Return _RECCOLIT
        End Get
        Set(value As Object)
            _RECCOLIT = value
        End Set
    End Property

    Public Property RECCHECK As Object
        Get
            Return _RECCHECK
        End Get
        Set(value As Object)
            _RECCHECK = value
        End Set
    End Property

    Public Property RECDIFFE As Object
        Get
            Return _RECDIFFE
        End Get
        Set(value As Object)
            _RECDIFFE = value
        End Set
    End Property

    Public Property RECPERF As Object
        Get
            Return _RECPERF
        End Get
        Set(value As Object)
            _RECPERF = value
        End Set
    End Property

    Public Property TANKSTOL As Object
        Get
            Return _TANKSTOL
        End Get
        Set(value As Object)
            _TANKSTOL = value
        End Set
    End Property

    Public Property TANKSTAT As Object
        Get
            Return _TANKSTAT
        End Get
        Set(value As Object)
            _TANKSTAT = value
        End Set
    End Property

    Public Property TankID As Integer

    Sub New()
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
    End Sub

    Sub New(P_RECID, P_RECDATE, P_TYPENAME, P_MACHID, P_MACHNAME, P_RECLOAD, P_RECCOOLD, P_RECCOUNT, P_RECUOM, P_RECCOLOL, P_RECCOLIT,
            P_RECCHECK, P_RECDIFFE, P_RECPERF, P_TANKSTOL, P_TANKSTAT, P_OPERNAME)

        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
        RECID = P_RECID
        RECDATE = P_RECDATE
        TYPENAME = P_TYPENAME
        OPERNAME = P_OPERNAME
        MACHID = P_MACHID
        MACHNAME = P_MACHNAME
        RECLOAD = P_RECLOAD
        RECCOOLD = P_RECCOOLD
        RECCOUNT = P_RECCOUNT
        RECUOM = P_RECUOM
        RECCOLOL = P_RECCOLOL
        RECCOLIT = P_RECCOLIT
        RECCHECK = P_RECCHECK
        RECDIFFE = P_RECDIFFE
        RECPERF = P_RECPERF
        TANKSTOL = P_TANKSTOL
        TANKSTAT = P_TANKSTAT

    End Sub

    Public Function InsertRecordOfConsumption() As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "INS_RECORDOFLOAD",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("RECDATE", _RECDATE)
            DB_Command.Parameters.AddWithValue("TYPEID", _TYPEID)
            DB_Command.Parameters.AddWithValue("TYPENAME", _TYPENAME)
            DB_Command.Parameters.AddWithValue("OPERID", _OPERID)
            DB_Command.Parameters.AddWithValue("OPERNAME", _OPERNAME)
            DB_Command.Parameters.AddWithValue("MACHID", _MACHID)
            DB_Command.Parameters.AddWithValue("MACHNAME", _MACHNAME)
            DB_Command.Parameters.AddWithValue("RECLOAD", _RECLOAD)
            DB_Command.Parameters.AddWithValue("RECCOOLD", _RECCOOLD)
            DB_Command.Parameters.AddWithValue("RECCOUNT", _RECCOUNT)
            DB_Command.Parameters.AddWithValue("RECUOM", _RECUOM)
            DB_Command.Parameters.AddWithValue("RECCOLOL", _RECCOLOL)
            DB_Command.Parameters.AddWithValue("RECCOLIT", _RECCOLIT)
            DB_Command.Parameters.AddWithValue("RECCHECK", _RECCHECK)
            DB_Command.Parameters.AddWithValue("RECDIFFE", _RECDIFFE)
            DB_Command.Parameters.AddWithValue("RECPERF", _RECPERF)
            DB_Command.Parameters.AddWithValue("TANKSTOL", _TANKSTOL)
            DB_Command.Parameters.AddWithValue("TANKSTAT", _TANKSTAT)
            DB_Command.Parameters.AddWithValue("TankID", TankID)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " InsertRecordOfConsumption()")
        End Try
        Return F_Resutl
    End Function

    Public Function UpdateRecordOfConsumption() As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "UPD_RECORDOFLOAD",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("RECID", _RECID)
            DB_Command.Parameters.AddWithValue("TYPENAME", _TYPENAME)
            DB_Command.Parameters.AddWithValue("MACHNAME", _MACHNAME)
            DB_Command.Parameters.AddWithValue("RECLOAD", CDec(_RECLOAD))
            DB_Command.Parameters.AddWithValue("RECCOOLD", CDec(_RECCOOLD))
            DB_Command.Parameters.AddWithValue("RECCOUNT", CDec(_RECCOUNT))
            DB_Command.Parameters.AddWithValue("RECUOM", _RECUOM)
            DB_Command.Parameters.AddWithValue("RECCOLOL", CDec(_RECCOLOL))
            DB_Command.Parameters.AddWithValue("RECCOLIT", CDec(_RECCOLIT))
            DB_Command.Parameters.AddWithValue("RECCHECK", CDec(_RECCHECK))
            DB_Command.Parameters.AddWithValue("RECDIFFE", CDec(_RECDIFFE))
            DB_Command.Parameters.AddWithValue("RECPERF", CDec(_RECPERF))
            DB_Command.Parameters.AddWithValue("TANKSTOL", CDec(_TANKSTOL))
            DB_Command.Parameters.AddWithValue("TANKSTAT", CDec(_TANKSTAT))
            DB_Command.Parameters.AddWithValue("OPERNAME", _OPERNAME)
            DB_Command.Parameters.AddWithValue("TankID", TankID)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " UpdateRecordOfConsumption()")
        End Try
        Return F_Resutl
    End Function

    Public Function UpdateRecordOfConsumptionTransaction(sqlConnection, transaction) As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "UPD_RECORDOFLOAD",
                .CommandType = CommandType.StoredProcedure,
                .Transaction = transaction
            }
            'sqlConnection.Open()
            DB_Command.Connection = sqlConnection
            DB_Command.Parameters.AddWithValue("RECID", _RECID)
            DB_Command.Parameters.AddWithValue("TYPENAME", _TYPENAME)
            DB_Command.Parameters.AddWithValue("MACHNAME", _MACHNAME)
            DB_Command.Parameters.AddWithValue("RECLOAD", CDec(_RECLOAD))
            DB_Command.Parameters.AddWithValue("RECCOOLD", CDec(_RECCOOLD))
            DB_Command.Parameters.AddWithValue("RECCOUNT", CDec(_RECCOUNT))
            DB_Command.Parameters.AddWithValue("RECUOM", _RECUOM)
            DB_Command.Parameters.AddWithValue("RECCOLOL", CDec(_RECCOLOL))
            DB_Command.Parameters.AddWithValue("RECCOLIT", CDec(_RECCOLIT))
            DB_Command.Parameters.AddWithValue("RECCHECK", CDec(_RECCHECK))
            DB_Command.Parameters.AddWithValue("RECDIFFE", CDec(_RECDIFFE))
            DB_Command.Parameters.AddWithValue("RECPERF", CDec(_RECPERF))
            DB_Command.Parameters.AddWithValue("TANKSTOL", CDec(_TANKSTOL))
            DB_Command.Parameters.AddWithValue("TANKSTAT", CDec(_TANKSTAT))
            DB_Command.Parameters.AddWithValue("OPERNAME", _OPERNAME)

            DB_Command.ExecuteNonQuery()

            'sqlConnection.Close()
            Return True
        Catch ex As Exception
            'sqlConnection.Close()
            Throw New Exception("Ocurrio el siguiente error: " & ex.Message & " UpdateRecordOfConsumption()")
        End Try
        Return F_Resutl
    End Function

    Public Function GetConsumptionRecords() As DataTable
        Dim dt As New DataTable()

        Dim sql As String =
"SELECT  
  COALESCE(NULLIF(CONCAT('', RECID), ''), 'sin dato')             AS [Folio],
  COALESCE(NULLIF(CONCAT('', RECDATE), ''), 'sin dato')           AS [Fecha y hora],
  COALESCE(NULLIF(CONCAT('', TYPEID), ''), 'sin dato')            AS [Tipo (ID)],
  COALESCE(NULLIF(CONCAT('', TYPENAME), ''), 'sin dato')          AS [Tipo de evento],
  COALESCE(NULLIF(CONCAT('', OPERID), ''), 'sin dato')            AS [Operador (ID)],
  COALESCE(NULLIF(CONCAT('', OPERNAME), ''), 'sin dato')          AS [Nombre del operador],
  COALESCE(NULLIF(CONCAT('', MACHID), ''), 'sin dato')            AS [Máquina (ID)],
  COALESCE(NULLIF(CONCAT('', MACHNAME), ''), 'sin dato')          AS [Nombre de la máquina],
  COALESCE(NULLIF(CONCAT('', RECLOAD), ''), 'sin dato')           AS [Litros del evento],
  COALESCE(NULLIF(CONCAT('', RECCOUNT), ''), 'sin dato')          AS [Contador actual],
  COALESCE(NULLIF(CONCAT('', RECCOLOL), ''), 'sin dato')          AS [Contador litros anterior],
  COALESCE(NULLIF(CONCAT('', RECCOLIT), ''), 'sin dato')          AS [Contador litros actual],
  CASE 
    WHEN RECCHECK IS NULL THEN 'sin dato'
    WHEN RECCHECK = 1     THEN 'Sí'
    WHEN RECCHECK = 0     THEN 'No'
    ELSE COALESCE(NULLIF(CONCAT('', RECCHECK), ''), 'sin dato')
  END                                                             AS [Registro validado],
  COALESCE(NULLIF(CONCAT('', RECDIFFE), ''), 'sin dato')          AS [Diferencia registrada],
  COALESCE(NULLIF(CONCAT('', RECPERF), ''), 'sin dato')           AS [Rendimiento reportado (bruto)],
  COALESCE(NULLIF(CONCAT('', TANKSTOL), ''), 'sin dato')          AS [Stock del tanque],
  COALESCE(NULLIF(CONCAT('', TANKSTAT), ''), 'sin dato')          AS [Estatus del tanque],
  CASE 
    WHEN ISMAINTANK IS NULL THEN 'sin dato'
    WHEN ISMAINTANK = 1     THEN 'Tanque principal'
    WHEN ISMAINTANK = 0     THEN 'Otro (secundario/móvil)'
    ELSE COALESCE(NULLIF(CONCAT('', ISMAINTANK), ''), 'sin dato')
  END                                                             AS [Tipo de tanque (flag)],
  CASE 
    WHEN TankID IS NULL THEN 'sin dato'
    WHEN TankID = 1     THEN 'Principal'
    WHEN TankID = 2     THEN 'Secundario'
    WHEN TankID = 3     THEN 'Móvil'
    ELSE COALESCE(NULLIF(CONCAT('', TankID), ''), 'sin dato')
  END                                                             AS [Tanque (por ID)],
  COALESCE(NULLIF(CONCAT('', CONTID), ''), 'sin dato')            AS [Control (ID)],
  COALESCE(NULLIF(CONCAT('', UNITCODE), ''), 'sin dato')          AS [Unidad de medida],
  COALESCE(NULLIF(CONCAT('', CATEGORY), ''), 'sin dato')          AS [Categoría de unidad],
  COALESCE(NULLIF(CONCAT('', DeltaUnidad), ''), 'sin dato')       AS [Delta de unidad (km/hrs)],
  COALESCE(NULLIF(CONCAT('', ConsumoEvento), ''), 'sin dato')     AS [Consumo del evento (L)],
  COALESCE(NULLIF(CONCAT('', KmPorLitro), ''), 'sin dato')        AS [Rendimiento Km/L],
  COALESCE(NULLIF(CONCAT('', L_100km), ''), 'sin dato')           AS [Consumo L/100 km],
  COALESCE(NULLIF(CONCAT('', LitrosHora), ''), 'sin dato')        AS [Consumo L/hora],
  COALESCE(NULLIF(CONCAT('', Rendimiento), ''), 'sin dato')       AS [Rendimiento genérico]
FROM dbo.vOP_RecordsOfLoad_Calculado
ORDER BY RECDATE ASC, RECID ASC;"

        Using cn As New SqlConnection(_connString)
            Using cmd As New SqlCommand(sql, cn)
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function



Public Function GetLastLitersCounter() As Decimal
        Dim LitersCounter As Decimal = 0.0

        Try
            DB_Command = New SqlCommand With {
                .CommandText = "SEL_GETLASTLITERSCOUNTER",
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
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " GetLastLitersCounter()")
        End Try
    End Function

    Public Sub DeleteRecordOfConsumptionTransaction(conn As SqlConnection, tx As SqlTransaction, recid As Integer)
        If conn Is Nothing Then Throw New ArgumentNullException(NameOf(conn))
        If tx Is Nothing Then Throw New ArgumentNullException(NameOf(tx))

        Const sql As String = "DELETE FROM OP_DieselConsumption WHERE RECID = @RECID;"

        Using cmd As New SqlCommand(sql, conn, tx)
            cmd.Parameters.Add("@RECID", SqlDbType.Int).Value = recid
            Dim rows = cmd.ExecuteNonQuery()
            If rows = 0 Then
                Throw New InvalidOperationException($"No se encontró el registro RECID={recid} para eliminar.")
            End If
        End Using
    End Sub


    Public Sub DeleteRecordOfConsumption(connectionString As String, recid As Integer)
        Using cn As New SqlConnection(connectionString)
            cn.Open()
            Using tx = cn.BeginTransaction()
                Try
                    DeleteRecordOfConsumptionTransaction(cn, tx, recid)
                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

End Class
