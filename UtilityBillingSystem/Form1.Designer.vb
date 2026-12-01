<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        txtUserEmail = New TextBox()
        txtAccountPassword = New TextBox()
        btnLogin = New Button()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        txtAccountNumber = New TextBox()
        txtCustomerName = New TextBox()
        txtPhoneNumber = New TextBox()
        txtMeterNumber = New TextBox()
        cmbUtilityType = New ComboBox()
        btnRegister = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 34)
        Label1.Name = "Label1"
        Label1.Size = New Size(58, 25)
        Label1.TabIndex = 0
        Label1.Text = "Email:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 110)
        Label2.Name = "Label2"
        Label2.Size = New Size(91, 25)
        Label2.TabIndex = 1
        Label2.Text = "Password:"
        ' 
        ' txtUserEmail
        ' 
        txtUserEmail.Location = New Point(135, 34)
        txtUserEmail.Name = "txtUserEmail"
        txtUserEmail.Size = New Size(150, 31)
        txtUserEmail.TabIndex = 2
        ' 
        ' txtAccountPassword
        ' 
        txtAccountPassword.Location = New Point(135, 107)
        txtAccountPassword.Name = "txtAccountPassword"
        txtAccountPassword.PasswordChar = "*"c
        txtAccountPassword.Size = New Size(150, 31)
        txtAccountPassword.TabIndex = 3
        ' 
        ' btnLogin
        ' 
        btnLogin.Location = New Point(12, 383)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(150, 31)
        btnLogin.TabIndex = 4
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(404, 40)
        Label3.Name = "Label3"
        Label3.Size = New Size(110, 25)
        Label3.TabIndex = 5
        Label3.Text = "Account No:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(404, 98)
        Label4.Name = "Label4"
        Label4.Size = New Size(145, 25)
        Label4.TabIndex = 6
        Label4.Text = "Customer Name:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(404, 154)
        Label5.Name = "Label5"
        Label5.Size = New Size(136, 25)
        Label5.TabIndex = 7
        Label5.Text = "Phone Number:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(404, 209)
        Label6.Name = "Label6"
        Label6.Size = New Size(132, 25)
        Label6.TabIndex = 8
        Label6.Text = "Meter Number:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(404, 257)
        Label7.Name = "Label7"
        Label7.Size = New Size(103, 25)
        Label7.TabIndex = 9
        Label7.Text = "Utility Type:"
        ' 
        ' txtAccountNumber
        ' 
        txtAccountNumber.Location = New Point(584, 34)
        txtAccountNumber.Name = "txtAccountNumber"
        txtAccountNumber.Size = New Size(150, 31)
        txtAccountNumber.TabIndex = 10
        ' 
        ' txtCustomerName
        ' 
        txtCustomerName.Location = New Point(584, 92)
        txtCustomerName.Name = "txtCustomerName"
        txtCustomerName.Size = New Size(150, 31)
        txtCustomerName.TabIndex = 11
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.Location = New Point(584, 148)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(150, 31)
        txtPhoneNumber.TabIndex = 12
        ' 
        ' txtMeterNumber
        ' 
        txtMeterNumber.Location = New Point(584, 203)
        txtMeterNumber.Name = "txtMeterNumber"
        txtMeterNumber.Size = New Size(150, 31)
        txtMeterNumber.TabIndex = 13
        ' 
        ' cmbUtilityType
        ' 
        cmbUtilityType.FormattingEnabled = True
        cmbUtilityType.Items.AddRange(New Object() {"Water", "Electricity"})
        cmbUtilityType.Location = New Point(584, 257)
        cmbUtilityType.Name = "cmbUtilityType"
        cmbUtilityType.Size = New Size(150, 33)
        cmbUtilityType.TabIndex = 14
        ' 
        ' btnRegister
        ' 
        btnRegister.Location = New Point(584, 380)
        btnRegister.Name = "btnRegister"
        btnRegister.Size = New Size(150, 31)
        btnRegister.TabIndex = 15
        btnRegister.Text = "Register Customer"
        btnRegister.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnRegister)
        Controls.Add(cmbUtilityType)
        Controls.Add(txtMeterNumber)
        Controls.Add(txtPhoneNumber)
        Controls.Add(txtCustomerName)
        Controls.Add(txtAccountNumber)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(btnLogin)
        Controls.Add(txtAccountPassword)
        Controls.Add(txtUserEmail)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Utility Billing System"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtUserEmail As TextBox
    Friend WithEvents txtAccountPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtAccountNumber As TextBox
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents txtMeterNumber As TextBox
    Friend WithEvents cmbUtilityType As ComboBox
    Friend WithEvents btnRegister As Button

End Class
