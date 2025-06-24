Imports System.Data.SqlClient

Public Class Form5
    Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        conexion.Open()
        Dim cod As String = TextBox5.Text
        Dim cadena As String = "select id, nombre_producto, precio,descripcion, cantidad from products where id=" & cod
        Dim comando As SqlCommand
        comando = New SqlCommand(cadena, conexion)
        Dim registro As SqlDataReader
        registro = comando.ExecuteReader()
        If registro.Read() Then
            TextBox1.Text = registro("nombre_producto")
            TextBox2.Text = registro("precio")
            TextBox4.Text = registro("cantidad")
            TextBox3.Text = registro("descripcion")
        Else
            MessageBox.Show("No existe un artículo con el código ingresado")
        End If
        conexion.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        conexion.Open()
        Dim cod As String = TextBox5.Text
        Dim cadena As String = "delete from products where id=" & cod
        Dim comando As SqlCommand

        comando = New SqlCommand(cadena, conexion)
        Dim cant As Integer
        cant = comando.ExecuteNonQuery()
        If cant = 1 Then
            TextBox1.Text = ""
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
            MessageBox.Show("Se borró el artículo")
        Else
            MessageBox.Show("No existe un artículo con el código ingresado")
        End If
        conexion.Close()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        conexion.Open()
        Dim cod As String = Val(TextBox6.Text)
        Dim cadena As String = "select id, nombre_categoria from categories where id=" & cod
        Dim comando As SqlCommand
        comando = New SqlCommand(cadena, conexion)
        Dim registro As SqlDataReader
        registro = comando.ExecuteReader()
        If registro.Read() Then
            TextBox10.Text = registro("nombre_categoria")
        Else
            MessageBox.Show("No existe una categoria con el código ingresado")
        End If
        conexion.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        conexion.Open()
        Dim cod As String = Val(TextBox6.Text)
        Dim cadena As String = "delete from categories where id=" & cod
        Dim comando As SqlCommand
        comando = New SqlCommand(cadena, conexion)
        Dim cant As Integer
        cant = comando.ExecuteNonQuery()
        If cant = 1 Then
            TextBox10.Text = ""
            MessageBox.Show("Se borró la categoria")
        Else
            MessageBox.Show("No existe una categoria con el código ingresado")
        End If
        conexion.Close()
    End Sub

    Private Sub TextBox5_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox5.KeyPress
        If Not Char.IsControl(e.KeyChar) And Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub


End Class