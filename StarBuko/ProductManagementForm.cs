using System;
using System.Collections.Generic;
using System.Windows.Forms;
using StarBuko.Data;
using StarBuko.Data.Repositories;
using StarBuko.Models.Domain;

namespace StarBuko
{
    public partial class ProductManagementForm : Form
    {
        private IProductRepository _productRepository;
        private List<Product> products;
        private Product selectedProduct;

        public ProductManagementForm()
        {
            InitializeComponent();
            InitializeDatabase();
            LoadProducts();
        }

        private void InitializeDatabase()
        {
            try
            {
                var configPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                var json = System.IO.File.ReadAllText(configPath);

                var connectionStringStart = json.IndexOf("\"DefaultConnection\": \"") + "\"DefaultConnection\": \"".Length;
                var connectionStringEnd = json.IndexOf("\"", connectionStringStart);
                var connectionString = json.Substring(connectionStringStart, connectionStringEnd - connectionStringStart);

                var dbContext = new DatabaseContext(connectionString);
                _productRepository = new ProductRepository(dbContext);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadProducts()
        {
            try
            {
                products = await _productRepository.GetAllProductsAsync();
                RefreshProductList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshProductList()
        {
            listBoxProducts.Items.Clear();
            foreach (var product in products)
            {
                listBoxProducts.Items.Add($"{product.ProductName} - ₱{product.Price:F2}");
            }
        }

        private void listBoxProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxProducts.SelectedIndex >= 0)
            {
                selectedProduct = products[listBoxProducts.SelectedIndex];
                textBoxProductName.Text = selectedProduct.ProductName;
                textBoxPrice.Text = selectedProduct.Price.ToString();
                textBoxDescription.Text = selectedProduct.Description;
                textBoxImagePath.Text = selectedProduct.ImagePath;
                checkBoxIsActive.Checked = selectedProduct.IsActive;
            }
        }

        private async void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxProductName.Text) || string.IsNullOrEmpty(textBoxPrice.Text))
            {
                MessageBox.Show("Product name and price are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newProduct = new Product
                {
                    ProductName = textBoxProductName.Text.Trim(),
                    Price = decimal.Parse(textBoxPrice.Text),
                    Description = textBoxDescription.Text.Trim(),
                    ImagePath = textBoxImagePath.Text.Trim(),
                    IsActive = checkBoxIsActive.Checked
                };

                var result = await _productRepository.AddProductAsync(newProduct);

                if (result > 0)
                {
                    MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonEdit_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Please select a product to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(textBoxProductName.Text) || string.IsNullOrEmpty(textBoxPrice.Text))
            {
                MessageBox.Show("Product name and price are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                selectedProduct.ProductName = textBoxProductName.Text.Trim();
                selectedProduct.Price = decimal.Parse(textBoxPrice.Text);
                selectedProduct.Description = textBoxDescription.Text.Trim();
                selectedProduct.ImagePath = textBoxImagePath.Text.Trim();
                selectedProduct.IsActive = checkBoxIsActive.Checked;

                bool success = await _productRepository.UpdateProductAsync(selectedProduct);

                if (success)
                {
                    MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Please select a product to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete '{selectedProduct.ProductName}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = await _productRepository.DeleteProductAsync(selectedProduct.ProductId);

                    if (success)
                    {
                        MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadProducts();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            textBoxProductName.Clear();
            textBoxPrice.Clear();
            textBoxDescription.Clear();
            textBoxImagePath.Clear();
            checkBoxIsActive.Checked = true;
            selectedProduct = null;
            listBoxProducts.SelectedIndex = -1;
        }
    }
}
