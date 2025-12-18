Imports MySql.Data.MySqlClient

Public Class Form1

    Private ReadOnly connStr As String =
        "server=localhost;user=root;password=root;database=library_db"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvBooks.AllowUserToAddRows = False
        dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        txtId.ReadOnly = True
        LoadBooks()
    End Sub

    Private Sub LoadBooks()
        Try
            Using conn As New MySqlConnection(connStr)
                Dim query As String =
                "SELECT id, title, author, category, availability FROM books WHERE is_deleted = 0"

                Dim dt As New DataTable()

                Using adapter As New MySqlDataAdapter(query, conn)
                    adapter.Fill(dt)
                End Using

                dgvBooks.DataSource = Nothing
                dgvBooks.DataSource = dt
                dgvBooks.Refresh()

            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtTitle.Text = "" Or txtAuthor.Text = "" Or txtCategory.Text = "" Or txtAvailability.Text = "" Then
            MessageBox.Show("All fields are required.")
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                Dim query As String =
                "INSERT INTO books (title, author, category, availability, is_deleted)
                 VALUES (@title, @author, @category, @availability, 0)"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@author", txtAuthor.Text)
                    cmd.Parameters.AddWithValue("@category", txtCategory.Text)
                    cmd.Parameters.AddWithValue("@availability", txtAvailability.Text)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Book added successfully.")
            ClearFields()
            LoadBooks()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtId.Text = "" Then
            MessageBox.Show("Select a record first.")
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                Dim query As String =
                    "UPDATE books SET title=@title, author=@author, category=@category, availability=@availability WHERE id=@id"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@author", txtAuthor.Text)
                    cmd.Parameters.AddWithValue("@category", txtCategory.Text)
                    cmd.Parameters.AddWithValue("@availability", txtAvailability.Text)
                    cmd.Parameters.AddWithValue("@id", Integer.Parse(txtId.Text))

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Book updated.")
            ClearFields()
            LoadBooks()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If txtId.Text = "" Then
            MessageBox.Show("Select a record first.")
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                Dim query As String =
                    "UPDATE books SET is_deleted = 1 WHERE id=@id"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", Integer.Parse(txtId.Text))

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Book deleted.")
            ClearFields()
            LoadBooks()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadBooks()
    End Sub

    Private Sub dgvBooks_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBooks.CellClick
        If e.RowIndex >= 0 Then
            txtId.Text = dgvBooks.Rows(e.RowIndex).Cells("id").Value.ToString()
            txtTitle.Text = dgvBooks.Rows(e.RowIndex).Cells("title").Value.ToString()
            txtAuthor.Text = dgvBooks.Rows(e.RowIndex).Cells("author").Value.ToString()
            txtCategory.Text = dgvBooks.Rows(e.RowIndex).Cells("category").Value.ToString()
            txtAvailability.Text = dgvBooks.Rows(e.RowIndex).Cells("availability").Value.ToString()
        End If
    End Sub

    Private Sub ClearFields()
        txtId.Clear()
        txtTitle.Clear()
        txtAuthor.Clear()
        txtCategory.Clear()
        txtAvailability.Clear()
    End Sub

End Class
