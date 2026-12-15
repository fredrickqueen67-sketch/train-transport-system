Public Class frmSchedule
    Private dgv As New DataGridView()
    Private txtTrain As New TextBox()
    Private txtFrom As New TextBox()
    Private txtTo As New TextBox()
    Private dtpDate As New DateTimePicker()
    Private txtDepart As New TextBox()
    Private txtArrive As New TextBox()

    Private Sub frmSchedule_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Train Schedule Management"
        Me.Width = 900
        Me.Height = 550

        AddLabel("Train No:", 20, 20)
        Place(txtTrain, 110, 20)
        AddLabel("From:", 20, 55)
        Place(txtFrom, 110, 55)
        AddLabel("To:", 20, 90)
        Place(txtTo, 110, 90)
        AddLabel("Date:", 330, 20)
        Place(dtpDate, 400, 20)
        dtpDate.Format = DateTimePickerFormat.Short
        AddLabel("Departure:", 330, 55)
        Place(txtDepart, 400, 55)
        AddLabel("Arrival:", 330, 90)
        Place(txtArrive, 400, 90)

        AddButton("Add Schedule", 620, 20, AddressOf AddSchedule)
        AddButton("Delete Selected", 620, 60, AddressOf DeleteSchedule)
        AddButton("Clear", 620, 100, AddressOf ClearFields)

        dgv.Location = New Point(20, 140)
        dgv.Size = New Size(840, 340)
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.AllowUserToAddRows = False
        dgv.ReadOnly = True
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.Columns.Add("Train", "Train No")
        dgv.Columns.Add("From", "From")
        dgv.Columns.Add("To", "To")
        dgv.Columns.Add("Date", "Date")
        dgv.Columns.Add("Depart", "Departure")
        dgv.Columns.Add("Arrive", "Arrival")
        Me.Controls.Add(dgv)

        dgv.Rows.Add("SGR-01", "Nairobi", "Mombasa", Date.Today.ToShortDateString(), "08:00", "13:00")
        dgv.Rows.Add("SGR-02", "Mombasa", "Nairobi", Date.Today.ToShortDateString(), "15:00", "20:00")
        dgv.Rows.Add("KRC-03", "Nairobi", "Kisumu", Date.Today.ToShortDateString(), "18:30", "06:00")
    End Sub

    Private Sub AddLabel(text As String, x As Integer, y As Integer)
        Dim lbl As New Label()
        lbl.Text = text
        lbl.Location = New Point(x, y + 3)
        lbl.AutoSize = True
        Me.Controls.Add(lbl)
    End Sub

    Private Sub Place(ctrl As Control, x As Integer, y As Integer)
        ctrl.Location = New Point(x, y)
        ctrl.Width = 180
        Me.Controls.Add(ctrl)
    End Sub

    Private Sub AddButton(text As String, x As Integer, y As Integer, handler As EventHandler)
        Dim btn As New Button()
        btn.Text = text
        btn.Location = New Point(x, y)
        btn.Size = New Size(150, 32)
        AddHandler btn.Click, handler
        Me.Controls.Add(btn)
    End Sub

    Private Sub AddSchedule(sender As Object, e As EventArgs)
        If txtTrain.Text = "" Or txtFrom.Text = "" Or txtTo.Text = "" Or txtDepart.Text = "" Or txtArrive.Text = "" Then
            MessageBox.Show("Fill in all fields.")
            Return
        End If
        dgv.Rows.Add(txtTrain.Text, txtFrom.Text, txtTo.Text,
                     dtpDate.Value.ToShortDateString(), txtDepart.Text, txtArrive.Text)
        ClearFields(sender, e)
    End Sub

    Private Sub DeleteSchedule(sender As Object, e As EventArgs)
        If dgv.SelectedRows.Count > 0 Then
            dgv.Rows.Remove(dgv.SelectedRows(0))
        Else
            MessageBox.Show("Select a schedule first.")
        End If
    End Sub

    Private Sub ClearFields(sender As Object, e As EventArgs)
        txtTrain.Clear()
        txtFrom.Clear()
        txtTo.Clear()
        txtDepart.Clear()
        txtArrive.Clear()
    End Sub
End Class