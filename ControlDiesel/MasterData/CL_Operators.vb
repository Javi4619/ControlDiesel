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
    Dim _OPNICK As Object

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

    Public Property OPNICK As String
        Get
            Return _OPNICK
        End Get
        Set(ByVal value As String)
            _OPNICK = value
        End Set
    End Property

    Sub New()
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
    End Sub

    Sub New(P_OPERID, P_OPERNAME, P_OPLASTNA, P_OPSELAST, P_OPNICK)
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
        OPERID = P_OPERID
        OPERNAME = P_OPERNAME
        OPLASTNA = P_OPLASTNA
        OPSELAST = P_OPSELAST
        OPNICK = P_OPNICK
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

    Public Function InsertRecordOfOperator() As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "INS_OPERATOR",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("OPERNAME", _OPERNAME)
            DB_Command.Parameters.AddWithValue("OPLASTNA", _OPLASTNA)
            DB_Command.Parameters.AddWithValue("OPSELAST", _OPSELAST)
            DB_Command.Parameters.AddWithValue("OPNICKNAME", _OPNICK)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " InsertRecordOfOperator()")
        End Try
        Return F_Resutl
    End Function

    Public Function UpdateRecordOfOperator() As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "UPD_OPERATOR",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("OPERID", _OPERID)
            DB_Command.Parameters.AddWithValue("OPERNAME", _OPERNAME)
            DB_Command.Parameters.AddWithValue("OPLASTNA", _OPLASTNA)
            DB_Command.Parameters.AddWithValue("OPSELAST", _OPSELAST)
            DB_Command.Parameters.AddWithValue("OPNICKNAME", _OPNICK)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " UpdateRecordOfOperator()")
        End Try
        Return F_Resutl
    End Function

    Public Function DeleteRecordOfOperator(P_OPERID) As Boolean
        Dim F_Resutl = False
        Try

            DB_Command = New SqlCommand With {
                .CommandText = "DEL_OPERATOR",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("OPERID", P_OPERID)

            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True
        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " DeleteRecordOfOperator()")
        End Try
        Return F_Resutl
    End Function

End Class
