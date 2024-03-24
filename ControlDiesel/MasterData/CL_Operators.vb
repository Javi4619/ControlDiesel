Imports System.Data.Common
Imports System.Data.SqlClient
Imports System.Diagnostics.Metrics

Public Class CL_Operators
    Public DB_Connection As SqlConnection
    Public DB_Command As SqlCommand
    Public DB_Reader As SqlDataReader

    Dim _OPERID As Object
    Dim _OPERNAME As Object
    Dim _OPLASTNA As Object
    Dim _OPSELAST As Object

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

    Public Property OPLASTNA As Object
        Get
            Return _OPLASTNA
        End Get
        Set(value As Object)
            _OPLASTNA = value
        End Set
    End Property

    Public Property OPSELAST As Object
        Get
            Return _OPSELAST
        End Get
        Set(value As Object)
            _OPSELAST = value
        End Set
    End Property

    Sub New()
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
    End Sub

    Public Function GetListOfOperators() As DataTable

        Try
            DB_Command = New SqlCommand With {
            .CommandText = "SEL_GETALLOPERATORSLIST",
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
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " GetListOfOperators()")
        End Try

    End Function


End Class
