Public Class frmAttendantManagement
    Private Sub btnAddAttendant_Click(sender As Object, e As EventArgs) Handles btnAddAttendant.Click
        Dim frmAttendantAdd As New frmAttendantAdd
        frmAttendantAdd.ShowDialog()

    End Sub

    Private Sub btnAddFlightAttendant_Click(sender As Object, e As EventArgs) Handles btnAddFlightAttendant.Click
        Dim frmAttendantAddFlight As New frmAttendantAddFlight
        frmAttendantAddFlight.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class