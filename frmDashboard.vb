Public Class frmDashboard
    Private Sub btnTrains_Click(sender As Object, e As EventArgs) Handles btnTrains.Click
        frmTrain.Show()
        Me.Hide()
    End Sub

    Private Sub btnSchedule_Click(sender As Object, e As EventArgs) Handles btnSchedule.Click
        frmSchedule.Show()
        Me.Hide()
    End Sub
End Class