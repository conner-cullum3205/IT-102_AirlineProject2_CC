Public Class frmPilotMainMenu
    Dim intPilotID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPilotID = intReceivedValue
        'Console.WriteLine("Received value: " & intPilotID)

    End Sub

    Private Sub btnUpdatePilot_Click(sender As Object, e As EventArgs) Handles btnUpdatePilot.Click
        Dim frmPilotUpdate As New frmPilotUpdate(intPilotID)
        frmPilotUpdate.ShowDialog()

    End Sub

    Private Sub btnShowFlights_Click(sender As Object, e As EventArgs) Handles btnShowFlights.Click
        Dim frmPilotShowFlights As New frmPilotShowFlights(intPilotID)
        frmPilotShowFlights.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class