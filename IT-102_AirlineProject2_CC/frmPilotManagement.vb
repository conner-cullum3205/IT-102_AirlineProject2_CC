Public Class frmPilotManagement
    Private Sub btnAddPilot_Click(sender As Object, e As EventArgs) Handles btnAddPilot.Click
        Dim frmPilotAdd As New frmPilotAdd
        frmPilotAdd.ShowDialog()

    End Sub

    Private Sub btnAddFlightPilot_Click(sender As Object, e As EventArgs) Handles btnAddFlightPilot.Click
        Dim frmPilotAddFlight As New frmPilotAddFlight
        frmPilotAddFlight.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class