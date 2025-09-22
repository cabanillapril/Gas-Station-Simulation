'Author: April Anne C. Cabanilla
'CYS: BSCS 2A
'Subject: Object Oriented Programming
'Instructor: Sir Eddiemar Sinco
'This is a gasoline station program that records transaction history details

Imports Google.Protobuf.WellKnownTypes
Imports MySql.Data.MySqlClient

Public Class Form1
    ' Variables for the price per liter, total price, and liters entered
    Private pricePerLiter As Double
    Private totalPrice As Double
    Private litersEntered As Double
    Private selectedGasType As String


    ' MySQL connection string
    Private connectionString As String = "Server=localhost;Port=3306;Database=GasStationDB;Uid=root;Pwd=polopol;"
    Private connection As MySqlConnection = New MySqlConnection(connectionString)

    ' Form load - Initialize and load transactions
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ResetValues()
        LoadTransactions()
    End Sub

    ' Shared event handler for numeric buttons and dot
    Private Sub NumberButton_Click(sender As Object, e As EventArgs) Handles btn0.Click, btn1.Click, btn2.Click, btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click, btnDot.Click, btnClr.Click
        Dim button As Button = CType(sender, Button)
        Dim value As String = button.Text

        If button Is btnClr Then
            txtNumberOfLiters.Text = "" ' Clear the text box if CLR button is clicked
        Else
            txtNumberOfLiters.Text &= value ' Append the number or dot

        End If
    End Sub

    ' Set gas type and price per liter
    Private Sub btnDiesel_Click(sender As Object, e As EventArgs) Handles btnDiesel.Click
        selectedGasType = "Diesel"
        pricePerLiter = 58.95 ' Price for Diesel in peso
        txtPricePerLiters.Text = pricePerLiter.ToString("F2")

        ' Calculate total price
        If Double.TryParse(txtNumberOfLiters.Text, litersEntered) Then
            totalPrice = pricePerLiter * litersEntered
            txtPrice.Text = totalPrice.ToString("F2")
        Else
            txtPrice.Text = "0.00"
        End If
    End Sub

    Private Sub btnUnleaded_Click(sender As Object, e As EventArgs) Handles btnUnleaded.Click
        selectedGasType = "Unleaded"
        pricePerLiter = 64.5 ' Price for Unleaded in peso
        txtPricePerLiters.Text = pricePerLiter.ToString("F2")

        ' Calculate total price
        If Double.TryParse(txtNumberOfLiters.Text, litersEntered) Then
            totalPrice = pricePerLiter * litersEntered
            txtPrice.Text = totalPrice.ToString("F2")
        Else
            txtPrice.Text = "0.00"
        End If
    End Sub

    Private Sub btnPremium_Click(sender As Object, e As EventArgs) Handles btnPremium.Click
        selectedGasType = "Premium"
        pricePerLiter = 66.1 ' Price for Premium in peso
        txtPricePerLiters.Text = pricePerLiter.ToString("F2")

        ' Calculate total price
        If Double.TryParse(txtNumberOfLiters.Text, litersEntered) Then
            totalPrice = pricePerLiter * litersEntered
            txtPrice.Text = totalPrice.ToString("F2")
        Else
            txtPrice.Text = "0.00"
        End If
    End Sub

    ' Start filling process
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        If Double.TryParse(txtNumberOfLiters.Text, litersEntered) Then
            If String.IsNullOrEmpty(selectedGasType) Or pricePerLiter = 0 Then
                MessageBox.Show("Please select a gas type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ProgressBar1.Maximum = CInt(litersEntered * 10) ' Progress bar increments in tenths
            ProgressBar1.Value = 0 ' Start from 0

            Timer1.Interval = 100 ' Faster timing (100ms)
            Timer1.Enabled = True
            totalPrice = 0 ' Reset total price for the session
            txtPrice.Text = totalPrice.ToString("F2")
        Else
            MessageBox.Show("Enter a valid number of liters.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' Timer tick event for price update
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Try
            ' Increment total price
            totalPrice += (pricePerLiter / 10)

            ' Update total price display
            txtPrice.Text = totalPrice.ToString("F2")

            ' Safely update progress bar
            If ProgressBar1.Value < ProgressBar1.Maximum Then
                ProgressBar1.Value += 1

                ' Update progress label
                If ProgressBar1.Maximum > 0 Then
                    lblProgress.Text = $"Filling: {CInt((ProgressBar1.Value / ProgressBar1.Maximum) * 100)}%"
                Else
                    lblProgress.Text = "Filling: 0%"
                End If
            End If

            ' Stop the timer when target price is reached
            If totalPrice >= pricePerLiter * litersEntered Then
                Timer1.Enabled = False
                MessageBox.Show("Filling complete.", "Gas Station", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Save transaction
                SaveTransaction(selectedGasType, litersEntered, pricePerLiter, totalPrice)
                ResetValues()
                LoadTransactions()
            End If
        Catch ex As OverflowException
            MessageBox.Show("An overflow occurred during the calculation. Please check input values.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = False
        End Try
    End Sub

    ' Save transaction to the database
    Private Sub SaveTransaction(gasType As String, liters As Double, pricePerLiter As Double, totalPrice As Double)
        Try
            Dim query As String = "INSERT INTO Transactions (GasType, Liters, PricePerLiter, TotalPrice) VALUES (@GasType, @Liters, @PricePerLiter, @TotalPrice)"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@GasType", gasType)
                cmd.Parameters.AddWithValue("@Liters", liters)
                cmd.Parameters.AddWithValue("@PricePerLiter", pricePerLiter)
                cmd.Parameters.AddWithValue("@TotalPrice", totalPrice)

                connection.Open()
                cmd.ExecuteNonQuery()
                connection.Close()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error saving transaction: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Sub

    ' Load transactions from the database
    Private Sub LoadTransactions()
        Try
            Dim query As String = "SELECT * FROM Transactions ORDER BY TransactionDate DESC"
            Dim adapter As New MySqlDataAdapter(query, connection)
            Dim table As New DataTable()

            adapter.Fill(table)
            DataGridView1.DataSource = table ' Display data in DataGridView
        Catch ex As Exception
            MessageBox.Show("Error loading transactions: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Reset all values to default
    Private Sub ResetValues()
        selectedGasType = ""
        pricePerLiter = 0.0
        totalPrice = 0.0
        litersEntered = 0.0
        txtNumberOfLiters.Text = ""
        txtPrice.Text = "0.00"
        txtPricePerLiters.Text = "0.00"
        ProgressBar1.Value = 0 ' Reset progress bar
        ProgressBar1.Maximum = 0 ' Set maximum to zero initially
    End Sub
End Class
