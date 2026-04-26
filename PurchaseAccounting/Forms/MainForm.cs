using System;
using System.Windows.Forms;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class MainForm : Form
    {
        private readonly IAuthService _authService;
        private readonly IPurchaseService _purchaseService;

        public MainForm(IAuthService authService, IPurchaseService purchaseService)
        {
            InitializeComponent();
            ConfigureDataGridView();
            _authService = authService;
            _purchaseService = purchaseService;

            var user = _authService.GetCurrentUser();
            this.Text = $"Учет закупок - {user?.FullName} ({user?.Role})";

            LoadData();
        }

        private void LoadData()
        {
            var purchases = _purchaseService.GetAllViewModels();
            dgvPurchases.DataSource = null;
            dgvPurchases.DataSource = purchases;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            _authService.Logout();
            Application.Restart();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var referenceService = new ReferenceService();
            var purchaseService = _purchaseService;
            using (var form = new PurchaseForm(purchaseService, referenceService, _authService))
            {
                var result = form.ShowDialog();
                if (result == DialogResult.OK || result == DialogResult.Retry)
                {
                    LoadData();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPurchases.CurrentRow == null)
            {
                MessageBox.Show("Выберите закупку для редактирования", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = (int)dgvPurchases.CurrentRow.Cells["Id"].Value;
            var referenceService = new ReferenceService();
            var purchaseService = _purchaseService;
            using (var form = new PurchaseForm(purchaseService, referenceService, _authService, id))
            {
                var result = form.ShowDialog();
                if (result == DialogResult.OK || result == DialogResult.Retry)
                {
                    LoadData();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPurchases.CurrentRow == null)
            {
                MessageBox.Show("Выберите закупку для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = (int)dgvPurchases.CurrentRow.Cells["Id"].Value;
            var result = MessageBox.Show("Удалить выбранную закупку?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _purchaseService.Delete(id);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Формирование отчета (будет реализовано)", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            var user = _authService.GetCurrentUser();
            if (user?.Role != "Admin")
            {
                MessageBox.Show("Доступ запрещён. Требуются права администратора.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var referenceService = new ReferenceService();
            var purchaseService = _purchaseService;
            var adminForm = new AdminForm(referenceService, purchaseService);
            adminForm.ShowDialog();
        }
    }
}