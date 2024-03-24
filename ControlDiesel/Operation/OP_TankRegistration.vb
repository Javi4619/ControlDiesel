Imports System.Data.Common
Imports System.Data.SqlClient

Public Class OP_TankRegistration
    Dim Tank As New CL_TankDiesel
    Dim ConsumptionRecord As New CL_DieselConsumption

    Private Sub BT_SaveTank_Click(sender As Object, e As EventArgs) Handles BT_SaveTank.Click
        If DTP_TankDate.Text <> "" And TB_TotalLoadQuantity.Text <> "" And TB_LitersCounter.Text <> "" And TB_LitersBalance.Text <> "" And TB_Comment.Text <> "" Then
            Dim TempDateTime As DateTime = DTP_TankDate.Value

            Tank.TANKDATE = TempDateTime
            Tank.TANKLOAD = CDec(TB_TotalLoadQuantity.Text)
            Tank.TANKCOUN = CDec(TB_LitersCounter.Text)
            Tank.TANKBALA = CDec(TB_LitersBalance.Text) + CDec(TB_TotalLoadQuantity.Text)
            Tank.TANKCOMM = TB_Comment.Text
            If Tank.InsertTankLoad() Then
                MessageBox.Show("Se registró correctamente la carga.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                InitializationOfFields()
            End If
        Else
            MessageBox.Show("Verique que los campos hayan sido completados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

    End Sub

    Private Sub OP_TankRegistration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializationOfFields()
    End Sub

    Private Sub InitializationOfFields()
        DTP_TankDate.Text = Date.Now
        DTP_TankDate.Format = DateTimePickerFormat.Long
        TB_TotalLoadQuantity.Text = ""
        TB_LitersCounter.Text = ConsumptionRecord.GetLastLitersCounter()
        TB_LitersBalance.Text = Tank.GetTankBalance()
        TB_Comment.Text = ""

        DisplayRecords()
    End Sub

    Private Sub TB_TotalLoadQuantity_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TB_TotalLoadQuantity.KeyPress
        FiltrarCaracteresNumericos(DirectCast(sender, TextBox), e)
    End Sub

    ' Esta función filtra los caracteres permitidos en el TextBox
    Private Function FiltrarCaracteresNumericos(ByRef textBox As TextBox, ByVal e As KeyPressEventArgs) As Boolean
        ' Lista de caracteres permitidos
        Dim caracteresPermitidos As String = "0123456789,."

        ' Verificar si el carácter presionado está en la lista de permitidos
        If Not (caracteresPermitidos.Contains(e.KeyChar) OrElse e.KeyChar = ChrW(Keys.Back) OrElse e.KeyChar = ChrW(Keys.Delete)) Then
            ' Si no está permitido, cancelar la entrada del carácter
            e.Handled = True
            Return False
        End If

        Return True
    End Function

    Private Sub TB_LitersCounter_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TB_LitersCounter.KeyPress
        FiltrarCaracteresNumericos(DirectCast(sender, TextBox), e)
    End Sub

    Private Sub DisplayRecords()
        DGV_DisplayTankInformation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        DGV_DisplayTankInformation.AutoResizeColumns()
        DGV_DisplayTankInformation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DGV_DisplayTankInformation.DataSource = Tank.GetTankInformation()
    End Sub

    Private Sub TB_LitersBalance_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TB_LitersBalance.KeyPress
        FiltrarCaracteresNumericos(DirectCast(sender, TextBox), e)
    End Sub
End Class