Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form2
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Imagen para Button1
            Dim original1 As Image = Image.FromFile("C:\Users\PC- 8\Downloads\carpinteria.png")
            Dim nueva1 As New Bitmap(original1, New Size(Button1.Width, Button1.Height))
            Button1.Image = nueva1
            Button1.ImageAlign = ContentAlignment.MiddleCenter
            Button1.Text = ""

            ' Imagen para Button2
            Dim original2 As Image = Image.FromFile("C:\Users\PC- 8\Downloads\—Pngtree—carpenter square and pencil vector_12787179.jpg")
            Dim nueva2 As New Bitmap(original2, New Size(Button2.Width, Button2.Height))
            Button2.Image = nueva2
            Button2.ImageAlign = ContentAlignment.MiddleCenter
            Button2.Text = ""

            ' Imagen para Button3
            Dim original3 As Image = Image.FromFile("C:\Users\PC- 8\Downloads\delete_3625005.png")
            Dim nueva3 As New Bitmap(original3, New Size(Button3.Width, Button3.Height))
            Button3.Image = nueva3
            Button3.ImageAlign = ContentAlignment.MiddleCenter
            Button3.Text = ""



        Catch ex As Exception
            MessageBox.Show("Error al cargar las imágenes: " & ex.Message)
        End Try
        CargarProductosEnDataGridView()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frm3 As New Form3(Me)
        frm3.Show()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim frm4 As New Form4()
        frm4.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim frm5 As New Form5()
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
End Class
