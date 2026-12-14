<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrains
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
        Label2 = New Label()
        txtTrainID = New TextBox()
        Label3 = New Label()
        txtTrainName = New TextBox()
        Label4 = New Label()
        txtSource = New TextBox()
        Label5 = New Label()
        txtDestination = New TextBox()
        Label6 = New Label()
        txtDepartureTime = New TextBox()
        Label7 = New Label()
        txtArrivalTime = New TextBox()
        btnAdd = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnClear = New Button()
        dgvTrains = New DataGridView()
        CType(dgvTrains, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(350, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(197, 30)
        Label1.TabIndex = 0
        Label1.Text = "Train Management"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(21, 48)
        Label2.Name = "Label2"
        Label2.Size = New Size(47, 15)
        Label2.TabIndex = 1
        Label2.Text = "Train ID"
        ' 
        ' txtTrainID
        ' 
        txtTrainID.Location = New Point(114, 44)
        txtTrainID.Name = "txtTrainID"
        txtTrainID.Size = New Size(100, 23)
        txtTrainID.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(20, 83)
        Label3.Name = "Label3"
        Label3.Size = New Size(68, 15)
        Label3.TabIndex = 3
        Label3.Text = "Train Name"
        ' 
        ' txtTrainName
        ' 
        txtTrainName.Location = New Point(114, 80)
        txtTrainName.Name = "txtTrainName"
        txtTrainName.Size = New Size(100, 23)
        txtTrainName.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(25, 118)
        Label4.Name = "Label4"
        Label4.Size = New Size(43, 15)
        Label4.TabIndex = 5
        Label4.Text = "Source"
        ' 
        ' txtSource
        ' 
        txtSource.Location = New Point(113, 118)
        txtSource.Name = "txtSource"
        txtSource.Size = New Size(100, 23)
        txtSource.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(23, 153)
        Label5.Name = "Label5"
        Label5.Size = New Size(67, 15)
        Label5.TabIndex = 7
        Label5.Text = "Destination"
        ' 
        ' txtDestination
        ' 
        txtDestination.Location = New Point(115, 153)
        txtDestination.Name = "txtDestination"
        txtDestination.Size = New Size(100, 23)
        txtDestination.TabIndex = 8
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(25, 195)
        Label6.Name = "Label6"
        Label6.Size = New Size(89, 15)
        Label6.TabIndex = 9
        Label6.Text = "Departure Time"
        ' 
        ' txtDepartureTime
        ' 
        txtDepartureTime.Location = New Point(116, 192)
        txtDepartureTime.Name = "txtDepartureTime"
        txtDepartureTime.Size = New Size(100, 23)
        txtDepartureTime.TabIndex = 10
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(30, 233)
        Label7.Name = "Label7"
        Label7.Size = New Size(71, 15)
        Label7.TabIndex = 11
        Label7.Text = "Arrival Time"
        ' 
        ' txtArrivalTime
        ' 
        txtArrivalTime.Location = New Point(118, 230)
        txtArrivalTime.Name = "txtArrivalTime"
        txtArrivalTime.Size = New Size(100, 23)
        txtArrivalTime.TabIndex = 12
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(23, 273)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(75, 23)
        btnAdd.TabIndex = 13
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(132, 272)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(75, 23)
        btnUpdate.TabIndex = 14
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(243, 273)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(75, 23)
        btnDelete.TabIndex = 15
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(349, 273)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 23)
        btnClear.TabIndex = 16
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' dgvTrains
        ' 
        dgvTrains.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTrains.Location = New Point(30, 380)
        dgvTrains.Name = "dgvTrains"
        dgvTrains.Size = New Size(850, 220)
        dgvTrains.TabIndex = 17
        ' 
        ' frmTrains
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(934, 661)
        Controls.Add(dgvTrains)
        Controls.Add(btnClear)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(txtArrivalTime)
        Controls.Add(Label7)
        Controls.Add(txtDepartureTime)
        Controls.Add(Label6)
        Controls.Add(txtDestination)
        Controls.Add(Label5)
        Controls.Add(txtSource)
        Controls.Add(Label4)
        Controls.Add(txtTrainName)
        Controls.Add(Label3)
        Controls.Add(txtTrainID)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmTrains"
        Text = "frmTrains"
        CType(dgvTrains, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtTrainID As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTrainName As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSource As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtDestination As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtDepartureTime As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtArrivalTime As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvTrains As DataGridView
End Class
