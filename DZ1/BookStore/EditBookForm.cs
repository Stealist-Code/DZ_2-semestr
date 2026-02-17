using System;
using System.Windows.Forms;

namespace BookStore
{
    public partial class EditBookForm : Form
    {
        public string NameBook;
        public string Author;
        public string Genre;
        public EditBookForm()
        {
            InitializeComponent();
        }

        public bool DataFromTextBox(out string namebook, out string author, out string genre, out bool discount)
        {
            namebook = textBoxName.Text;
            author = textBoxAuthor.Text;
            genre = textBoxGenre.Text;
            discount = radioButtonTrue.Checked;
            if (string.IsNullOrEmpty(textBoxAuthor.Text) || string.IsNullOrEmpty(textBoxName.Text) || string.IsNullOrEmpty(textBoxGenre.Text))
            {
                return false;
            }
            return true;
        }
    }
}
