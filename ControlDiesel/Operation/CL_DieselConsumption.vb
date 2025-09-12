Imports System.Data.Common
Imports System.Data.SqlClient
Imports System.Runtime.Intrinsics.Arm
Imports System.Security.Cryptography

Public Class CL_DieselConsumption
    Public DB_Connection As SqlConnection
    Public DB_Command As SqlCommand
    Public DB_Reader As SqlDataReader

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
            DB_Command.Parameters.AddWithValue("RECDATE", CDate(Date.Now))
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

    Public Function GetConsupmtionRecords(ByVal P_ISMAINTANK As Byte) As DataTable
        Dim QueryTable As New DataTable()

        Try
            DB_Command = New SqlCommand With {
            .CommandText = "SEL_CONSUMPTIONRECORDS",
            .CommandType = CommandType.StoredProcedure
        }

            DB_Connection.Open()
            DB_Command.Connection = DB_Connection

            ' tinyint en SQL Server = Byte en .NET
            DB_Command.Parameters.Add("@ISMAINTANK", SqlDbType.TinyInt).Value = P_ISMAINTANK

            DB_Reader = DB_Command.ExecuteReader()
            QueryTable.Load(DB_Reader)

            Return QueryTable

        Catch ex As Exception
            ' Evita MsgBox en capa de datos; propaga o loguea
            Throw
        Finally
            If DB_Reader IsNot Nothing AndAlso Not DB_Reader.IsClosed Then DB_Reader.Close()
            If DB_Connection IsNot Nothing AndAlso DB_Connection.State <> ConnectionState.Closed Then DB_Connection.Close()
        End Try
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



End Class
