using Microsoft.EntityFrameworkCore;
using PurchaseAccounting.Models;
using PurchaseAccounting.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PurchaseAccounting.Forms
{
    public partial class PurchaseForm : Form
    {
        private readonly IPurchaseService _purchaseService;
        private readonly IReferenceService _referenceService;
        private readonly IAuthService _authService;
        private readonly int? _purchaseId;
        private Purchase _currentPurchase;

        public PurchaseForm(IPurchaseService purchaseService, IReferenceService referenceService, IAuthService authService, int? purchaseId = null)
        {
            InitializeComponent();
            _purchaseService = purchaseService;
            _referenceService = referenceService;
            _authService = authService;
            _purchaseId = purchaseId;

            LoadComboBoxes();
            LoadData();

            var currentUser = _authService.GetCurrentUser();
            bool isAdmin = currentUser?.Role == "Admin";
            btnAddStatus.Visible = isAdmin;
            btnAddResponsible.Visible = isAdmin;
        }

        private void LoadComboBoxes()
        {
            cboSupplier.DataSource = _referenceService.GetSuppliers();
            cboSupplier.DisplayMember = "Name";
            cboSupplier.ValueMember = "Id";

            cboProduct.DataSource = _referenceService.GetProducts();
            cboProduct.DisplayMember = "Name";
            cboProduct.ValueMember = "Id";

            cboStatus.DataSource = _referenceService.GetStatuses();
            cboStatus.DisplayMember = "Name";
            cboStatus.ValueMember = "Id";

            cboResponsible.DataSource = _referenceService.GetEmployees();
            cboResponsible.DisplayMember = "FullName";
            cboResponsible.ValueMember = "Id";
        }

        private void LoadData()
        {
            if (_purchaseId.HasValue)
            {
                _currentPurchase = _purchaseService.GetById(_purchaseId.Value);
                if (_currentPurchase == null)
                    return;

                txtPurchaseNumber.Text = _currentPurchase.PurchaseNumber;
                dtpDate.Value = _currentPurchase.Date;
                cboSupplier.SelectedValue = _currentPurchase.SupplierId;
                cboProduct.SelectedValue = _currentPurchase.ProductId;
                txtQuantity.Text = _currentPurchase.Quantity.ToString();
                txtPrice.Text = _currentPurchase.Price.ToString();
                txtSum.Text = _currentPurchase.Sum.ToString();
                cboStatus.SelectedValue = _currentPurchase.StatusId;
                cboResponsible.SelectedValue = _currentPurchase.ResponsibleId;
                txtNote.Text = _currentPurchase.Note;
                this.Text = "Редактирование закупки";
            }
            else
            {
                string datePart = DateTime.Now.ToString("yyyyMMdd");
                string baseNumber = $"PUR-{datePart}-";

                var existing = _purchaseService.GetAll()
                    .Where(p => p.PurchaseNumber.StartsWith(baseNumber))
                    .Select(p => p.PurchaseNumber)
                    .ToList();

                int nextNum = existing.Count + 1;
                txtPurchaseNumber.Text = $"{baseNumber}{nextNum:D3}";

                dtpDate.Value = DateTime.Today;

                cboStatus.SelectedValue = 1;

                var currentUser = _authService.GetCurrentUser();
                if (currentUser != null)
                {
                    var employee = _referenceService.GetEmployees()
                        .FirstOrDefault(e => e.FullName == currentUser.FullName);

                    if (employee != null)
                        cboResponsible.SelectedValue = employee.Id;
                }

                this.Text = "Новая закупка";
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e) => CalculateSum();

        private void txtPrice_TextChanged(object sender, EventArgs e) => CalculateSum();

        private void CalculateSum()
        {
            if (decimal.TryParse(txtQuantity.Text, out decimal qty) &&
                decimal.TryParse(txtPrice.Text, out decimal price))
            {
                txtSum.Text = (qty * price).ToString();
            }
            else
            {
                txtSum.Text = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboSupplier.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика");
                return;
            }

            if (cboProduct.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("Количество должно быть больше нуля");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Цена должна быть больше нуля");
                return;
            }

            var purchase = _purchaseId.HasValue
                ? new Purchase { Id = _currentPurchase.Id }
                : new Purchase();

            purchase.PurchaseNumber = txtPurchaseNumber.Text;
            purchase.Date = dtpDate.Value;
            purchase.SupplierId = (int)cboSupplier.SelectedValue;
            purchase.ProductId = (int)cboProduct.SelectedValue;
            purchase.Quantity = qty;
            purchase.Price = price;
            purchase.Sum = qty * price;
            purchase.StatusId = (int)cboStatus.SelectedValue;
            purchase.ResponsibleId = (int)cboResponsible.SelectedValue;
            purchase.Note = txtNote.Text;

            try
            {
                if (_purchaseId.HasValue)
                    _purchaseService.Update(purchase);
                else
                    _purchaseService.Add(purchase);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DbUpdateConcurrencyException)
            {
                MessageBox.Show(
                    "Запись была изменена другим пользователем. Данные обновлены.",
                    "Конфликт",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                _currentPurchase = _purchaseService.GetById(_purchaseId.Value);

                LoadData();

                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            using (var form = new SupplierAddForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadComboBoxes();
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var form = new ProductAddForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadComboBoxes();
            }
        }

        private void btnAddStatus_Click(object sender, EventArgs e)
        {
            using (var form = new StatusAddForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadComboBoxes();
            }
        }

        private void btnAddResponsible_Click(object sender, EventArgs e)
        {
            using (var form = new EmployeeAddForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadComboBoxes();
            }
        }
    }
}