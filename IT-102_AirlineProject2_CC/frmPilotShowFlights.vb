Public Class frmPilotShowFlights
    Dim intPilotID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPilotID = intReceivedValue
        Console.WriteLine("Received value: " & intPilotID)

    End Sub
End Class