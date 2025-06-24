Imports System.Data.SqlClient

Public Class Form4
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
        Dim cod As String = Val(TextBox5.Text)
        Dim nombre As String = TextBox1.Text
        Dim precio As Double = Val(TextBox2.Text)
        Dim cantidad As Integer = Val(TextBox4.Text)
        Dim desc As String = TextBox3.Text
        Dim cadena As String = "update products set nombre_producto= '" & nombre & "', precio= " & precio & ", descripcion='" & desc & "', cantidad=" & cantidad & " where id=" & cod
        Dim comando As SqlCommand
        comando = New SqlCommand(cadena, conexion)
        Dim cant As Integer
        cant = comando.ExecuteNonQuery()
        If cant = 1 Then
            MessageBox.Show("Se modificaron los datos del artículo")
            TextBox1.Text = ""
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
        Else
            MessageBox.Show("No existe un artículo con el código ingresado")
        End If
        conexion.Close()
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        conexion.Open()
        Dim cod As String = TextBox6.Text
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
        Dim cod As String = TextBox6.Text
        Dim nombre As String = TextBox10.Text
        Dim cadena As String = "update categories set nombre_categoria= '" & nombre & "' where id=" & cod
        Dim comando As SqlCommand
        comando = New SqlCommand(cadena, conexion)
        Dim cant As Integer
        cant = comando.ExecuteNonQuery()
        If cant = 1 Then
            MessageBox.Show("Se modifico el nombre de la categoria")
            TextBox10.Text = ""
        Else
            MessageBox.Show("No existe una categoria con el código ingresado")
        End If
        conexion.Close()
    End Sub


End Class