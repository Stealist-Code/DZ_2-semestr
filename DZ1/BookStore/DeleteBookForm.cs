using System;
using System.Windows.Forms;

namespace BookStore
{
    public partial class DeleteBookForm : Form
    {
        public string Id;

        public DeleteBookForm()
        {
            InitializeComponent();
        }

        public bool DataFromTextBox(out long id)
        {
            if (CheckTextBox())
            {
                id = Convert.ToInt32(textBoxId.Text);
                return true;
            }
            id = 0;
            return false;
        }

        public bool CheckTextBox()
        {
            if (string.IsNullOrEmpty(textBoxId.Text))
            {
                return false;
            }
            return true;
        }
    }
}
