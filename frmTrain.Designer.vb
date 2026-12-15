<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrain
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
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        txtTrainID = New TextBox()
        txtTrainName = New TextBox()
        cboTrainType = New ComboBox()
        txtCapacity = New TextBox()
        cboStatus = New ComboBox()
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
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(107, 15)
        Label1.TabIndex = 0
        Label1.Text = "Train Management"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(0, 47)
        Label2.Name = "Label2"
        Label2.Size = New Size(47, 15)
        Label2.TabIndex = 1
        Label2.Text = "Train ID"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(0, 84)
        Label3.Name = "Label3"
        Label3.Size = New Size(68, 15)
        Label3.TabIndex = 2
        Label3.Text = "Train Name"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(0, 113)
        Label4.Name = "Label4"
        Label4.Size = New Size(61, 15)
        Label4.TabIndex = 3
        Label4.Text = "Train Type"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(0, 151)
        Label5.Name = "Label5"
        Label5.Size = New Size(53, 15)
        Label5.TabIndex = 4
        Label5.Text = "Capacity"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(1, 183)
        Label6.Name = "Label6"
        Label6.Size = New Size(39, 15)
        Label6.TabIndex = 5
        Label6.Text = "Status"
        ' 
        ' txtTrainID
        ' 
        txtTrainID.Location = New Point(118, 38)
        txtTrainID.Name = "txtTrainID"
        txtTrainID.Size = New Size(100, 23)
        txtTrainID.TabIndex = 6
        ' 
        ' txtTrainName
        ' 
        txtTrainName.Location = New Point(119, 76)
        txtTrainName.Name = "txtTrainName"
        txtTrainName.Size = New Size(100, 23)
        txtTrainName.TabIndex = 7
        ' 
        ' cboTrainType
        ' 
        cboTrainType.FormattingEnabled = True
        cboTrainType.Location = New Point(120, 111)
        cboTrainType.Name = "cboTrainType"
        cboTrainType.Size = New Size(121, 23)
        cboTrainType.TabIndex = 8
        ' 
        ' txtCapacity
        ' 
        txtCapacity.Location = New Point(117, 148)
        txtCapacity.Name = "txtCapacity"
        txtCapacity.Size = New Size(100, 23)
        txtCapacity.TabIndex = 9
        ' 
        ' cboStatus
        ' 
        cboStatus.FormattingEnabled = True
        cboStatus.Location = New Point(118, 179)
        cboStatus.Name = "cboStatus"
        cboStatus.Size = New Size(121, 23)
        cboStatus.TabIndex = 10
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(15, 232)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(75, 23)
        btnAdd.TabIndex = 11
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(119, 231)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(75, 23)
        btnUpdate.TabIndex = 12
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(229, 230)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(75, 23)
        btnDelete.TabIndex = 13
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(342, 230)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 23)
        btnClear.TabIndex = 14
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' dgvTrains
        ' 
        dgvTrains.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTrains.Location = New Point(12, 268)
        dgvTrains.Name = "dgvTrains"
        dgvTrains.Size = New Size(720, 170)
        dgvTrains.TabIndex = 15
        ' 
        ' frmTrain
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(dgvTrains)
        Controls.Add(btnClear)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(cboStatus)
        Controls.Add(txtCapacity)
        Controls.Add(cboTrainType)
        Controls.Add(txtTrainName)
        Controls.Add(txtTrainID)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmTrain"
        Text = "Train Management"
        CType(dgvTrains, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtTrainID As TextBox
    Friend WithEvents txtTrainName As TextBox
    Friend WithEvents cboTrainType As ComboBox
    Friend WithEvents txtCapacity As TextBox
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvTrains As DataGridView
End Class
