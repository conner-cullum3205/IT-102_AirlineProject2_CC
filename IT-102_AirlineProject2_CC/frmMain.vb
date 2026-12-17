Public Class frmMain

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        OpenDatabaseConnection()

    End Sub

    Private Sub btnCustomer_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click
        Dim frmCustomerSelect As New frmCustomerSelect
        frmCustomerSelect.ShowDialog()

    End Sub

    Private Sub btnPilot_Click(sender As Object, e As EventArgs) Handles btnPilot.Click
        Dim frmPilotSelect As New frmPilotSelect
        frmPilotSelect.ShowDialog()

    End Sub

    Private Sub btnAttendant_Click(sender As Object, e As EventArgs) Handles btnAttendant.Click
        Dim frmAttendantSelect As New frmAttendantSelect
        frmAttendantSelect.ShowDialog()

    End Sub

    Private Sub btnAdministration_Click(sender As Object, e As EventArgs) Handles btnAdministration.Click
        Dim frmAdminMainMenu As New frmAdminMainMenu
        frmAdminMainMenu.ShowDialog()

    End Sub

    Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click
        Dim frmOverallStatistics As New frmOverallStatistics
        frmOverallStatistics.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub

    Private Sub frmMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        CloseDatabaseConnection()

    End Sub
End Class
