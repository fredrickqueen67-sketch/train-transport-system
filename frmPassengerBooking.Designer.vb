<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPassengerBooking
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblHeading = New Label()
        lblSubtitle = New Label()
        grpPassenger = New GroupBox()
        txtFullName = New TextBox()
        txtIDNumber = New TextBox()
        txtPhone = New TextBox()
        txtEmail = New TextBox()
        cmbGender = New ComboBox()
        grpPassenger.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblHeading
        ' 
        lblHeading.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblHeading.Location = New Point(43, 9)
        lblHeading.Name = "lblHeading"
        lblHeading.Size = New Size(980, 55)
        lblHeading.TabIndex = 0
        lblHeading.Text = "TRAIN PASSENGER REGISTRATION & BOOKING"
        lblHeading.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSubtitle.Location = New Point(43, 64)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(980, 30)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Passenger Information and Journey Reservations"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' grpPassenger
        ' 
        grpPassenger.Controls.Add(cmbGender)
        grpPassenger.Controls.Add(txtEmail)
        grpPassenger.Controls.Add(txtPhone)
        grpPassenger.Controls.Add(txtIDNumber)
        grpPassenger.Controls.Add(txtFullName)
        grpPassenger.Location = New Point(35, 105)
        grpPassenger.Name = "grpPassenger"
        grpPassenger.Size = New Size(960, 230)
        grpPassenger.TabIndex = 2
        grpPassenger.TabStop = False
        grpPassenger.Text = "PASSENGER INFORMATION"
        ' 
        ' txtFullName
        ' 
        txtFullName.Location = New Point(48, 28)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(125, 27)
        txtFullName.TabIndex = 0
        txtFullName.Text = "Full Name"
        ' 
        ' txtIDNumber
        ' 
        txtIDNumber.Location = New Point(48, 72)
        txtIDNumber.Name = "txtIDNumber"
        txtIDNumber.Size = New Size(156, 27)
        txtIDNumber.TabIndex = 1
        txtIDNumber.Text = "ID/Passport Number"
        ' 
        ' txtPhone
        ' 
        txtPhone.Location = New Point(275, 26)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(125, 27)
        txtPhone.TabIndex = 2
        txtPhone.Text = "Phone Number"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(275, 72)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(125, 27)
        txtEmail.TabIndex = 3
        txtEmail.Text = "Email Address"
        ' 
        ' cmbGender
        ' 
        cmbGender.BackColor = Color.White
        cmbGender.DropDownStyle = ComboBoxStyle.DropDownList
        cmbGender.ForeColor = Color.Black
        cmbGender.FormattingEnabled = True
        cmbGender.Items.AddRange(New Object() {"Female", "Male", "Other"})
        cmbGender.Location = New Point(48, 124)
        cmbGender.Name = "cmbGender"
        cmbGender.Size = New Size(125, 28)
        cmbGender.TabIndex = 4
        ' 
        ' frmPassengerBooking
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1032, 703)
        Controls.Add(grpPassenger)
        Controls.Add(lblSubtitle)
        Controls.Add(lblHeading)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmPassengerBooking"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Passenger Registration & Booking"
        grpPassenger.ResumeLayout(False)
        grpPassenger.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblHeading As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents grpPassenger As GroupBox
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtIDNumber As TextBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents cmbGender As ComboBox
End Class
