using System;
using System.Collections.Generic;
using System.Windows.Forms;
using StarBuko.Data;
using StarBuko.Data.Repositories;
using StarBuko.Models.Domain;

namespace StarBuko
{
    public partial class UserManagementForm : Form
    {
        private IUserRepository _userRepository;
        private List<User> users;
        private User selectedUser;

        public UserManagementForm()
        {
            InitializeComponent();
            InitializeDatabase();
            LoadUsers();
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
                _userRepository = new UserRepository(dbContext);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadUsers()
        {
            try
            {
                users = await _userRepository.GetAllUsersAsync();
                RefreshUserList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshUserList()
        {
            listBoxUsers.Items.Clear();
            foreach (var user in users)
            {
                listBoxUsers.Items.Add($"{user.Username} - {user.FullName} ({user.Role})");
            }
        }

        private void listBoxUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedIndex >= 0)
            {
                selectedUser = users[listBoxUsers.SelectedIndex];
                textBoxUsername.Text = selectedUser.Username;
                textBoxPassword.Text = selectedUser.Password;
                textBoxFullName.Text = selectedUser.FullName;
                comboBoxRole.SelectedItem = selectedUser.Role;
                checkBoxIsActive.Checked = selectedUser.IsActive;
            }
        }

        private async void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxUsername.Text) || string.IsNullOrEmpty(textBoxPassword.Text) || string.IsNullOrEmpty(textBoxFullName.Text))
            {
                MessageBox.Show("Username, password, and full name are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newUser = new User
                {
                    Username = textBoxUsername.Text.Trim(),
                    Password = textBoxPassword.Text,
                    FullName = textBoxFullName.Text.Trim(),
                    Role = comboBoxRole.SelectedItem?.ToString() ?? "Cashier",
                    IsActive = checkBoxIsActive.Checked
                };

                var result = await _userRepository.AddUserAsync(newUser);

                if (result > 0)
                {
                    MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonEdit_Click(object sender, EventArgs e)
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Please select a user to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(textBoxUsername.Text) || string.IsNullOrEmpty(textBoxPassword.Text) || string.IsNullOrEmpty(textBoxFullName.Text))
            {
                MessageBox.Show("Username, password, and full name are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                selectedUser.Username = textBoxUsername.Text.Trim();
                selectedUser.Password = textBoxPassword.Text;
                selectedUser.FullName = textBoxFullName.Text.Trim();
                selectedUser.Role = comboBoxRole.SelectedItem?.ToString() ?? "Cashier";
                selectedUser.IsActive = checkBoxIsActive.Checked;

                bool success = await _userRepository.UpdateUserAsync(selectedUser);

                if (success)
                {
                    MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Please select a user to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete '{selectedUser.Username}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = await _userRepository.DeleteUserAsync(selectedUser.UserId);

                    if (success)
                    {
                        MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadUsers();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            textBoxUsername.Clear();
            textBoxPassword.Clear();
            textBoxFullName.Clear();
            comboBoxRole.SelectedIndex = 0;
            checkBoxIsActive.Checked = true;
            selectedUser = null;
            listBoxUsers.SelectedIndex = -1;
        }
    }
}
