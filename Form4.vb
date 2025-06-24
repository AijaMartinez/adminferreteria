Imports System.Data.SqlClient

Public Class Form4
    Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
    Private formularioPadre As Form2
    Public Sub New(padre As Form2)
        InitializeComponent()
        formularioPadre = padre
    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarCategorias()
        DeshabilitarCamposProducto()
        DeshabilitarCamposCategoria()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If String.IsNullOrWhiteSpace(TextBox5.Text) Then
            MessageBox.Show("Por favor ingresa un ID para buscar.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox5.Focus()
            TextBox1.Text = ""
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
            ComboBox1.SelectedIndex = -1
            DeshabilitarCamposProducto()
            Exit Sub
        End If

        CargarCategorias()

        Try
            If conexion.State = ConnectionState.Open Then conexion.Close()
            conexion.Open()

            Dim cod As String = TextBox5.Text
            Dim cadena As String = "select id, nombre_producto, precio,descripcion, cantidad, category_id from products where id=" & cod
            Dim comando As New SqlCommand(cadena, conexion)
            Dim registro As SqlDataReader = comando.ExecuteReader()

            If registro.Read() Then
                TextBox1.Text = registro("nombre_producto")
                TextBox2.Text = registro("precio")
                TextBox4.Text = registro("cantidad")
                TextBox3.Text = registro("descripcion")
                ComboBox1.SelectedValue = registro("category_id")


                TextBox1.Enabled = True
                TextBox2.Enabled = True
                TextBox3.Enabled = True
                TextBox4.Enabled = True
                ComboBox1.Enabled = True
                Button1.Enabled = True
            Else
                MessageBox.Show("No existe un artículo con el código ingresado")
                DeshabilitarCamposProducto()
            End If
        Catch ex As Exception
            MessageBox.Show("Error al buscar el producto: " & ex.Message)
        Finally
            If conexion.State = ConnectionState.Open Then conexion.Close()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If String.IsNullOrWhiteSpace(TextBox1.Text) Then
            MessageBox.Show("Por favor ingresa el nombre del producto.")
            TextBox1.Focus()
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(TextBox2.Text) Or Not IsNumeric(TextBox2.Text) Then
            MessageBox.Show("Por favor ingresa un precio válido.")
            TextBox2.Focus()
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(TextBox4.Text) Or Not IsNumeric(TextBox4.Text) Then
            MessageBox.Show("Por favor ingresa una cantidad válida.")
            TextBox4.Focus()
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(TextBox3.Text) Then
            MessageBox.Show("Por favor ingresa una descripción.")
            TextBox3.Focus()
            Exit Sub
        End If

        Try
            If conexion.State = ConnectionState.Open Then conexion.Close()
            conexion.Open()

            Dim cod As String = Val(TextBox5.Text)
            Dim nombre As String = TextBox1.Text
            Dim precio As Double = Val(TextBox2.Text)
            Dim cantidad As Integer = Val(TextBox4.Text)
            Dim desc As String = TextBox3.Text
            Dim categoriaId As Integer = Convert.ToInt32(ComboBox1.SelectedValue)

            ' Corregido: se eliminó una coma innecesaria antes de category_id
            Dim cadena As String = "UPDATE products SET nombre_producto = '" & nombre &
            "', precio = " & precio &
            ", descripcion = '" & desc &
            "', cantidad = " & cantidad &
            ", category_id = " & categoriaId &
            " WHERE id = " & cod

            Dim comando As New SqlCommand(cadena, conexion)
            Dim cant As Integer = comando.ExecuteNonQuery()

            If cant = 1 Then
                MessageBox.Show("Se modificaron los datos del artículo.")
                TextBox1.Text = ""
                TextBox2.Text = ""
                TextBox3.Text = ""
                TextBox4.Text = ""
                TextBox5.Text = ""
                ComboBox1.SelectedIndex = -1
                CargarProductosEnDataGridView()
                DeshabilitarCamposProducto()
            Else
                MessageBox.Show("No existe un artículo con el código ingresado.")
            End If

        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message)
        Finally
            If conexion.State = ConnectionState.Open Then conexion.Close()
        End Try
    End Sub



    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If String.IsNullOrWhiteSpace(TextBox6.Text) Then
            MessageBox.Show("Por favor ingresa un ID para buscar.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox6.Focus()
            TextBox10.Text = ""
            DeshabilitarCamposCategoria()
            Exit Sub
        End If

        Try
            If conexion.State = ConnectionState.Open Then conexion.Close()
            conexion.Open()

            Dim cod As String = TextBox6.Text
            Dim cadena As String = "select id, nombre_categoria from categories where id=" & cod
            Dim comando As New SqlCommand(cadena, conexion)
            Dim registro As SqlDataReader = comando.ExecuteReader()

            If registro.Read() Then
                TextBox10.Text = registro("nombre_categoria")
                TextBox10.Enabled = True
                Button3.Enabled = True
            Else
                MessageBox.Show("No existe una categoria con el código ingresado")
                DeshabilitarCamposCategoria()
            End If

        Catch ex As Exception
            MessageBox.Show("Error al buscar categoría: " & ex.Message)
        Finally
            If conexion.State = ConnectionState.Open Then conexion.Close()
        End Try
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If String.IsNullOrWhiteSpace(TextBox10.Text) Then
            MessageBox.Show("Por favor ingresa el nombre de la categoría.")
            TextBox10.Focus()
            Exit Sub
        End If

        Try
            If conexion.State = ConnectionState.Open Then conexion.Close()
            conexion.Open()

            Dim cod As String = TextBox6.Text
            Dim nombre As String = TextBox10.Text
            Dim cadena As String = "update categories set nombre_categoria= '" & nombre & "' where id=" & cod
            Dim comando As New SqlCommand(cadena, conexion)
            Dim cant As Integer = comando.ExecuteNonQuery()

            If cant = 1 Then
                MessageBox.Show("Se modificó el nombre de la categoría.")
                TextBox10.Text = ""
                TextBox6.Text = ""
                CargarProductosEnDataGridView()
                DeshabilitarCamposCategoria()
            Else
                MessageBox.Show("No existe una categoría con el código ingresado.")
            End If

        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message)
        Finally
            If conexion.State = ConnectionState.Open Then conexion.Close()
        End Try
    End Sub


    Private Sub TextBox5_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox5.KeyPress
        If Not Char.IsControl(e.KeyChar) And Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox6_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox6.KeyPress
        If Not Char.IsControl(e.KeyChar) And Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub DeshabilitarCamposProducto()
        TextBox1.Enabled = False
        TextBox2.Enabled = False
        TextBox3.Enabled = False
        TextBox4.Enabled = False
        Button1.Enabled = False
        ComboBox1.Enabled = False
    End Sub

    Private Sub DeshabilitarCamposCategoria()
        TextBox10.Enabled = False
        Button3.Enabled = False
    End Sub

    Private Sub CargarCategorias()
        Try
            Using conexionTemp As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
                conexionTemp.Open()

                Dim consulta As String = "SELECT id, nombre_categoria FROM categories"
                Dim comando As New SqlCommand(consulta, conexionTemp)
                Dim adaptador As New SqlDataAdapter(comando)
                Dim tabla As New DataTable()

                adaptador.Fill(tabla)

                ComboBox1.DisplayMember = "nombre_categoria"
                ComboBox1.ValueMember = "id"
                ComboBox1.DataSource = tabla
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar las categorías: " & ex.Message)
        End Try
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