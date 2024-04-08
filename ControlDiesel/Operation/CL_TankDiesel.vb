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

    Sub New()
        DB_Connection = New SqlConnection(My.Settings.ConnectionString)
    End Sub

    Public Function GetTankBalance() As Decimal
        Dim LitersCounter As Decimal = 0.0

        Try
            DB_Command = New SqlCommand With {
                .CommandText = "SEL_GETTANKBALANCE",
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

    Public Function UpdateTankBalance() As Boolean
        Try
            DB_Command = New SqlCommand With {
                .CommandText = "UPD_UPDATETANKBALANCE",
                .CommandType = CommandType.StoredProcedure
            }
            DB_Connection.Open()
            DB_Command.Connection = DB_Connection
            DB_Command.Parameters.AddWithValue("TANKBALA", TANKBALA)
            DB_Command.ExecuteNonQuery()

            DB_Connection.Close()
            Return True

        Catch ex As Exception
            DB_Connection.Close()
            MsgBox("Ocurrio el siguiente error: " & ex.Message & " UpdateTankBalance()")
        End Try
    End Function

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
End Class
