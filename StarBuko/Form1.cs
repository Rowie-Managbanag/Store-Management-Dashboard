using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using StarBuko.Data;
using StarBuko.Data.Repositories;
using StarBuko.Services;
using StarBuko.Models.Domain;

namespace StarBuko
{
    public partial class Form1 : Form
    {
        private decimal totalAmount = 0;
        private List<Product> products;
        private List<CartItem> cartItems = new List<CartItem>();
        private List<TextBoxWithLabel> productControls;
        private IProductRepository _productRepository;
        private ITransactionRepository _transactionRepository;
        private Label labelWelcome;
        private Button buttonLogout;
        private Button buttonNewProduct;
        private Panel productScrollPanel;

        public Form1()
        {
            try
            {
                InitializeComponent();
                InitializeDatabase();
                SetupUIElements();

                dataGridView1.RowHeadersVisible = false;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
                dataGridView1.AllowUserToAddRows = false;

                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 9, FontStyle.Bold);

                dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
                dataGridView1.DefaultCellStyle.BackColor = Color.White;

                if (dataGridView1.Columns.Contains("Qty"))
                    dataGridView1.Columns["Qty"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                if (dataGridView1.Columns.Contains("Price"))
                {
                    dataGridView1.Columns["Price"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dataGridView1.Columns["Price"].DefaultCellStyle.Format = "N2";
                }

                if (dataGridView1.Columns.Contains("TotalPrice"))
                {
                    dataGridView1.Columns["TotalPrice"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dataGridView1.Columns["TotalPrice"].DefaultCellStyle.Format = "N2";
                }

                productControls = new List<TextBoxWithLabel>();

                productScrollPanel = new Panel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor = Color.FromArgb(3, 53, 44)
                };

                splitContainer1.Panel1.Controls.Clear();
                splitContainer1.Panel1.Controls.Add(productScrollPanel);

                textBox1.TextChanged += (s, e) => CalculateChange();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Form1 initialization error: {ex.Message}\n\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void InitializeDatabase()
        {
            try
            {
                var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

                if (!File.Exists(configPath))
                {
                    throw new FileNotFoundException($"appsettings.json not found at: {configPath}");
                }

                var json = File.ReadAllText(configPath);
                var connectionStringStart = json.IndexOf("\"DefaultConnection\": \"") + "\"DefaultConnection\": \"".Length;
                var connectionStringEnd = json.IndexOf("\"", connectionStringStart);
                var connectionString = json.Substring(connectionStringStart, connectionStringEnd - connectionStringStart);

                var dbContext = new DatabaseContext(connectionString);
                _productRepository = new ProductRepository(dbContext);
                _transactionRepository = new TransactionRepository(dbContext);

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupUIElements()
        {
            var controlsToRemove = panelTopBar.Controls.Cast<Control>()
                .Where(c => c.Name != "label1" && c.Name != "button1")
                .ToList();
            foreach (var control in controlsToRemove)
            {
                panelTopBar.Controls.Remove(control);
            }

            Button buttonSaveTransaction = new Button
            {
                Text = "Save Transaction",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 167, 69),
                Location = new Point(12, 40),
                Size = new Size(110, 35),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            buttonSaveTransaction.Click += (s, e) => SaveTransaction();
            panelTopBar.Controls.Add(buttonSaveTransaction);

            if (AuthenticationService.IsAdministrator)
            {
                buttonNewProduct = new Button
                {
                    Text = "Add New Product",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(40, 167, 69),
                    Location = new Point(127, 40),
                    Size = new Size(120, 35),
                    FlatStyle = FlatStyle.Flat,
                    FlatAppearance = { BorderSize = 0 }
                };
                buttonNewProduct.Click += (s, e) => OpenProductManagement();
                panelTopBar.Controls.Add(buttonNewProduct);
            }

            if (AuthenticationService.IsAdministrator)
            {
                Button buttonManageUsers = new Button
                {
                    Text = "Manage Users",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.Black,
                    BackColor = Color.FromArgb(255, 193, 7),
                    Location = new Point(252, 40),
                    Size = new Size(110, 35),
                    FlatStyle = FlatStyle.Flat,
                    FlatAppearance = { BorderSize = 0 }
                };
                buttonManageUsers.Click += (s, e) => OpenUserManagement();
                panelTopBar.Controls.Add(buttonManageUsers);
            }

            if (AuthenticationService.IsAdministrator)
            {
                Button buttonGenerateReport = new Button
                {
                    Text = "Generate Report",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(0, 123, 255),
                    Location = new Point(367, 40),
                    Size = new Size(115, 35),
                    FlatStyle = FlatStyle.Flat,
                    FlatAppearance = { BorderSize = 0 }
                };
                buttonGenerateReport.Click += (s, e) => OpenAllOrdersReport();
                panelTopBar.Controls.Add(buttonGenerateReport);
            }

            Button buttonAddNewTransaction = new Button
            {
                Text = "Add New Transaction",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(108, 117, 125),
                Location = new Point(900, 40),
                Size = new Size(135, 35),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            buttonAddNewTransaction.Click += (s, e) => ClearCart();
            panelTopBar.Controls.Add(buttonAddNewTransaction);

            buttonLogout = new Button
            {
                Text = "Logout",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(220, 53, 69),
                Location = new Point(1045, 40),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            buttonLogout.Click += (s, e) => ButtonLogout_Click(null, null);
            panelTopBar.Controls.Add(buttonLogout);

            labelWelcome = new Label
            {
                Text = $"Welcome, {AuthenticationService.CurrentFullName}!",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(12, 9),
                Size = new Size(260, 25),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(3, 53, 44)
            };
            panelTopBar.Controls.Add(labelWelcome);
            panelTopBar.Controls.SetChildIndex(labelWelcome, 0);
        }

        private async void LoadProducts()
        {
            try
            {
                products = await _productRepository.GetAllProductsAsync();

                productScrollPanel.Controls.Clear();
                productControls.Clear();

                int colCount = 3;
                int rowCount = (int)Math.Ceiling((double)products.Count / colCount);

                TableLayoutPanel layoutPanel = new TableLayoutPanel
                {
                    ColumnCount = colCount,
                    RowCount = rowCount,
                    Dock = DockStyle.Top,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    BackColor = Color.FromArgb(3, 53, 44),
                    Padding = new Padding(8)
                };

                for (int c = 0; c < colCount; c++)
                {
                    layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
                }

                for (int r = 0; r < rowCount; r++)
                {
                    layoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                }

                for (int i = 0; i < products.Count; i++)
                {
                    var product = products[i];
                    var control = new TextBoxWithLabel
                    {
                        Width = 116,
                        Height = 200,
                        Margin = new Padding(8)
                    };

                    control.TextBoxName = product.ProductName;
                    control.TextBoxPrice = $"₱ {product.Price:N2}";

                    var image = GetImageFromResources(product.ImagePath);
                    if (image != null)
                        control.ProductImage = image;

                    productControls.Add(control);

                    control.ProductClicked -= ProductControl_Clicked;
                    control.ProductClicked += ProductControl_Clicked;

                    int col = i % colCount;
                    int row = i / colCount;
                    layoutPanel.Controls.Add(control, col, row);
                }

                productScrollPanel.Controls.Add(layoutPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProductControl_Clicked(object sender, EventArgs e)
        {
            var control = sender as TextBoxWithLabel;
            if (control != null)
            {
                var product = products.FirstOrDefault(p => p.ProductName == control.TextBoxName);
                if (product != null)
                {
                    AddProductToCart(product.ProductName, product.Price, product.ProductId);
                }
            }
        }

        private Image GetImageFromResources(string resourceName)
        {
            try
            {
                return (Image)Properties.Resources.ResourceManager.GetObject(resourceName) 
                    ?? Properties.Resources.chocolate_chip;
            }
            catch
            {
                return null;
            }
        }

        public DialogResult ShowSizeSelectionPopup(out string size)
        {
            size = null;
            var dialog = new SizeSelectionDialog();
            var result = dialog.ShowDialog(this);

            size = dialog.SelectedSize;
            dialog.Dispose();

            return result;
        }

        private void AddProductToCart(string productName, decimal basePrice, int productId)
        {
            var result = ShowSizeSelectionPopup(out string size);

            if (size == null)
                return;

            decimal priceWithSize = basePrice;
            if (size == "Grande")
                priceWithSize += 20;
            else if (size == "Venti")
                priceWithSize += 30;

            var existingItem = cartItems.FirstOrDefault(c => c.ProductName == productName && c.Size == size);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cartItems.Add(new CartItem
                {
                    ProductName = productName,
                    Size = size,
                    Quantity = 1,
                    Price = priceWithSize,
                    ProductId = productId
                });
            }

            RefreshDataGridView();
            UpdateTotalAmount();
        }

        private void RefreshDataGridView()
        {
            dataGridView1.Rows.Clear();

            foreach (var item in cartItems)
            {
                dataGridView1.Rows.Add(
                    $"{item.ProductName} ({item.Size})",  
                    item.Quantity,                         
                    item.Price.ToString("F2"),             
                    item.Total.ToString("F2")              
                );
            }
        }

        private void UpdateTotalAmount()
        {
            totalAmount = cartItems.Sum(item => item.Total);
            label5.Text = "₱ " + totalAmount.ToString("F2");
            CalculateChange();
        }

        private void CalculateChange()
        {
            if (decimal.TryParse(textBox1.Text, out decimal amountTendered))
            {
                decimal change = amountTendered - totalAmount;
                label6.Text = "₱ " + change.ToString("F2");
            }
            else
            {
                label6.Text = "₱ 0.00";
            }
        }

        private void ClearCart()
        {
            cartItems.Clear();
            dataGridView1.Rows.Clear();
            totalAmount = 0;
            label5.Text = "₱ 0.00";
            textBox1.Clear();
            label6.Text = "₱ 0.00";
        }

        private async void SaveTransaction()
        {
            try
            {
                if (cartItems.Count == 0)
                {
                    MessageBox.Show("Cart is empty. Add items before completing transaction.", "Information");
                    return;
                }

                if (!decimal.TryParse(textBox1.Text, out decimal amountTendered))
                {
                    MessageBox.Show("Please enter a valid amount tendered.", "Validation");
                    return;
                }

                if (amountTendered < totalAmount)
                {
                    MessageBox.Show("Amount tendered is less than total amount.", "Validation");
                    return;
                }

                var transaction = new Transaction
                {
                    UserId = AuthenticationService.CurrentUserId,
                    TotalAmount = totalAmount,
                    AmountTendered = amountTendered,
                    ChangeAmount = amountTendered - totalAmount,
                    TransactionDate = DateTime.Now
                };

                int transactionId = await _transactionRepository.AddTransactionAsync(transaction);

                foreach (var item in cartItems)
                {
                    await _transactionRepository.AddTransactionItemAsync(new TransactionItem
                    {
                        TransactionId = transactionId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Size = item.Size,
                        UnitPrice = item.Price,
                        TotalPrice = item.Total
                    });
                }

                MessageBox.Show("Transaction saved successfully!", "Success");
                PrintTransactionReceipt(transactionId);
                ClearCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving transaction: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void ButtonLogout_Click(object sender, EventArgs e)
        {
            AuthenticationService.Logout();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveTransaction();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenAllOrdersReport();
        }

        private void OpenProductManagement()
        {
            ProductManagementForm productForm = new ProductManagementForm();
            productForm.ShowDialog();
            Form1_Load(null, null);
        }

        private void OpenUserManagement()
        {
            UserManagementForm userForm = new UserManagementForm();
            userForm.ShowDialog();
        }

        private void OpenAllOrdersReport()
        {
            try
            {
                var reportForm = new AllOrdersReportForm(_productRepository, 
                    GetUserRepository(), _transactionRepository);
                reportForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void PrintTransactionReceipt(int transactionId)
        {
            try
            {
                var receiptForm = new TransactionReceiptForm(transactionId, _transactionRepository, 
                    GetUserRepository(), _productRepository);
                receiptForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing receipt: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private IUserRepository GetUserRepository()
        {
            try
            {
                var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                if (!File.Exists(configPath))
                {
                    throw new FileNotFoundException($"appsettings.json not found at: {configPath}");
                }

                var json = File.ReadAllText(configPath);
                var connectionStringStart = json.IndexOf("\"DefaultConnection\": \"") + "\"DefaultConnection\": \"".Length;
                var connectionStringEnd = json.IndexOf("\"", connectionStringStart);
                var connectionString = json.Substring(connectionStringStart, connectionStringEnd - connectionStringStart);

                var dbContext = new DatabaseContext(connectionString);
                return new UserRepository(dbContext);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing user repository: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}
