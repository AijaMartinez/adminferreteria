Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form2
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            Button1.Image = New Bitmap(My.Resources.agregar, New Size(Button1.Width, Button1.Height))
            Button1.ImageAlign = ContentAlignment.MiddleCenter
            Button1.Text = ""

            Button2.Image = New Bitmap(My.Resources.editar, New Size(Button2.Width, Button2.Height))
            Button2.ImageAlign = ContentAlignment.MiddleCenter
            Button2.Text = ""

            Button3.Image = New Bitmap(My.Resources.eliminar, New Size(Button3.Width, Button3.Height))
            Button3.ImageAlign = ContentAlignment.MiddleCenter
            Button3.Text = ""

            Button5.Image = New Bitmap(My.Resources.logout, New Size(Button3.Width, Button3.Height))
            Button5.ImageAlign = ContentAlignment.MiddleCenter
            Button5.Text = ""




        Catch ex As Exception
            MessageBox.Show("Error al cargar las imágenes: " & ex.Message)
        End Try
        CargarProductosEnDataGridView()
        MostrarCategoriasEnDataGridView()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frm3 As New Form3(Me)
        frm3.Show()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim frm4 As New Form4(Me)
        frm4.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim frm5 As New Form5(Me)
        frm5.Show()
    End Sub


    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
        Dim comando As New SqlCommand()
        comando.Connection = conexion

        Dim textoBusqueda As String = TextBox1.Text.Trim()

        Dim consulta As String = "SELECT p.id, p.nombre_producto, p.cantidad, p.precio, p.descripcion, c.nombre_categoria " &
                             "FROM products p " &
                             "INNER JOIN categories c ON p.category_id = c.id " &
                             "WHERE p.id = @id OR p.nombre_producto LIKE @nombre"

        comando.CommandText = consulta
        comando.Parameters.AddWithValue("@id", If(IsNumeric(textoBusqueda), Convert.ToInt32(textoBusqueda), -1))
        comando.Parameters.AddWithValue("@nombre", "%" & textoBusqueda & "%")

        Dim adaptador As New SqlDataAdapter(comando)
        Dim tabla As New DataTable()

        adaptador.Fill(tabla)
        DataGridView1.DataSource = tabla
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

        DataGridView1.DataSource = tabla
    End Sub

    Private Sub MostrarCategoriasEnDataGridView()
        Dim conexion As New SqlConnection("Server=LAPTOP-DNV18UKR\SQLEXPRESS;Database=base_ferreteria;Integrated Security=True")
        Dim consulta As String = "SELECT id, nombre_categoria FROM categories"
        Dim adaptador As New SqlDataAdapter(consulta, conexion)
        Dim tabla As New DataTable()
        adaptador.Fill(tabla)

        DataGridView2.DataSource = tabla
    End Sub

End Class
