Public Class MD_OperatorsData
    Dim Operators As New CL_Operators
    Private Sub MD_OperatorsData_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        DGV_DisplayData.DataSource = Operators.GetListOfOperators()

        DGV_DisplayData.Columns(2).HeaderText = "ID"
        DGV_DisplayData.Columns(2).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(3).HeaderText = "Nombre"
        DGV_DisplayData.Columns(3).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(4).HeaderText = "Apellido Paterno"
        DGV_DisplayData.Columns(4).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(5).HeaderText = "Apellido Materno"
        DGV_DisplayData.Columns(5).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(2).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        DGV_DisplayData.Columns(3).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DGV_DisplayData.Columns(4).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DGV_DisplayData.Columns(5).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DGV_DisplayData.ClearSelection()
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
            TB_OperName.Text = selectedRow.Cells(3).Value.ToString()?.Trim()
            TB_OpLastName.Text = selectedRow.Cells(4).Value.ToString()?.Trim()
            TB_OpSelast.Text = selectedRow.Cells(5).Value.ToString()?.Trim()
            txtNickN.Text = selectedRow.Cells(6).Value.ToString()?.Trim()
        ElseIf colName = "CBI_Delete" Then
            Dim result As DialogResult = MessageBox.Show("¿Desea eliminar este operador?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Operators.DeleteRecordOfOperator(selectedRow.Cells(2).Value)
                MessageBox.Show("El operador fue eliminado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                InitializationOfFields()
            End If
        End If
    End Sub

    Private Sub ResetFields()
        TB_ID.Text = 0
        TB_OperName.Text = ""
        TB_OpLastName.Text = ""
        TB_OpSelast.Text = ""
    End Sub

    Private Sub BT_SaveOperator_Click(sender As Object, e As EventArgs) Handles BT_Save.Click
        If TB_OperName.Text <> "" And TB_OpLastName.Text <> "" And TB_OpSelast.Text <> "" Then
            Dim message As String
            Dim idOperator As Integer = CInt(TB_ID.Text.ToString())
            Dim recordOperator As New CL_Operators(TB_ID.Text, TB_OperName.Text, TB_OpLastName.Text, TB_OpSelast.Text, txtNickN.Text)
            If idOperator = 0 Then
                recordOperator.InsertRecordOfOperator()
                message = "El operador fue agregado correctamente"
            Else
                recordOperator.UpdateRecordOfOperator()
                message = "El operador fue actualizado correctamente"
            End If
            MessageBox.Show(message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            InitializationOfFields()
        Else
            MsgBox("Todo los campos son obligatorios.")
        End If
    End Sub
End Class