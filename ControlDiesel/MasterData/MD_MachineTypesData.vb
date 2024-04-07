Public Class MD_MachineTypesData
    Dim MachineTypes As New CL_MachineTypes

    Private Sub MD_MachineTypesData_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializationOfFields()
    End Sub

    Private Sub InitializationOfFields()
        ResetFields()
        DisplayRecords()
    End Sub

    Private Sub DisplayRecords()
        DGV_DisplayData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        DGV_DisplayData.AutoResizeColumns()
        DGV_DisplayData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DGV_DisplayData.DataSource = MachineTypes.GetListOfMachineTypes()

        DGV_DisplayData.Columns(2).HeaderText = "ID"
        DGV_DisplayData.Columns(2).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(3).HeaderText = "Nombre de tipo"
        DGV_DisplayData.Columns(3).SortMode = DataGridViewColumnSortMode.NotSortable

        DGV_DisplayData.Columns(2).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        DGV_DisplayData.Columns(3).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DGV_DisplayData.ClearSelection()
    End Sub

    Private Sub ResetFields()
        TB_ID.Text = 0
        TB_MachineTypeName.Text = ""
    End Sub

    Private Sub DGV_DisplayData_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_DisplayData.CellContentClick
        If e.RowIndex = -1 Then
            Return
        End If

        Dim colName As String = DGV_DisplayData.Columns(e.ColumnIndex).Name
        Dim selectedRow As DataGridViewRow
        selectedRow = DGV_DisplayData.Rows(e.RowIndex)
        If colName = "CBI_Edit" Then
            TB_ID.Text = selectedRow.Cells(2).Value.ToString()?.Trim()
            TB_MachineTypeName.Text = selectedRow.Cells(3).Value.ToString()?.Trim()
        ElseIf colName = "CBI_Delete" Then
            Dim result As DialogResult = MessageBox.Show("¿Desea eliminar este tipo de maquinaria?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                MachineTypes.DeleteRecordOfMachineType(selectedRow.Cells(2).Value)
                MessageBox.Show("El tipo de maquinaria fue eliminado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                InitializationOfFields()
            End If
        End If
    End Sub

    Private Sub BT_Save_Click(sender As Object, e As EventArgs) Handles BT_Save.Click
        If TB_MachineTypeName.Text <> "" Then
            Dim message As String
            Dim id As Integer = CInt(TB_ID.Text.ToString())
            Dim recordMachineType As New CL_MachineTypes(TB_ID.Text, TB_MachineTypeName.Text)
            If id = 0 Then
                recordMachineType.InsertRecordOfMachineType()
                message = "El tipo de maquinaria fue agregado correctamente"
            Else
                recordMachineType.UpdateRecordOfMachineType()
                message = "El tipo de maquinaria fue actualizado correctamente"
            End If
            MessageBox.Show(message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            InitializationOfFields()
        Else
            MsgBox("Todo los campos son obligatorios.")
        End If
    End Sub
End Class