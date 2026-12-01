Public Class Form1

    ' Phase 1 Variables (matching variables.txt)
    Dim strUserEmail As String
    Dim strAccountPassword As String
    Dim intLoginAttempts As Integer = 0
    Dim blnIsAuthenticated As Boolean = False

    Dim strAccountNumber As String
    Dim strCustomerName As String
    Dim strPhoneNumber As String
    Dim strMeterNumber As String
    Dim strUtilityType As String

    ' Login Button Operation
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        strUserEmail = txtUserEmail.Text.Trim()
        strAccountPassword = txtAccountPassword.Text

        If strUserEmail = "" Or strAccountPassword = "" Then
            MessageBox.Show("Please enter both email and password.", "Missing Details", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If strUserEmail = "admin@utility.co.ke" And strAccountPassword = "1234" Then
            blnIsAuthenticated = True
            intLoginAttempts = 0
            MessageBox.Show("Login successful! Welcome to the Utility Billing System.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            intLoginAttempts += 1
            blnIsAuthenticated = False
            MessageBox.Show("Invalid credentials. Attempt " & intLoginAttempts & " of 3.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)

            If intLoginAttempts >= 3 Then
                btnLogin.Enabled = False
                MessageBox.Show("Too many failed attempts. Login locked.", "Locked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            End If
        End If
    End Sub

    ' Customer Registration Button Operation
    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        If blnIsAuthenticated = False Then
            MessageBox.Show("Please log in first before registering a customer.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        strAccountNumber = txtAccountNumber.Text.Trim()
        strCustomerName = txtCustomerName.Text.Trim()
        strPhoneNumber = txtPhoneNumber.Text.Trim()
        strMeterNumber = txtMeterNumber.Text.Trim()
        strUtilityType = cmbUtilityType.Text

        If strAccountNumber = "" Or strCustomerName = "" Or strPhoneNumber = "" Or strMeterNumber = "" Or strUtilityType = "" Then
            MessageBox.Show("Please fill in all customer and meter details.", "Incomplete Form", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        MessageBox.Show("Customer Registered Successfully!" & vbCrLf &
                        "Account No: " & strAccountNumber & vbCrLf &
                        "Name: " & strCustomerName & vbCrLf &
                        "Phone: " & strPhoneNumber & vbCrLf &
                        "Meter (" & strUtilityType & "): " & strMeterNumber,
                        "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class