Imports System.Data.SqlClient

Public Class CL_MachineTypes
    Public DB_Connection As SqlConnection
    Public DB_Command As SqlCommand
    Public DB_Reader As SqlDataReader

    Dim _TYPEID As Object
    Dim _TYPENAME As Object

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

    Sub New()
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
    End Sub

    Sub New(P_TYPEID, P_TYPENAME)
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
        TYPEID = P_TYPEID
        TYPENAME = P_TYPENAME
    End Sub

    Public Function GetListOfMachineTypes() As DataTable

        Try
            DB_Command = New SqlCommand With {
            .CommandText = "SEL_GETALLMACHINETYPES",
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
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " GetListOfMachineTypes()")
        End Try

    End Function

    Public Function InsertRecordOfMachineType() As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "INS_MACHINETYPE",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("TYPENAME", _TYPENAME)

            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " InsertRecordOfMachineType()")
        End Try
        Return F_Resutl
    End Function

    Public Function UpdateRecordOfMachineType() As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "UPD_MACHINETYPE",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("TYPEID", _TYPEID)
            DB_Command.Parameters.AddWithValue("TYPENAME", _TYPENAME)

            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " UpdateRecordOfMachineType()")
        End Try
        Return F_Resutl
    End Function

    Public Function DeleteRecordOfMachineType(P_TYPEID) As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "DEL_MACHINETYPE",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("TYPEID", P_TYPEID)

            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " DeleteRecordOfMachineType()")
        End Try
        Return F_Resutl
    End Function

End Class
