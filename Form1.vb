Imports System.Data.SqlClient

Public Class Form1
    Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            conexion.Open()

            Dim email As String = TextBox1.Text
            Dim password As String = TextBox2.Text

            Dim consulta As String = "SELECT COUNT(*) FROM users WHERE email=@email AND password=@password"
            Dim comando As New SqlCommand(consulta, conexion)
            comando.Parameters.AddWithValue("@email", email)
            comando.Parameters.AddWithValue("@password", password)

            Dim resultado As Integer = Convert.ToInt32(comando.ExecuteScalar())

            If resultado > 0 Then
                MessageBox.Show("Inicio de sesión exitoso", "Bienvenido", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Dim frm As New Form2()
                frm.Show()
                Me.Hide()
            Else
                MessageBox.Show("Usuario o contraseña incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("Error al conectar con la base de datos: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
