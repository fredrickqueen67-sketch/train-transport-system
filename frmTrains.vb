Public Class frmTrains
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtTrainID.TextChanged

    End Sub

    Private Sub frmTrains_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvTrains.Columns.Add("TrainID", "Train ID")
        dgvTrains.Columns.Add("TrainName", "Train Name")
        dgvTrains.Columns.Add("Source", "Source")
        dgvTrains.Columns.Add("Destination", "Destination")
        dgvTrains.Columns.Add("Departure", "Departure Time")
        dgvTrains.Columns.Add("Arrival", "Arrival Time")
        dgvTrains.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTrains.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvTrains.SelectedRows.Count > 0 Then
            dgvTrains.Rows.Remove(dgvTrains.SelectedRows(0))
            MessageBox.Show("Train deleted successfully")
        Else
            MessageBox.Show("Please select a train to delete")
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        dgvTrains.Rows.Add(txtTrainID.Text, txtTrainName.Text, txtSource.Text, txtDestination.Text, txtDepartureTime.Text, txtArrivalTime.Text)
        txtTrainID.Clear()
        txtTrainName.Clear()
        txtSource.Clear()
        txtDestination.Clear()
        txtDepartureTime.Clear()
        txtArrivalTime.Clear()
        MessageBox.Show("Train added successfully")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtTrainID.Clear()
        txtTrainName.Clear()
        txtSource.Clear()
        txtDestination.Clear()
        txtDepartureTime.Clear()
        txtArrivalTime.Clear()
        txtTrainID.Focus()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If dgvTrains.SelectedRows.Count > 0 Then
            Dim row As DataGridViewRow = dgvTrains.SelectedRows(0)
            row.Cells(0).Value = txtTrainID.Text
            row.Cells(1).Value = txtTrainName.Text
            row.Cells(2).Value = txtSource.Text
            row.Cells(3).Value = txtDestination.Text
            row.Cells(4).Value = txtDepartureTime.Text
            row.Cells(5).Value = txtArrivalTime.Text
            MessageBox.Show("Train updated successfully")
        Else
            MessageBox.Show("Please select a train to update")
        End If
    End Sub
    Private Sub dgvTrains_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTrains.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvTrains.Rows(e.RowIndex)
            txtTrainID.Text = row.Cells(0).Value.ToString()
            txtTrainName.Text = row.Cells(1).Value.ToString()
            txtSource.Text = row.Cells(2).Value.ToString()
            txtDestination.Text = row.Cells(3).Value.ToString()
            txtDepartureTime.Text = row.Cells(4).Value.ToString()
            txtArrivalTime.Text = row.Cells(5).Value.ToString()
        End If
    End Sub
End Class