using System;
using System.Windows.Forms;

namespace ProductManager
{
    public partial class ProductForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название!");
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Неверная цена!");
                return;
            }

            db.AddProduct(txtName.Text, price, txtCategory.Text);
            LoadData();
            ClearFields();
        }

        private void LoadData()
        {
            dataGridView1.DataSource = db.GetProducts();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtCategory.Clear();
        }
    }
}