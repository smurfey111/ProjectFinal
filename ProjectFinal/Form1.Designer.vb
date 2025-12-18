<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtId = New TextBox()
        txtTitle = New TextBox()
        txtAuthor = New TextBox()
        txtCategory = New TextBox()
        txtAvailability = New TextBox()
        btnAdd = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnLoad = New Button()
        dgvBooks = New DataGridView()
        Label1 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label2 = New Label()
        CType(dgvBooks, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtId
        ' 
        txtId.Location = New Point(136, 95)
        txtId.Name = "txtId"
        txtId.ReadOnly = True
        txtId.Size = New Size(192, 27)
        txtId.TabIndex = 0
        ' 
        ' txtTitle
        ' 
        txtTitle.Location = New Point(136, 138)
        txtTitle.Name = "txtTitle"
        txtTitle.Size = New Size(192, 27)
        txtTitle.TabIndex = 1
        ' 
        ' txtAuthor
        ' 
        txtAuthor.Location = New Point(136, 183)
        txtAuthor.Name = "txtAuthor"
        txtAuthor.Size = New Size(192, 27)
        txtAuthor.TabIndex = 2
        ' 
        ' txtCategory
        ' 
        txtCategory.Location = New Point(136, 226)
        txtCategory.Name = "txtCategory"
        txtCategory.Size = New Size(192, 27)
        txtCategory.TabIndex = 3
        ' 
        ' txtAvailability
        ' 
        txtAvailability.Location = New Point(136, 273)
        txtAvailability.Name = "txtAvailability"
        txtAvailability.Size = New Size(192, 27)
        txtAvailability.TabIndex = 4
        ' 
        ' btnAdd
        ' 
        btnAdd.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnAdd.Location = New Point(125, 337)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(134, 34)
        btnAdd.TabIndex = 5
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnUpdate.Location = New Point(281, 337)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(134, 34)
        btnUpdate.TabIndex = 6
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnDelete.Location = New Point(438, 337)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(134, 34)
        btnDelete.TabIndex = 7
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnLoad
        ' 
        btnLoad.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnLoad.Location = New Point(595, 337)
        btnLoad.Name = "btnLoad"
        btnLoad.Size = New Size(134, 34)
        btnLoad.TabIndex = 8
        btnLoad.Text = "Load"
        btnLoad.UseVisualStyleBackColor = True
        ' 
        ' dgvBooks
        ' 
        dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBooks.Location = New Point(334, 87)
        dgvBooks.Name = "dgvBooks"
        dgvBooks.RowHeadersWidth = 51
        dgvBooks.Size = New Size(464, 233)
        dgvBooks.TabIndex = 9
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Showcard Gothic", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(136, 22)
        Label1.Name = "Label1"
        Label1.Size = New Size(467, 43)
        Label1.TabIndex = 10
        Label1.Text = "Library Book Inventory"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(51, 141)
        Label3.Name = "Label3"
        Label3.Size = New Size(79, 20)
        Label3.TabIndex = 12
        Label3.Text = "Enter Title:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(35, 186)
        Label4.Name = "Label4"
        Label4.Size = New Size(95, 20)
        Label4.TabIndex = 13
        Label4.Text = "Enter Author:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(20, 229)
        Label5.Name = "Label5"
        Label5.Size = New Size(110, 20)
        Label5.TabIndex = 14
        Label5.Text = "Enter Category:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(6, 280)
        Label6.Name = "Label6"
        Label6.Size = New Size(124, 20)
        Label6.TabIndex = 15
        Label6.Text = "Enter Availability:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(57, 98)
        Label2.Name = "Label2"
        Label2.Size = New Size(73, 20)
        Label2.TabIndex = 16
        Label2.Text = "ID (Auto):"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(800, 450)
        Controls.Add(Label2)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(dgvBooks)
        Controls.Add(btnLoad)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(txtAvailability)
        Controls.Add(txtCategory)
        Controls.Add(txtAuthor)
        Controls.Add(txtTitle)
        Controls.Add(txtId)
        Name = "Form1"
        Text = "Form1"
        CType(dgvBooks, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtId As TextBox
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents txtAuthor As TextBox
    Friend WithEvents txtCategory As TextBox
    Friend WithEvents txtAvailability As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnLoad As Button
    Friend WithEvents dgvBooks As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label2 As Label

End Class
