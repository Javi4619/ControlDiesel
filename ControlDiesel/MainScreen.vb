Public Class MainScreen


    Private Sub RegistroDeConsumoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDeConsumoToolStripMenuItem.Click
        Dim OP_CaptureRecords = New OP_CaptureRecords
        If Not TheFormIsAlreadyLoaded(OP_CaptureRecords.Name) Then
            OP_CaptureRecordSimple.MdiParent = Me
            OP_CaptureRecordSimple.Show()
        End If

    End Sub

    Private Sub RegistroDePipaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDePipaToolStripMenuItem.Click
        Dim OP_TankRegistration = New OP_TankRegistration
        If Not TheFormIsAlreadyLoaded(OP_TankRegistration.Name) Then
            OP_TankRegistration.MdiParent = Me
            OP_TankRegistration.Show()
        End If
    End Sub

    Private Function TheFormIsAlreadyLoaded(ByVal pFormName As String) As Boolean

        TheFormIsAlreadyLoaded = False

        'If FirstName Is Nothing And pFormName IsNot "LoginScreen" Then
        '    TheFormIsAlreadyLoaded = True
        '    Exit Function
        'End If

        For Each frm As Form In Application.OpenForms
            If frm.Name.Equals(pFormName) Then
                TheFormIsAlreadyLoaded = True
                Exit Function
            End If
        Next

    End Function

    Private Sub DatosDeOperadoresToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DatosDeOperadoresToolStripMenuItem.Click
        Dim MD_OperatorsData = New MD_OperatorsData
        If Not TheFormIsAlreadyLoaded(MD_OperatorsData.Name) Then
            MD_OperatorsData.MdiParent = Me
            MD_OperatorsData.Show()
        End If
    End Sub

    Private Sub TiposDeMaquinasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TiposDeMaquinasToolStripMenuItem.Click
        Dim MD_MachineTypesData = New MD_MachineTypesData
        If Not TheFormIsAlreadyLoaded(MD_MachineTypesData.Name) Then
            MD_MachineTypesData.MdiParent = Me
            MD_MachineTypesData.Show()
        End If
    End Sub

    Private Sub RegistroDeMaquinasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDeMaquinasToolStripMenuItem.Click
        Dim MD_MachinesData = New MD_MachinesData
        If Not TheFormIsAlreadyLoaded(MD_MachinesData.Name) Then
            MD_MachinesData.MdiParent = Me
            MD_MachinesData.Show()
        End If
    End Sub
End Class
