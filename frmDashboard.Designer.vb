<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
        Label1 = New Label()
        btnTrains = New Button()
        btnSchedule = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(131, 15)
        Label1.TabIndex = 0
        Label1.Text = "Welcome to Dashboard"
        ' 
        ' btnTrains
        ' 
        btnTrains.Location = New Point(0, 26)
        btnTrains.Name = "btnTrains"
        btnTrains.Size = New Size(75, 23)
        btnTrains.TabIndex = 3
        btnTrains.Text = "Trains"
        btnTrains.UseVisualStyleBackColor = True
        ' 
        ' btnSchedule
        ' 
        btnSchedule.Location = New Point(1, 67)
        btnSchedule.Name = "btnSchedule"
        btnSchedule.Size = New Size(75, 23)
        btnSchedule.TabIndex = 4
        btnSchedule.Text = "Schedule"
        btnSchedule.TextAlign = ContentAlignment.MiddleLeft
        btnSchedule.UseVisualStyleBackColor = True
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnSchedule)
        Controls.Add(btnTrains)
        Controls.Add(Label1)
        Name = "frmDashboard"
        Text = "Dashboard"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnTrains As Button
    Friend WithEvents btnSchedule As Button
End Class
