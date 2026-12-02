<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Me.btnCustomer = New System.Windows.Forms.Button()
        Me.btnPilot = New System.Windows.Forms.Button()
        Me.btnAttendant = New System.Windows.Forms.Button()
        Me.btnAdministration = New System.Windows.Forms.Button()
        Me.btnStatistics = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnCustomer
        '
        Me.btnCustomer.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCustomer.Location = New System.Drawing.Point(63, 131)
        Me.btnCustomer.Name = "btnCustomer"
        Me.btnCustomer.Size = New System.Drawing.Size(110, 56)
        Me.btnCustomer.TabIndex = 0
        Me.btnCustomer.Text = "Customer"
        Me.btnCustomer.UseVisualStyleBackColor = True
        '
        'btnPilot
        '
        Me.btnPilot.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPilot.Location = New System.Drawing.Point(246, 131)
        Me.btnPilot.Name = "btnPilot"
        Me.btnPilot.Size = New System.Drawing.Size(110, 56)
        Me.btnPilot.TabIndex = 1
        Me.btnPilot.Text = "Pilot"
        Me.btnPilot.UseVisualStyleBackColor = True
        '
        'btnAttendant
        '
        Me.btnAttendant.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAttendant.Location = New System.Drawing.Point(63, 213)
        Me.btnAttendant.Name = "btnAttendant"
        Me.btnAttendant.Size = New System.Drawing.Size(110, 56)
        Me.btnAttendant.TabIndex = 2
        Me.btnAttendant.Text = "Attendant"
        Me.btnAttendant.UseVisualStyleBackColor = True
        '
        'btnAdministration
        '
        Me.btnAdministration.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!)
        Me.btnAdministration.Location = New System.Drawing.Point(246, 213)
        Me.btnAdministration.Name = "btnAdministration"
        Me.btnAdministration.Size = New System.Drawing.Size(110, 56)
        Me.btnAdministration.TabIndex = 3
        Me.btnAdministration.Text = "Administration"
        Me.btnAdministration.UseVisualStyleBackColor = True
        '
        'btnStatistics
        '
        Me.btnStatistics.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!)
        Me.btnStatistics.Location = New System.Drawing.Point(63, 295)
        Me.btnStatistics.Name = "btnStatistics"
        Me.btnStatistics.Size = New System.Drawing.Size(110, 56)
        Me.btnStatistics.TabIndex = 4
        Me.btnStatistics.Text = "Statistics"
        Me.btnStatistics.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(59, 86)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(154, 22)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Select User Type:"
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!)
        Me.btnExit.Location = New System.Drawing.Point(246, 295)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(110, 56)
        Me.btnExit.TabIndex = 6
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(509, 408)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnStatistics)
        Me.Controls.Add(Me.btnAdministration)
        Me.Controls.Add(Me.btnAttendant)
        Me.Controls.Add(Me.btnPilot)
        Me.Controls.Add(Me.btnCustomer)
        Me.Name = "frmMain"
        Me.Text = "frmMain"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnCustomer As Button
    Friend WithEvents btnPilot As Button
    Friend WithEvents btnAttendant As Button
    Friend WithEvents btnAdministration As Button
    Friend WithEvents btnStatistics As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents btnExit As Button
End Class
