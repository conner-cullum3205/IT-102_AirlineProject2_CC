Imports System.Data.SQLite

Public Class frmOverallStatistics
    Private Sub frmOverallStatistics_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strCustomerCountQuery As String =
            "SELECT COUNT(*) 
            FROM TPassengers;"

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strCustomerCountQuery, conn)
                Dim intCustomerCount As Object = command.ExecuteScalar()
                If intCustomerCount IsNot DBNull.Value Then
                    lblTotalNumCustomers.Text = intCustomerCount.ToString()
                Else
                    lblTotalNumCustomers.Text = "0"
                End If
            End Using
        End Using

        Dim strCustomerFlightCountQuery As String =
            "SELECT COUNT(*) FROM TFlights AS TF
            JOIN TFlightPassengers AS TFP
                ON TF.intFlightID = TFP.intFlightID
            JOIN TPassengers AS TP
                ON TFP.intPassengerID = TP.intPassengerID
            GROUP BY TP.intPassengerID;"

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strCustomerFlightCountQuery, conn)
                Dim intCustomerFlightCount As Object = command.ExecuteScalar()
                If intCustomerFlightCount IsNot DBNull.Value Then
                    lblTotalFlightsTaken.Text = intCustomerFlightCount.ToString()
                Else
                    lblTotalFlightsTaken.Text = "0"
                End If
            End Using
        End Using

        Dim strCustomerAverageMilesQuery As String =
            "SELECT AVG(TF.intMilesFlown) 
            FROM TFlights AS TF
            JOIN TFlightPassengers AS TFP
                ON TF.intFlightID = TFP.intFlightID
            JOIN TPassengers AS TP
                ON TFP.intPassengerID = TP.intPassengerID
            GROUP BY TP.intPassengerID;"

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strCustomerAverageMilesQuery, conn)
                Dim intCustomerAverageMiles As Object = command.ExecuteScalar()
                If intCustomerAverageMiles IsNot DBNull.Value Then
                    lblCustomerAverageMiles.Text = intCustomerAverageMiles.ToString()
                Else
                    lblCustomerAverageMiles.Text = "0"
                End If
            End Using
        End Using

        Dim strPilotMilesFlownQuery As String =
            "SELECT strFirstName || ', ' || strLastName AS strFullName,
                    SUM(TF.intMilesFlown) AS PilotMiles
            FROM TFlights AS TF
            RIGHT JOIN TPilotFlights AS TPF
                ON TF.intFlightID = TPF.intFlightID
            RIGHT JOIN TPilots AS TP
                ON TPF.intPilotID = TP.intPilotID
            GROUP BY TP.intPilotID;"

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strPilotMilesFlownQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim strPilotName As String = reader.GetString(0)
                        Dim intPilotMiles As Object = reader.GetValue(1)
                        If intPilotMiles IsNot DBNull.Value Then
                            lstPilotStats.Items.Add(strPilotName & ": " & intPilotMiles.ToString())
                        Else
                            lstPilotStats.Items.Add(strPilotName & ": 0")
                        End If
                    End While
                End Using
            End Using
        End Using

        Dim strAttendantMilesFlownQuery As String =
            "SELECT strFirstName || ', ' || strLastName AS strFullName,
                    SUM(TF.intMilesFlown) AS AttendantMiles
            FROM TFlights AS TF
            RIGHT JOIN TAttendantFlights AS TAF
                ON TF.intFlightID = TAF.intFlightID
            RIGHT JOIN TAttendants AS TA
                ON TAF.intAttendantID = TA.intAttendantID
            GROUP BY TA.intAttendantID;"

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strAttendantMilesFlownQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim strAttendantName As String = reader.GetString(0)
                        Dim intAttendantMiles As Object = reader.GetValue(1)
                        If intAttendantMiles IsNot DBNull.Value Then
                            lstAttendantStats.Items.Add(strAttendantName & ": " & intAttendantMiles.ToString())
                        Else
                            lstAttendantStats.Items.Add(strAttendantName & ": 0")
                        End If
                    End While
                End Using
            End Using
        End Using
    End Sub
End Class