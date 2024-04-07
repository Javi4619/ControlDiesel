Imports System.Data.SqlClient

Public Class CL_MachineControlTypes
    Public DB_Connection As SqlConnection
    Public DB_Command As SqlCommand
    Public DB_Reader As SqlDataReader

    Dim _CONTID As Object
    Dim _CONNAME As Object

    Public Property CONTID As Object
        Get
            Return _CONTID
        End Get
        Set(value As Object)
            _CONTID = value
        End Set
    End Property

    Public Property CONNAME As Object
        Get
            Return _CONNAME
        End Get
        Set(value As Object)
            _CONNAME = value
        End Set
    End Property

    Sub New()
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
    End Sub

    Public Function GetListOfMachineControlTypes() As DataTable

        Try
            DB_Command = New SqlCommand With {
            .CommandText = "SEL_GETALLMACHINECONTROLTYPES",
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
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " GetListOfMachineControlTypes()")
        End Try

    End Function
End Class
