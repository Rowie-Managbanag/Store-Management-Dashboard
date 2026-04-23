using System;
using System.Windows.Forms;
using StarBuko.Data;
using StarBuko.Data.Repositories;
using StarBuko.Services;
using System.IO;

namespace StarBuko
{
    public partial class LoginForm : Form
    {
        private IUserRepository _userRepository;

        public LoginForm()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                var json = File.ReadAllText(configPath);

                var connectionStringStart = json.IndexOf("\"DefaultConnection\": \"") + "\"DefaultConnection\": \"".Length;
                var connectionStringEnd = json.IndexOf("\"", connectionStringStart);
                var connectionString = json.Substring(connectionStringStart, connectionStringEnd - connectionStringStart);

                var dbContext = new DatabaseContext(connectionString);
                _userRepository = new UserRepository(dbContext);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            textBoxPassword.UseSystemPasswordChar = true;
            buttonLogin.Click += ButtonLogin_Click;
        }

        private async void ButtonLogin_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var isValid = await _userRepository.ValidateUserAsync(username, password);

                if (isValid)
                {
                    var user = await _userRepository.GetUserByUsernameAsync(username);
                    AuthenticationService.Login(user.UserId, user.Username, user.FullName, user.Role);

                    MessageBox.Show($"Welcome, {user.FullName}!", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Form1 mainForm = new Form1();
                    mainForm.Show();
                    
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBoxPassword.Clear();
                    textBoxUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}