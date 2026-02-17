using BookStore.Classes;
using System;
using System.Data;
using System.Windows.Forms;

namespace BookStore
{
    public partial class SearchForm : Form
    {
        Library library;

        public SearchForm()
        {
            library = new Library();

            InitializeComponent();
            comboBox_LoadData();

            comboBoxAuthor.SelectedIndexChanged += comboBoxAuthor_SelectedIndexChanged;
            comboBoxGenre.SelectedIndexChanged += comboBoxGenre_SelectedIndexChanged;
        }

        public SearchForm(Library libraryObject)
        {
            library = libraryObject;

            InitializeComponent();
            comboBox_LoadData();

            comboBoxAuthor.SelectedIndexChanged += comboBoxAuthor_SelectedIndexChanged;
            comboBoxGenre.SelectedIndexChanged += comboBoxGenre_SelectedIndexChanged;
        }

        private void comboBox_LoadData()
        {
            comboBoxAuthor.Items.Add("Все авторы");
            foreach (Author author in library.AuthorsDictionary.Values)
            {
                comboBoxAuthor.Items.Add(author.LastFirstName);
            }
            
            comboBoxGenre.Items.Add("Все жанры");
            foreach (Genre genre in library.GenresDictionary.Values)
            {
                comboBoxGenre.Items.Add(genre.Type);
            }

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

        private void comboBoxAuthor_SelectedIndexChanged(object sender, EventArgs e)
        {
            applyFilter();
        }

        private void comboBoxGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            applyFilter();
        }

        private void applyFilter()
        {
            long? authorId = null;
            long? genreId = null;

            string selectedAuthor = comboBoxAuthor.SelectedItem?.ToString() ?? "Все авторы";

            if (selectedAuthor != "Все авторы")
            {
                authorId = library.SearchAuthor(selectedAuthor);
                if (authorId == 0)
                {
                    MessageBox.Show("Такого автора нет");
                }
            }

            string selectedGenre = comboBoxGenre.SelectedItem?.ToString() ?? "Все жанры";

            if (selectedGenre != "Все жанры")
            {
                genreId = library.SearchGenre(selectedGenre);
                if (genreId == 0)
                {
                    MessageBox.Show("Такого жанра нет");
                }
            }

            filterBooks(authorId, genreId);
        }

        private void filterBooks(long? authorId, long? genreId)
        {
            DataTable table = new DataTable();

            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Author", typeof(string));
            table.Columns.Add("Genre", typeof(string));
            table.Columns.Add("Discount", typeof(bool));

            foreach (Book book in library.BooksList)
            {
                bool matchAuthor = !authorId.HasValue || book.AuthorId == authorId.Value;
                bool matchGenre = !genreId.HasValue || book.GenresId == genreId.Value;

                if (matchAuthor && matchGenre)
                {
                    table.Rows.Add(book.Id, book.NameBook, library.AuthorsDictionary[book.AuthorId].LastFirstName, library.GenresDictionary[book.GenresId].Type, book.Discount);
                }
            }

            dataGridView1.DataSource = table;
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
