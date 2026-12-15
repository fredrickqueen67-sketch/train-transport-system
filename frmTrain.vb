Public Class frmTrain

    Private Sub frmTrain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboTrainType.Items.AddRange(New String() {"Passenger", "Freight", "Express"})
        cboStatus.Items.AddRange(New String() {"Active", "Inactive", "Maintenance"})
        dgvTrains.Columns.Add("TrainID", "Train ID")
        dgvTrains.Columns.Add("TrainName", "Train Name")
        dgvTrains.Columns.Add("TrainType", "Train Type")
        dgvTrains.Columns.Add("Capacity", "Capacity")
        dgvTrains.Columns.Add("Status", "Status")
        dgvTrains.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTrains.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtTrainID.Text = "" Or txtTrainName.Text = "" Or cboTrainType.Text = "" Or txtCapacity.Text = "" Or cboStatus.Text = "" Then
            MessageBox.Show("Fill in all fields.")
            Return
        End If
        dgvTrains.Rows.Add(txtTrainID.Text, txtTrainName.Text, cboTrainType.Text, txtCapacity.Text, cboStatus.Text)
        ClearFields()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If dgvTrains.SelectedRows.Count = 0 Then
            MessageBox.Show("Select a train first.")
            Return
        End If
        Dim r = dgvTrains.SelectedRows(0)
        r.Cells(0).Value = txtTrainID.Text
        r.Cells(1).Value = txtTrainName.Text
        r.Cells(2).Value = cboTrainType.Text
        r.Cells(3).Value = txtCapacity.Text
        r.Cells(4).Value = cboStatus.Text
        ClearFields()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvTrains.SelectedRows.Count > 0 Then
            dgvTrains.Rows.Remove(dgvTrains.SelectedRows(0))
            ClearFields()
        Else
            MessageBox.Show("Select a train first.")
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub dgvTrains_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTrains.CellClick
        If e.RowIndex >= 0 Then
            Dim r = dgvTrains.Rows(e.RowIndex)
            txtTrainID.Text = r.Cells(0).Value.ToString()
            txtTrainName.Text = r.Cells(1).Value.ToString()
            cboTrainType.Text = r.Cells(2).Value.ToString()
            txtCapacity.Text = r.Cells(3).Value.ToString()
            cboStatus.Text = r.Cells(4).Value.ToString()
        End If
    End Sub

    Private Sub ClearFields()
        txtTrainID.Clear()
        txtTrainName.Clear()
        cboTrainType.SelectedIndex = -1
        txtCapacity.Clear()
        cboStatus.SelectedIndex = -1
        txtTrainID.Focus()
    End Sub

End Class