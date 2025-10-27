Imports ClosedXML.Excel

Public Class MD_MachinesData
    Dim Machines As New CL_Machines
    Dim MachineTypes As New CL_MachineTypes
    Dim MachineControlTypes As New CL_MachineControlTypes

    Private Sub MD_MachinesData_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializationOfFields()
    End Sub

    Private Sub InitializationOfFields()
        Dim ListOfMachineTypes As DataTable = MachineTypes.GetListOfMachineTypes()
        CB_MachineType.Items.Clear()
        For Each Item As Object In ListOfMachineTypes.Rows
            CB_MachineType.Items.Add(New With {Key .ID = Item(0), Key .Name = Item(1).ToString.Trim()})
        Next
        CB_MachineType.DisplayMember = "Name"

        Dim ListOfMachineControlTypes As DataTable = MachineControlTypes.GetListOfMachineControlTypes()
        CB_MachineControlType.Items.Clear()
        For Each Item As Object In ListOfMachineControlTypes.Rows
            CB_MachineControlType.Items.Add(New With {Key .ID = Item(0), Key .Name = Item(1).ToString.Trim()})
        Next
        CB_MachineControlType.DisplayMember = "Name"

        ResetFields()
        DisplayRecords()
    End Sub

    Private Sub ResetFields()
        TB_ID.Text = 0
        TB_MachineName.Text = ""
        CB_MachineType.SelectedItem = Nothing
        CB_MachineType.Text = "Elija un tipo de maquinaria"
        CB_MachineControlType.SelectedItem = Nothing
        CB_MachineControlType.Text = "Elija un tipo de control"
        CB_CounterX.Checked = False
    End Sub

    Private Sub DisplayRecords()
        DGV_DisplayData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        DGV_DisplayData.AutoResizeColumns()
        DGV_DisplayData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DGV_DisplayData.DataSource = Machines.GetListOfMachines()

        DGV_DisplayData.Columns(2).HeaderText = "ID"
        DGV_DisplayData.Columns(2).SortMode = DataGridViewColumnSortMode.NotSortable

        DGV_DisplayData.Columns(3).Visible = False
        DGV_DisplayData.Columns(6).Visible = False
        DGV_DisplayData.Columns(9).Visible = False
        DGV_DisplayData.Columns(10).Visible = False
        DGV_DisplayData.Columns(11).Visible = False

        DGV_DisplayData.Columns(3).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(4).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(4).HeaderText = "Nombre"
        DGV_DisplayData.Columns(5).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(5).HeaderText = "Tipo de maquinaria"
        DGV_DisplayData.Columns(6).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(7).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(7).HeaderText = "Tipo de contador"
        DGV_DisplayData.Columns(8).SortMode = DataGridViewColumnSortMode.NotSortable
        Dim valueCounter As DataGridViewColumn = DGV_DisplayData.Columns(8)
        If valueCounter IsNot Nothing AndAlso TypeOf valueCounter Is DataGridViewTextBoxColumn Then
            ' Establecer el formato de número con dos decimales
            valueCounter.DefaultCellStyle.Format = "N2"
        End If
        DGV_DisplayData.Columns(8).HeaderText = "Valor del Contador"
        DGV_DisplayData.Columns(9).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(10).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(11).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(12).SortMode = DataGridViewColumnSortMode.NotSortable
        DGV_DisplayData.Columns(12).HeaderText = "¿Cuenta con contador?"

        DGV_DisplayData.Columns(2).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        DGV_DisplayData.Columns(4).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DGV_DisplayData.Columns(5).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DGV_DisplayData.Columns(7).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DGV_DisplayData.Columns(8).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DGV_DisplayData.Columns(12).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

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
            Dim itemMachineType As New With {Key .ID = selectedRow.Cells(3).Value, Key .Name = selectedRow.Cells(5).Value.ToString.Trim()}
            Dim itemMachineControlType As New With {Key .ID = selectedRow.Cells(6).Value, Key .Name = selectedRow.Cells(7).Value.ToString.Trim()}
            TB_ID.Text = selectedRow.Cells(2).Value.ToString()?.Trim()
            TB_MachineName.Text = selectedRow.Cells(4).Value.ToString()?.Trim()
            CB_MachineType.SelectedItem = itemMachineType
            CB_MachineControlType.SelectedItem = itemMachineControlType
            NUD_CurrentContador.Value = selectedRow.Cells(8).Value
            If selectedRow.Cells(12).Value.Equals("X") Then
                CB_CounterX.Checked = True
            Else
                CB_CounterX.Checked = False
            End If

        ElseIf colName = "CBI_Delete" Then
            Dim result As DialogResult = MessageBox.Show("¿Desea eliminar esta maquinaria?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Machines.DeleteRecordOfMachine(selectedRow.Cells(2).Value)
                MessageBox.Show("La maquinaria fue eliminado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                InitializationOfFields()
            End If
        End If
    End Sub

    Private Sub BT_Save_Click(sender As Object, e As EventArgs) Handles BT_Save.Click
        If TB_MachineName.Text <> "" And CB_MachineControlType.SelectedIndex <> -1 And CB_MachineType.SelectedIndex <> -1 Then
            Dim message As String
            Dim id As Integer = CInt(TB_ID.Text.ToString())
            Dim recordMachine As New CL_Machines(TB_ID.Text, TB_MachineName.Text, CB_MachineType.SelectedItem.ID, CB_MachineControlType.SelectedItem.ID, NUD_CurrentContador.Value, CB_CounterX.Checked, Num_METAX.Value)
            If id = 0 Then
                recordMachine.InsertRecordOfMachine()
                message = "La maquinaria fue agregada correctamente"
            Else
                recordMachine.UpdateRecordOfMachine()
                message = "La maquinaria fue actualizada correctamente"
            End If
            MessageBox.Show(message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            InitializationOfFields()
        Else
            MsgBox("Los campos nombre, tipo de maquinaria y tipo de control son obligatorios.")
        End If
    End Sub

    Private Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click
        If DGV_DisplayData Is Nothing OrElse DGV_DisplayData.Rows.Count = 0 Then
            MessageBox.Show("No hay datos para exportar.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Title = "Exportar a Excel"
            sfd.Filter = "Archivo de Excel (*.xlsx)|*.xlsx"
            sfd.FileName = "MD_Machines_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".xlsx"

            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    ExportDataGridViewToXlsx(DGV_DisplayData, sfd.FileName)
                    MessageBox.Show("Exportación completada.", "Excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Ocurrió un error al exportar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    Private Sub ExportDataGridViewToXlsx(dgv As DataGridView, filePath As String)
        Using wb As New ClosedXML.Excel.XLWorkbook()
            Dim ws = wb.Worksheets.Add("MD_Machines")

            ' ===== 1) ENCABEZADOS =====
            Dim colIndex As Integer = 1
            For Each col As DataGridViewColumn In dgv.Columns
                ' Ignorar columnas invisibles o de imagen
                If col.Visible AndAlso Not TypeOf col Is DataGridViewImageColumn Then
                    ws.Cell(1, colIndex).Value = If(String.IsNullOrWhiteSpace(col.HeaderText), col.Name, col.HeaderText)
                    colIndex += 1
                End If
            Next

            ' ===== 2) FILAS =====
            Dim rowIndex As Integer = 2
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow Then
                    colIndex = 1
                    For Each col As DataGridViewColumn In dgv.Columns
                        ' Ignorar columnas invisibles o de imagen
                        If col.Visible AndAlso Not TypeOf col Is DataGridViewImageColumn Then
                            Dim val = row.Cells(col.Index).Value
                            If val Is Nothing Then
                                ws.Cell(rowIndex, colIndex).Value = ""
                            ElseIf TypeOf val Is Decimal OrElse TypeOf val Is Double OrElse TypeOf val Is Single Then
                                ws.Cell(rowIndex, colIndex).Value = Convert.ToDouble(val)
                                ws.Cell(rowIndex, colIndex).Style.NumberFormat.Format = "0.00"
                            Else
                                ws.Cell(rowIndex, colIndex).Value = val.ToString()
                            End If
                            colIndex += 1
                        End If
                    Next
                    rowIndex += 1
                End If
            Next

            ' ===== 3) ESTILOS =====
            Dim lastCol As Integer = GetVisibleNonImageColumnCount(dgv)
            If lastCol > 0 Then
                Dim headerRange = ws.Range(1, 1, 1, lastCol)
                headerRange.Style.Font.Bold = True
                headerRange.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#f0f0f0")
                headerRange.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center
                ws.Columns(1, lastCol).AdjustToContents()
            End If

            ' ===== 4) TABLA Y GUARDADO =====
            If lastCol > 0 AndAlso dgv.Rows.Count > 0 Then
                Dim lastRow As Integer = dgv.Rows.Cast(Of DataGridViewRow)().Count(Function(r) Not r.IsNewRow) + 1
                ws.Range(1, 1, lastRow, lastCol).CreateTable("MD_Machines_Table")
            End If

            wb.SaveAs(filePath)
        End Using
    End Sub

    Private Function GetVisibleNonImageColumnCount(dgv As DataGridView) As Integer
        Return dgv.Columns.Cast(Of DataGridViewColumn)().Count(Function(c) c.Visible AndAlso Not TypeOf c Is DataGridViewImageColumn)
    End Function

End Class