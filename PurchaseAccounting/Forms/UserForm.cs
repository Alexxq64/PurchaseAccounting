using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using PurchaseAccounting.Models;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class UserForm : Form
    {
        private readonly IReferenceService _referenceService;
        private readonly int? _userId;
        private User _user;

        public UserForm(IReferenceService referenceService, int? userId = null)
        {
            InitializeComponent();
            _referenceService = referenceService;
            _userId = userId;

            if (userId.HasValue)
            {
                this.Text = "Редактирование пользователя";
                LoadData();
            }
            else
            {
                this.Text = "Добавление пользователя";
                _user = new User { IsActive = true };
            }
        }

        private void LoadData()
        {
            _user = _referenceService.GetUserById(_userId.Value);
            if (_user != null)
            {
                txtUsername.Text = _user.Username;
                txtUsername.ReadOnly = true;
                txtFullName.Text = _user.FullName;
                cboRole.SelectedItem = _user.Role;
                chkActive.Checked = _user.IsActive;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullName = txtFullName.Text.Trim();
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Введите ФИО", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _user.Username = username;
            _user.FullName = fullName;
            _user.Role = cboRole.SelectedItem?.ToString() ?? "User";
            _user.IsActive = chkActive.Checked;

            if (!_userId.HasValue)
            {
                string password = txtPassword.Text;
                if (string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _user.PasswordHash = HashPassword(password);
            }
            else
            {
                string newPassword = txtPassword.Text;
                if (!string.IsNullOrEmpty(newPassword))
                {
                    _user.PasswordHash = HashPassword(newPassword);
                }
            }

            try
            {
                if (_userId.HasValue)
                    _referenceService.UpdateUser(_user);
                else
                    _referenceService.AddUser(_user);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hash).ToLower();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}