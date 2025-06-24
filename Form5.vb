Imports System.Data.SqlClient

Public Class Form5
    Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
    Private formularioPadre As Form2
    Public Sub New(padre As Form2)
        InitializeComponent()
        formularioPadre = padre
    End Sub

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
        If String.IsNullOrWhiteSpace(TextBox5.Text) Or Not IsNumeric(TextBox5.Text) Then
            MessageBox.Show("Por favor ingresa un ID válido antes de eliminar.", "ID inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox5.Focus()
            Exit Sub
        End If

        Try
            conexion.Open()
            Dim cod As String = TextBox5.Text
            Dim cadena As String = "DELETE FROM products WHERE id=" & cod
            Dim comando As New SqlCommand(cadena, conexion)
            Dim cant As Integer = comando.ExecuteNonQuery()

            If cant = 1 Then
                TextBox1.Text = ""
                TextBox2.Text = ""
                TextBox3.Text = ""
                TextBox4.Text = ""
                CargarProductosEnDataGridView()
                MessageBox.Show("Se borró el artículo correctamente.")
            Else
                MessageBox.Show("No existe un artículo con el código ingresado.")
            End If
        Catch ex As Exception
            MessageBox.Show("Error al eliminar: " & ex.Message)
        Finally
            conexion.Close()
        End Try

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
        If String.IsNullOrWhiteSpace(TextBox6.Text) Or Not IsNumeric(TextBox6.Text) Then
            MessageBox.Show("Por favor ingresa un ID válido antes de eliminar.", "ID inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox5.Focus()
            Exit Sub
        End If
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


    Private Sub CargarProductosEnDataGridView()
        Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
        Dim consulta As String = "SELECT p.id, p.nombre_producto, p.cantidad, p.precio, p.descripcion, 
                                 c.id AS id_categoria, c.nombre_categoria
                                 FROM products p 
                                 INNER JOIN categories c ON p.category_id = c.id"
        Dim adaptador As New SqlDataAdapter(consulta, conexion)
        Dim tabla As New DataTable()
        adaptador.Fill(tabla)

        formularioPadre.DataGridView1.DataSource = tabla
    End Sub


End Class