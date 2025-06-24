Imports System.Data.SqlClient

Public Class Form3
    Private formularioPadre As Form2

    Public Sub New(padre As Form2)
        InitializeComponent()
        formularioPadre = padre
    End Sub
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarCategorias()
        CargarProductosEnDataGridView()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
        conexion.Open()
        Dim nombre As String = TextBox1.Text
        Dim precio As Double = Val(TextBox2.Text)
        Dim cantidad As Integer = Val(TextBox4.Text)
        Dim desc As String = TextBox3.Text
        Dim categoriaId As Integer = Convert.ToInt32(ComboBox1.SelectedValue)

        Dim cadena As String = "insert into products(nombre_producto,cantidad,precio,descripcion,category_id ) values ('" & nombre & "'," & cantidad & ", " & precio & ", '" & desc & "', " & categoriaId & ")"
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

        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Por favor selecciona una categoría.")
            ComboBox1.Focus()
            Exit Sub
        End If
        Dim comando = New SqlCommand(cadena, conexion)
        comando.ExecuteNonQuery()
        MessageBox.Show("Los datos se guardaron correctamente")
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox4.Text = ""
        TextBox3.Text = ""

        CargarProductosEnDataGridView()
        conexion.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
        Dim nombreCategoria As String = TextBox5.Text
        conexion.Open()

        Dim cadena As String = "insert into categories(nombre_categoria) values ('" & nombreCategoria & "')"

        If String.IsNullOrWhiteSpace(TextBox5.Text) Then
            MessageBox.Show("Por favor ingresa el nombre de la categoria.")
            TextBox5.Focus()
            Exit Sub
        End If
        Dim comando = New SqlCommand(cadena, conexion)
        comando.ExecuteNonQuery()
        conexion.Close()

        CargarCategorias()
        MostrarCategoriasEnDataGridView()
        MessageBox.Show("Los datos se guardaron correctamente")

        TextBox5.Text = ""

    End Sub

    Private Sub CargarCategorias()
        Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
        Dim consulta As String = "SELECT id, nombre_categoria FROM categories"
        Dim comando As New SqlCommand(consulta, conexion)
        Dim adaptador As New SqlDataAdapter(comando)
        Dim tabla As New DataTable()

        adaptador.Fill(tabla)

        ComboBox1.DisplayMember = "nombre_categoria"
        ComboBox1.ValueMember = "id"
        ComboBox1.DataSource = tabla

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

    Private Sub MostrarCategoriasEnDataGridView()
        Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
        Dim consulta As String = "SELECT id, nombre_categoria FROM categories"
        Dim adaptador As New SqlDataAdapter(consulta, conexion)
        Dim tabla As New DataTable()
        adaptador.Fill(tabla)

        formularioPadre.DataGridView2.DataSource = tabla
    End Sub


    Private Sub TextBox4_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox4.KeyPress
        If Not Char.IsControl(e.KeyChar) And Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub


    Private Sub TextBox2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox2.KeyPress
        If Not Char.IsControl(e.KeyChar) And Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub


End Class