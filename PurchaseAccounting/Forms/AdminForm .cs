using System;
using System.Windows.Forms;
using PurchaseAccounting.Models;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class AdminForm : Form
    {
        private readonly IReferenceService _referenceService;
        private readonly IPurchaseService _purchaseService;

        public AdminForm(IReferenceService referenceService, IPurchaseService purchaseService)
        {
            InitializeComponent();
            _referenceService = referenceService;
            _purchaseService = purchaseService;
            LoadAllData();
        }

        private void LoadAllData()
        {
            LoadSuppliers();
            LoadProducts();
            LoadEmployees();
            LoadStatuses();
            LoadUsers();
        }

        private void LoadSuppliers()
        {
            dgvSuppliers.DataSource = null;
            dgvSuppliers.DataSource = _referenceService.GetSuppliers();
            if (dgvSuppliers.Columns["Id"] != null)
                dgvSuppliers.Columns["Id"].Visible = false;
            if (dgvSuppliers.Columns["Purchases"] != null)
                dgvSuppliers.Columns["Purchases"].Visible = false;
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = _referenceService.GetProducts();
            if (dgvProducts.Columns["Id"] != null)
                dgvProducts.Columns["Id"].Visible = false;
            if (dgvProducts.Columns["Purchases"] != null)
                dgvProducts.Columns["Purchases"].Visible = false;
        }

        private void LoadEmployees()
        {
            dgvEmployees.DataSource = null;
            dgvEmployees.DataSource = _referenceService.GetEmployees();
            if (dgvEmployees.Columns["Id"] != null)
                dgvEmployees.Columns["Id"].Visible = false;
            if (dgvEmployees.Columns["Purchases"] != null)
                dgvEmployees.Columns["Purchases"].Visible = false;
        }

        private void LoadStatuses()
        {
            dgvStatuses.DataSource = null;
            dgvStatuses.DataSource = _referenceService.GetStatuses();
            if (dgvStatuses.Columns["Id"] != null)
                dgvStatuses.Columns["Id"].Visible = false;
            if (dgvStatuses.Columns["Purchases"] != null)
                dgvStatuses.Columns["Purchases"].Visible = false;
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = null;
            dgvUsers.DataSource = _referenceService.GetUsers();
            if (dgvUsers.Columns["Id"] != null)
                dgvUsers.Columns["Id"].Visible = false;
            if (dgvUsers.Columns["PasswordHash"] != null)
                dgvUsers.Columns["PasswordHash"].Visible = false;
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            using (var form = new SupplierForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadSuppliers();
            }
        }

        private void btnEditSupplier_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow == null)
            {
                MessageBox.Show("Выберите поставщика");
                return;
            }
            var supplier = (Supplier)dgvSuppliers.CurrentRow.DataBoundItem;
            using (var form = new SupplierForm(_referenceService, supplier.Id))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadSuppliers();
            }
        }

        private void btnDeleteSupplier_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow == null)
            {
                MessageBox.Show("Выберите поставщика", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var supplier = (Supplier)dgvSuppliers.CurrentRow.DataBoundItem;
            var result = MessageBox.Show($"Удалить поставщика '{supplier.Name}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _referenceService.DeleteSupplier(supplier.Id);
                    LoadSuppliers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var form = new ProductForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadProducts();
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var product = (Product)dgvProducts.CurrentRow.DataBoundItem;
            using (var form = new ProductForm(_referenceService, product.Id))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadProducts();
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var product = (Product)dgvProducts.CurrentRow.DataBoundItem;
            var result = MessageBox.Show($"Удалить товар '{product.Name}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _referenceService.DeleteProduct(product.Id);
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            using (var form = new EmployeeForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadEmployees();
            }
        }

        private void btnEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var employee = (Employee)dgvEmployees.CurrentRow.DataBoundItem;
            using (var form = new EmployeeForm(_referenceService, employee.Id))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadEmployees();
            }
        }

        private void btnDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var employee = (Employee)dgvEmployees.CurrentRow.DataBoundItem;
            var result = MessageBox.Show($"Удалить сотрудника '{employee.FullName}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _referenceService.DeleteEmployee(employee.Id);
                    LoadEmployees();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddStatus_Click(object sender, EventArgs e)
        {
            using (var form = new StatusForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadStatuses();
            }
        }

        private void btnEditStatus_Click(object sender, EventArgs e)
        {
            if (dgvStatuses.CurrentRow == null)
            {
                MessageBox.Show("Выберите статус", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var status = (Status)dgvStatuses.CurrentRow.DataBoundItem;
            using (var form = new StatusForm(_referenceService, status.Id))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadStatuses();
            }
        }

        private void btnDeleteStatus_Click(object sender, EventArgs e)
        {
            if (dgvStatuses.CurrentRow == null)
            {
                MessageBox.Show("Выберите статус", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var status = (Status)dgvStatuses.CurrentRow.DataBoundItem;
            var result = MessageBox.Show($"Удалить статус '{status.Name}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _referenceService.DeleteStatus(status.Id);
                    LoadStatuses();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using (var form = new UserForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadUsers();
            }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var user = (User)dgvUsers.CurrentRow.DataBoundItem;
            using (var form = new UserForm(_referenceService, user.Id))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadUsers();
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var user = (User)dgvUsers.CurrentRow.DataBoundItem;

            // Нельзя удалить самого себя
            var currentUser = _referenceService.GetCurrentUser();
            if (currentUser != null && currentUser.Id == user.Id)
            {
                MessageBox.Show("Нельзя удалить свою учётную запись", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить пользователя '{user.Username}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    _referenceService.DeleteUser(user.Id);
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllData();
        }
    }
}