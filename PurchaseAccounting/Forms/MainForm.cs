using System;
using System.Windows.Forms;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class MainForm : Form
    {
        private readonly IAuthService _authService;

        public MainForm(IAuthService authService)
        {
            InitializeComponent();
            _authService = authService;

            // Установка заголовка формы с именем пользователя
            var user = _authService.GetCurrentUser();
            this.Text = $"Учет закупок - {user?.FullName} ({user?.Role})";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            _authService.Logout();
            Application.Restart();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Добавление закупки (будет реализовано)", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Редактирование закупки (будет реализовано)", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Удаление закупки (будет реализовано)", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Формирование отчета (будет реализовано)", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Администрирование (будет реализовано)", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}