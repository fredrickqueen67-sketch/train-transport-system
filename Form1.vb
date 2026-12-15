Public Class Form1

    ' Run when the form first loads
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Populate Station Dropdowns (Example routes)
        Dim stations() As String = {"Nairobi Terminus", "Mombasa Terminus", "Voi", "Mtito Andei", "Mariakani"}
        cmbOrigin.Items.AddRange(stations)
        cmbDestination.Items.AddRange(stations)

        ' Populate Ticket Classes
        cmbClass.Items.Add("Economy")
        cmbClass.Items.Add("First Class")

        ' Set default selections
        cmbOrigin.SelectedIndex = 0
        cmbDestination.SelectedIndex = 1
        cmbClass.SelectedIndex = 0
        numTickets.Minimum = 1
        numTickets.Value = 1

        ' Setup DataGridView columns for bookings
        dgvBookings.ColumnCount = 6
        dgvBookings.Columns(0).Name = "Ticket ID"
        dgvBookings.Columns(1).Name = "Passenger"
        dgvBookings.Columns(2).Name = "Route"
        dgvBookings.Columns(3).Name = "Class"
        dgvBookings.Columns(4).Name = "Tickets"
        dgvBookings.Columns(5).Name = "Total Fare"
        dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    ' Function to compute ticket fare
    Private Function CalculateTotalFare() As Decimal
        ' Prevent selecting the same station
        If cmbOrigin.Text = cmbDestination.Text Then
            Return 0
        End If

        ' Base fare calculation based on station distance
        Dim baseFare As Decimal = Math.Abs(cmbOrigin.SelectedIndex - cmbDestination.SelectedIndex) * 400D

        ' Apply class multiplier
        If cmbClass.Text = "First Class" Then
            baseFare *= 2.5D
        End If

        Return baseFare * numTickets.Value
    End Function

    ' Calculate Fare Button
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        If cmbOrigin.Text = cmbDestination.Text Then
            MessageBox.Show("Origin and Destination cannot be the same station.", "Invalid Route", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim total As Decimal = CalculateTotalFare()
        lblTotalFare.Text = "Total Fare: KES " & total.ToString("N2")
    End Sub

    ' Book Ticket Button
    Private Sub btnBook_Click(sender As Object, e As EventArgs) Handles btnBook.Click
        ' Validate inputs
        If String.IsNullOrWhiteSpace(txtPassengerName.Text) Then
            MessageBox.Show("Please enter the passenger's name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassengerName.Focus()
            Return
        End If

        If cmbOrigin.Text = cmbDestination.Text Then
            MessageBox.Show("Please choose different origin and destination stations.", "Invalid Route", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Calculate fare and generate random Ticket ID
        Dim total As Decimal = CalculateTotalFare()
        Dim rand As New Random()
        Dim ticketID As String = "TRN-" & rand.Next(10000, 99999).ToString()
        Dim route As String = cmbOrigin.Text & " to " & cmbDestination.Text

        ' Add record to DataGridView
        dgvBookings.Rows.Add(ticketID, txtPassengerName.Text.Trim(), route, cmbClass.Text, numTickets.Value, "KES " & total.ToString("N2"))

        ' Update label and notify user
        lblTotalFare.Text = "Total Fare: KES " & total.ToString("N2")
        MessageBox.Show("Ticket booked successfully! Ticket ID: " & ticketID, "Booking Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Reset passenger name for next booking
        txtPassengerName.Clear()
        txtPassengerName.Focus()
    End Sub

    ' Clear Button
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtPassengerName.Clear()
        cmbOrigin.SelectedIndex = 0
        cmbDestination.SelectedIndex = 1
        cmbClass.SelectedIndex = 0
        numTickets.Value = 1
        lblTotalFare.Text = "Total Fare: KES 0"
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbClass.SelectedIndexChanged

    End Sub
End Class
