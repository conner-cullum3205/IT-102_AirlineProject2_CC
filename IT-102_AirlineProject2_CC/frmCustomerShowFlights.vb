Imports System.Data.SQLite

Public Class frmCustomerShowFlights
    Dim intCustomerID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intCustomerID = intReceivedValue
        'Console.WriteLine("Received value: " & intCustomerID)

    End Sub

    Private Sub frmCustomerShowFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strFlightQuery As String =
            $"SELECT TF.strFlightNumber,
                    TF.dtmFlightDate,
                    TF.dtmTimeOfDeparture,
                    TF.dtmTimeOfLanding,
                    TFP.strSeat,
                    TF.intFlightID
            FROM TFlights AS TF
            JOIN TFlightPassengers AS TFP 
                    ON TF.intFlightID = TFP.intFlightID
            JOIN TPassengers AS TP
                    ON TFP.intPassengerID = TP.intPassengerID
            WHERE TP.intPassengerID = {intCustomerID};"

        Dim intMilesFlownQuery As String =
            $"SELECT SUM(TF.intMilesFlown)
            FROM TFlights AS TF
            JOIN TFlightPassengers AS TFP 
                    ON TF.intFlightID = TFP.intFlightID
            JOIN TPassengers AS TP
                    ON TFP.intPassengerID = TP.intPassengerID
            WHERE TP.intPassengerID = {intCustomerID};"

        'Console.WriteLine(strFlightQuery)
        'Console.WriteLine(intMilesFlownQuery)

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strFlightQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim strFlightNumber As String = reader.GetString(0)
                        Dim dtmFlightDate As DateTime = reader.GetDateTime(1)
                        Dim dtmTimeOfDeparture As DateTime = reader.GetDateTime(2)
                        Dim dtmTimeOfLanding As DateTime = reader.GetDateTime(3)
                        Dim strSeat As String = reader.GetString(4)
                        lstFlights.Items.Add(strFlightNumber & " - " & dtmFlightDate.ToShortDateString() & " - " & dtmTimeOfDeparture.ToShortTimeString() & " - " & dtmTimeOfLanding.ToShortTimeString() & " - " & strSeat)

                    End While
                End Using
            End Using
            Using command As New SQLiteCommand(intMilesFlownQuery, conn)
                Dim intMilesFlown As Object = command.ExecuteScalar()
                If intMilesFlown IsNot DBNull.Value Then
                    lblCustomerTotalMilesFlown.Text = "Total Miles Flown: " & intMilesFlown.ToString()
                Else
                    lblCustomerTotalMilesFlown.Text = "Total Miles Flown: 0"

                End If
            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class