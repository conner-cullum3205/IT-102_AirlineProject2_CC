<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOverallStatistics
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
        Me.lblTotalNumCustomers = New System.Windows.Forms.Label()
        Me.lblTotalFlightsTaken = New System.Windows.Forms.Label()
        Me.lblCustomerAverageMiles = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lstPilotStats = New System.Windows.Forms.ListBox()
        Me.lstAttendantStats = New System.Windows.Forms.ListBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblTotalNumCustomers
        '
        Me.lblTotalNumCustomers.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalNumCustomers.Location = New System.Drawing.Point(259, 32)
        Me.lblTotalNumCustomers.Name = "lblTotalNumCustomers"
        Me.lblTotalNumCustomers.Size = New System.Drawing.Size(91, 26)
        Me.lblTotalNumCustomers.TabIndex = 0
        '
        'lblTotalFlightsTaken
        '
        Me.lblTotalFlightsTaken.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalFlightsTaken.Location = New System.Drawing.Point(259, 72)
        Me.lblTotalFlightsTaken.Name = "lblTotalFlightsTaken"
        Me.lblTotalFlightsTaken.Size = New System.Drawing.Size(91, 26)
        Me.lblTotalFlightsTaken.TabIndex = 1
        '
        'lblCustomerAverageMiles
        '
        Me.lblCustomerAverageMiles.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblCustomerAverageMiles.Location = New System.Drawing.Point(259, 112)
        Me.lblCustomerAverageMiles.Name = "lblCustomerAverageMiles"
        Me.lblCustomerAverageMiles.Size = New System.Drawing.Size(91, 26)
        Me.lblCustomerAverageMiles.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(71, 33)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(173, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Total Number of Customers:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(15, 73)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(229, 16)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Total Flights Taken By All Customers:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(5, 113)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(239, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Average Miles Flown By All Customers:"
        '
        'lstPilotStats
        '
        Me.lstPilotStats.FormattingEnabled = True
        Me.lstPilotStats.ItemHeight = 16
        Me.lstPilotStats.Location = New System.Drawing.Point(67, 163)
        Me.lstPilotStats.Name = "lstPilotStats"
        Me.lstPilotStats.Size = New System.Drawing.Size(283, 100)
        Me.lstPilotStats.TabIndex = 6
        '
        'lstAttendantStats
        '
        Me.lstAttendantStats.FormattingEnabled = True
        Me.lstAttendantStats.ItemHeight = 16
        Me.lstAttendantStats.Location = New System.Drawing.Point(67, 288)
        Me.lstAttendantStats.Name = "lstAttendantStats"
        Me.lstAttendantStats.Size = New System.Drawing.Size(283, 100)
        Me.lstAttendantStats.TabIndex = 7
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(386, 332)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(111, 56)
        Me.btnExit.TabIndex = 8
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmOverallStatistics
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(544, 428)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.lstAttendantStats)
        Me.Controls.Add(Me.lstPilotStats)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblCustomerAverageMiles)
        Me.Controls.Add(Me.lblTotalFlightsTaken)
        Me.Controls.Add(Me.lblTotalNumCustomers)
        Me.Name = "frmOverallStatistics"
        Me.Text = "frmOverallStatistics"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTotalNumCustomers As Label
    Friend WithEvents lblTotalFlightsTaken As Label
    Friend WithEvents lblCustomerAverageMiles As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lstPilotStats As ListBox
    Friend WithEvents lstAttendantStats As ListBox
    Friend WithEvents btnExit As Button
End Class
