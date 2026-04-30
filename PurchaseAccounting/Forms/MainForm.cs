using PurchaseAccounting.Models;
using PurchaseAccounting.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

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
            dgvPurchases.DataSource = purchases.ToList();

            dgvPurchases.Tag = null;
            dgvPurchases.Refresh();
        }


        private void dgvPurchases_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var column = dgvPurchases.Columns[e.ColumnIndex];
            var data = (List<PurchaseViewModel>)dgvPurchases.DataSource;

            if (data == null) return;

            // Определяем направление сортировки
            var direction = ListSortDirection.Ascending;
            if (dgvPurchases.Tag?.ToString() == column.Name)
            {
                direction = ListSortDirection.Descending;
            }

            // Сортируем данные
            var sorted = new List<PurchaseViewModel>(data);
            var property = typeof(PurchaseViewModel).GetProperty(column.DataPropertyName);

            if (property != null)
            {
                if (direction == ListSortDirection.Ascending)
                    sorted = sorted.OrderBy(p => property.GetValue(p, null)).ToList();
                else
                    sorted = sorted.OrderByDescending(p => property.GetValue(p, null)).ToList();
            }

            dgvPurchases.DataSource = null;
            dgvPurchases.DataSource = sorted;

            // Запоминаем направление
            dgvPurchases.Tag = column.Name;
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
            Debug.WriteLine($"[MainForm] Выбрана закупка Id={id}");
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
            var reportService = new ReportService();
            var reportForm = new ReportForm(reportService);
            reportForm.ShowDialog();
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
            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            _authService.Logout();
            Application.Restart();
        }
    }
}