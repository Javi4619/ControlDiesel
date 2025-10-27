Imports System.Data.Common
Imports System.Data.SqlClient

Public Class CL_Machines
    Public DB_Connection As SqlConnection
    Public DB_Command As SqlCommand
    Public DB_Reader As SqlDataReader

    Dim _MACHID As Object
    Dim _MACHNAME As Object
    Dim _TYPEID As Object
    Dim _CONTID As Object
    Dim _COUNTER As Object
    Dim _COUNTERX As Object
    Dim _LASTOPER As Object
    Dim _METAX As Object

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

    Public Property TYPEID As Object
        Get
            Return _TYPEID
        End Get
        Set(value As Object)
            _TYPEID = value
        End Set
    End Property

    Public Property CONTID As Object
        Get
            Return _CONTID
        End Get
        Set(value As Object)
            _CONTID = value
        End Set
    End Property

    Public Property COUNTER As Object
        Get
            Return _COUNTER
        End Get
        Set(value As Object)
            _COUNTER = value
        End Set
    End Property

    Public Property LASTOPER As Object
        Get
            Return _LASTOPER
        End Get
        Set(value As Object)
            _LASTOPER = value
        End Set
    End Property

    Public Property COUNTERX As Object
        Get
            Return _COUNTERX
        End Get
        Set(value As Object)
            _COUNTERX = value
        End Set
    End Property

    Public Property METAX As Object
        Get
            Return _METAX
        End Get
        Set(value As Object)
            _METAX = value
        End Set
    End Property


    Sub New()
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
    End Sub

    Sub New(P_MACHID, P_MACHNAME, P_TYPEID, P_CONTID, P_COUNTER, P_COUNTERX, P_METAX)
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
        MACHID = P_MACHID
        MACHNAME = P_MACHNAME
        TYPEID = P_TYPEID
        CONTID = P_CONTID
        COUNTER = P_COUNTER
        COUNTERX = P_COUNTERX
        METAX = P_METAX
    End Sub

    Public Function GetListOfMachines() As DataTable

        Try
            DB_Command = New SqlCommand With {
            .CommandText = "SEL_GETALLMACHINESLIST",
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
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " GetListOfMachines()")
        End Try

    End Function

    Public Function GetMachineDetails() As DataTable

        Try
            DB_Command = New SqlCommand With {
            .CommandText = "SEL_GETMACHINEDETAILS",
            .CommandType = CommandType.StoredProcedure
            }

            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("MACHID", _MACHID)
            DB_Reader = DB_Command.ExecuteReader()

            Dim QueryTable As New DataTable
            QueryTable.Load(DB_Reader)
            DB_Reader.Close()
            DB_Connection.Close()

            Return QueryTable
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " GetMachineDetails()")
        End Try

    End Function

    Public Function GetMachineDetailsTransaction(sqlConnection, transaction) As DataTable

        Try
            DB_Command = New SqlCommand With {
            .CommandText = "SEL_GETMACHINEDETAILS",
            .CommandType = CommandType.StoredProcedure,
            .Transaction = transaction
            }

            'sqlConnection.Open()
            DB_Command.Connection = sqlConnection
            DB_Command.Parameters.AddWithValue("MACHID", _MACHID)
            DB_Reader = DB_Command.ExecuteReader()

            Dim QueryTable As New DataTable
            QueryTable.Load(DB_Reader)
            DB_Reader.Close()
            'sqlConnection.Close()

            Return QueryTable
        Catch ex As Exception
            'sqlConnection.Close()
            Throw New Exception("Ocurrio el siguiente error: " & ex.Message & " GetMachineDetails()")
        End Try

    End Function

    Public Function GetMachineDetailsByName() As DataTable

        Try
            DB_Command = New SqlCommand With {
            .CommandText = "SEL_GETMACHINEDETAILSBYNAME",
            .CommandType = CommandType.StoredProcedure
            }

            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("MACHNAME", _MACHNAME)
            DB_Reader = DB_Command.ExecuteReader()

            Dim QueryTable As New DataTable
            QueryTable.Load(DB_Reader)
            DB_Reader.Close()
            DB_Connection.Close()

            Return QueryTable
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " GetMachineDetailsByName()")
        End Try

    End Function

    Public Function UpdateMachineCounter() As Boolean
        Try
            DB_Command = New SqlCommand With {
                .CommandText = "UPD_UPDATEMACHINECOUNTER",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("MACHID", _MACHID)
            DB_Command.Parameters.AddWithValue("COUNTER", _COUNTER)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True

        Catch ex As Exception
            DB_Connection.Close()
            'MsgBox("Ocurrio el siguiente error: " & ex.Message & " UpdateMachineCounter()")
            Throw New Exception("Ocurrio el siguiente error: " & ex.Message & " UpdateMachineCounter()")
        End Try
    End Function

    Public Function UpdateMachineCounterTransaction(sqlConnection, transaction) As Boolean
        Try
            DB_Command = New SqlCommand With {
                .CommandText = "UPD_UPDATEMACHINECOUNTER",
                .CommandType = CommandType.StoredProcedure,
                .Transaction = transaction
            }
            'DB_Connection.Open()
            DB_Command.Connection = sqlConnection
            DB_Command.Parameters.AddWithValue("MACHID", _MACHID)
            DB_Command.Parameters.AddWithValue("COUNTER", _COUNTER)
            DB_Command.ExecuteNonQuery()

            'DB_Connection.Close()
            Return True

        Catch ex As Exception
            'DB_Connection.Close()
            'MsgBox("Ocurrio el siguiente error: " & ex.Message & " UpdateMachineCounter()")
            Throw New Exception("Ocurrio el siguiente error: " & ex.Message & " UpdateMachineCounter()")
        End Try
    End Function

    Public Function UpdateMachineOperator() As Boolean
        Try
            DB_Command = New SqlCommand With {
                .CommandText = "UPD_UPDATEMACHINEOPERATOR",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("MACHID", _MACHID)
            DB_Command.Parameters.AddWithValue("LASTOPER", _LASTOPER)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True

        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " UpdateMachineOperator()")
        End Try
    End Function

    Public Function InsertRecordOfMachine() As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "INS_MACHINE",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("MACHNAME", _MACHNAME)
            DB_Command.Parameters.AddWithValue("TYPEID", _TYPEID)
            DB_Command.Parameters.AddWithValue("CONTID", _CONTID)
            DB_Command.Parameters.AddWithValue("COUNTER", _COUNTER)
            DB_Command.Parameters.AddWithValue("COUNTERX", _COUNTERX)
            DB_Command.Parameters.AddWithValue("METAX", _METAX)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " InsertRecordOfMachine()")
        End Try
        Return F_Resutl
    End Function

    Public Function UpdateRecordOfMachine() As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "UPD_MACHINE",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("MACHID", _MACHID)
            DB_Command.Parameters.AddWithValue("MACHNAME", _MACHNAME)
            DB_Command.Parameters.AddWithValue("TYPEID", _TYPEID)
            DB_Command.Parameters.AddWithValue("CONTID", _CONTID)
            DB_Command.Parameters.AddWithValue("COUNTER", _COUNTER)
            DB_Command.Parameters.AddWithValue("COUNTERX", _COUNTERX)
            DB_Command.Parameters.AddWithValue("METAX", _METAX)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " UpdateRecordOfMachine()")
        End Try
        Return F_Resutl
    End Function

    Public Function DeleteRecordOfMachine(P_MACHID) As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "DEL_MACHINE",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("MACHID", P_MACHID)

            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " DeleteRecordOfMachine()")
        End Try
        Return F_Resutl
    End Function
End Class
