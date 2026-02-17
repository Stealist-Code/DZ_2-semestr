using BookStore.Classes;
using System;
using System.Data;
using System.Windows.Forms;

namespace BookStore
{
    public partial class MainForm : Form
    {
        Library library = new Library();
        public MainForm()
        {
            InitializeComponent();
            mainForm_DataLoad();
        }

        private void mainForm_DataLoad()
        {
            library.ImportDataFromFile();

            DataTable table = new DataTable();

            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Author", typeof(string));
            table.Columns.Add("Genre", typeof(string));
            table.Columns.Add("Discount", typeof(bool));

            foreach (Book book in library.BooksList)
            {
                table.Rows.Add(book.Id, book.NameBook, library.AuthorsDictionary[book.AuthorId].LastFirstName, library.GenresDictionary[book.GenresId].Type, book.Discount);
            }

            dataGridView1.DataSource = table;
        }

        private void mainForm_Update()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Author", typeof(string));
            table.Columns.Add("Genre", typeof(string));
            table.Columns.Add("Discount", typeof(bool));

            foreach (Book book in library.BooksList)
            {
                table.Rows.Add(book.Id, book.NameBook, library.AuthorsDictionary[book.AuthorId].LastFirstName, library.GenresDictionary[book.GenresId].Type, book.Discount);
            }

            dataGridView1.DataSource = table;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                textBoxName.Text = selectedRow.Cells["Name"].Value.ToString();
                textBoxAuthor.Text = selectedRow.Cells["Author"].Value.ToString();
                textBoxGenre.Text = selectedRow.Cells["Genre"].Value.ToString();

                if (bool.TryParse(selectedRow.Cells["Discount"].Value.ToString(), out bool boolValueButton))
                {
                    if (boolValueButton)
                    {
                        radioButtonTrue.Checked = true;
                        radioButtonFalse.Checked = false;
                    }
                    else
                    {
                        radioButtonTrue.Checked = false;
                        radioButtonFalse.Checked = true;
                    }
                }
                return;
            }
        }

        private void изменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                int bookId = Convert.ToInt32(selectedRow.Cells["Id"].Value);

                EditBookForm editForm = new EditBookForm();
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    editForm.DataFromTextBox(out string namebook, out string author, out string genre, out bool discount);
                    library.ChangeBookList(bookId, namebook, author, genre, discount);
                    mainForm_Update();
                }
            }
        }

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddBookForm addForm = new AddBookForm();
            DialogResult ValueShowDialog = addForm.ShowDialog();
            if (ValueShowDialog == DialogResult.OK && addForm.DataFromTextBox(out string namebook, out string author, out string genre, out bool discount))
            {
                library.AddBookList(namebook, author, genre, discount);
                mainForm_Update();
            }
            else if (ValueShowDialog == DialogResult.OK & addForm.CheckTextBox() == false)
            {
                MessageBox.Show("Необходимо заполнить все поля.");
            }
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteBookForm delForm = new DeleteBookForm();
            DialogResult ValueShowDialog = delForm.ShowDialog();
            if (ValueShowDialog == DialogResult.OK && delForm.DataFromTextBox(out long id))
            {
                library.DeleteBookList(id);
                mainForm_Update();
            }
            else if (delForm.CheckTextBox() == false & ValueShowDialog == DialogResult.OK)
            {
                MessageBox.Show("Необходимо заполнить все поля.");
            }
        }

        private void найтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchForm searchForm = new SearchForm(library);
            searchForm.ShowDialog();
        }

        private void выйтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
