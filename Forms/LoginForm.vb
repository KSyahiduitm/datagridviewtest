Public Class LoginForm

    ' TODO: Insert code to perform custom authentication using the provided username and password 
    ' (See https://go.microsoft.com/fwlink/?LinkId=35339).  
    ' The custom principal can then be attached to the current thread's principal as follows: 
    '     My.User.CurrentPrincipal = CustomPrincipal
    ' where CustomPrincipal is the IPrincipal implementation used to perform authentication. 
    ' Subsequently, My.User will return identity information encapsulated in the CustomPrincipal object
    ' such as the username, display name, etc.

    Private Sub Cancel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Close()
    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub OK_Click_1(sender As Object, e As EventArgs) Handles OK.Click
        DatabaseManager.StartDatabase()
        Dim inputUsername = UsernameTextBox.Text
        Dim inputPassword = PasswordTextBox.Text

        If String.IsNullOrWhiteSpace(inputUsername) OrElse String.IsNullOrWhiteSpace(inputPassword) Then
            MessageBox.Show("Please enter your password and username", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

        Dim emp As Employee = DatabaseManager.ValidateUser(inputUsername, inputPassword)
        If emp Is Nothing Then
            MessageBox.Show("Incorrect user or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            Dashboard.Show()
            Me.Close()
        End If
    End Sub
End Class
