Public Class frmCustomerMainMenu
    Dim intCustomerID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intCustomerID = intReceivedValue

    End Sub

    Private Sub btnUpdateCustomer_Click(sender As Object, e As EventArgs) Handles btnUpdateCustomer.Click
        Dim frmCustomerUpdate As New frmCustomerUpdate(intCustomerID)
        frmCustomerUpdate.ShowDialog()

    End Sub
End Class