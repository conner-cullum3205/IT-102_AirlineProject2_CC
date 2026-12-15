Public Class frmCustomerMainMenu
    Dim intCustomerID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intCustomerID = intReceivedValue
        'Console.WriteLine("Received value in MainMenu: " & intCustomerID)

    End Sub

    Private Sub btnUpdateCustomer_Click(sender As Object, e As EventArgs) Handles btnUpdateCustomer.Click
        Dim frmCustomerUpdate As New frmCustomerUpdate(intCustomerID)
        frmCustomerUpdate.ShowDialog()

    End Sub

    Private Sub btnAddFlight_Click(sender As Object, e As EventArgs) Handles btnAddFlight.Click
        Dim frmCustomerAddFlight As New frmCustomerAddFlight(intCustomerID)
        frmCustomerAddFlight.ShowDialog()

    End Sub

    Private Sub btnShowFlights_Click(sender As Object, e As EventArgs) Handles btnShowFlights.Click
        Dim frmCustomerShowFlights As New frmCustomerShowFlights(intCustomerID)
        frmCustomerShowFlights.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class