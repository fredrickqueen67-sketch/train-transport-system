<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtPassengerName = New TextBox()
        cmbOrigin = New ComboBox()
        cmbDestination = New ComboBox()
        numTickets = New NumericUpDown()
        lblTotalFare = New Label()
        btnCalculate = New Button()
        btnBook = New Button()
        btnClear = New Button()
        dgvBookings = New DataGridView()
        cmbClass = New ComboBox()
        CType(numTickets, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvBookings, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtPassengerName
        ' 
        txtPassengerName.Location = New Point(12, 12)
        txtPassengerName.Name = "txtPassengerName"
        txtPassengerName.Size = New Size(188, 23)
        txtPassengerName.TabIndex = 0
        txtPassengerName.Text = "Input passenger's full name"
        ' 
        ' cmbOrigin
        ' 
        cmbOrigin.FormattingEnabled = True
        cmbOrigin.Location = New Point(-2, 51)
        cmbOrigin.Name = "cmbOrigin"
        cmbOrigin.Size = New Size(227, 23)
        cmbOrigin.TabIndex = 1
        cmbOrigin.Text = vbLf & vbTab & "Select departure station" & vbLf
        ' 
        ' cmbDestination
        ' 
        cmbDestination.FormattingEnabled = True
        cmbDestination.Location = New Point(12, 125)
        cmbDestination.Name = "cmbDestination"
        cmbDestination.Size = New Size(188, 23)
        cmbDestination.TabIndex = 2
        cmbDestination.Text = vbLf & vbTab & "Select arrival station" & vbLf
        ' 
        ' numTickets
        ' 
        numTickets.Location = New Point(33, 195)
        numTickets.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        numTickets.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numTickets.Name = "numTickets"
        numTickets.Size = New Size(120, 23)
        numTickets.TabIndex = 3
        numTickets.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' lblTotalFare
        ' 
        lblTotalFare.AutoSize = True
        lblTotalFare.Location = New Point(606, 197)
        lblTotalFare.Name = "lblTotalFare"
        lblTotalFare.Size = New Size(154, 15)
        lblTotalFare.TabIndex = 4
        lblTotalFare.Text = "(Set Text = Total Fare: KES 0)"
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Location = New Point(457, 125)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(75, 23)
        btnCalculate.TabIndex = 5
        btnCalculate.Text = "Calculate Fare"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' btnBook
        ' 
        btnBook.Location = New Point(448, 74)
        btnBook.Name = "btnBook"
        btnBook.Size = New Size(75, 23)
        btnBook.TabIndex = 6
        btnBook.Text = " Book Ticket"
        btnBook.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(420, 16)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 23)
        btnClear.TabIndex = 7
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' dgvBookings
        ' 
        dgvBookings.AccessibleName = vbLf & "Displays booked tickets in a table" & vbLf
        dgvBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBookings.Location = New Point(283, 168)
        dgvBookings.Name = "dgvBookings"
        dgvBookings.Size = New Size(240, 150)
        dgvBookings.TabIndex = 8
        ' 
        ' cmbClass
        ' 
        cmbClass.FormattingEnabled = True
        cmbClass.Location = New Point(30, 159)
        cmbClass.Name = "cmbClass"
        cmbClass.Size = New Size(121, 23)
        cmbClass.TabIndex = 9
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(854, 383)
        Controls.Add(cmbClass)
        Controls.Add(dgvBookings)
        Controls.Add(btnClear)
        Controls.Add(btnBook)
        Controls.Add(btnCalculate)
        Controls.Add(lblTotalFare)
        Controls.Add(numTickets)
        Controls.Add(cmbDestination)
        Controls.Add(cmbOrigin)
        Controls.Add(txtPassengerName)
        Name = "Form1"
        Text = "Form1"
        CType(numTickets, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvBookings, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtPassengerName As TextBox
    Friend WithEvents cmbOrigin As ComboBox
    Friend WithEvents cmbDestination As ComboBox
    Friend WithEvents numTickets As NumericUpDown
    Friend WithEvents lblTotalFare As Label
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnBook As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvBookings As DataGridView
    Friend WithEvents cmbClass As ComboBox

End Class
