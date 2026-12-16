Public Class frmAttendantMainMenu
    Dim intAttendantID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intAttendantID = intReceivedValue
        Console.WriteLine("Received value: " & intAttendantID)

    End Sub

    Private Sub btnUpdateAttendnat_Click(sender As Object, e As EventArgs) Handles btnUpdateAttendnat.Click
        Dim frmAttendantUpdate As New frmAttendantUpdate(intAttendantID)
        frmAttendantUpdate.ShowDialog()

    End Sub

    Private Sub btnShowFlights_Click(sender As Object, e As EventArgs) Handles btnShowFlights.Click
        Dim frmAttendantShowFlights As New frmAttendantShowFlights(intAttendantID)
        frmAttendantShowFlights.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class