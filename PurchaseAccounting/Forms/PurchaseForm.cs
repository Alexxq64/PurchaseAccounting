using Microsoft.EntityFrameworkCore;
using PurchaseAccounting.Models;
using PurchaseAccounting.Services;
using System;
using System.Diagnostics;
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
                Debug.WriteLine($"[LoadData] Загружен _currentPurchase.RowVersion={_currentPurchase?.RowVersion}");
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

            if (_purchaseId.HasValue)
            {
                // Обновляем существующий объект, а не создаём новый
                _currentPurchase.PurchaseNumber = txtPurchaseNumber.Text;
                _currentPurchase.Date = dtpDate.Value;
                _currentPurchase.SupplierId = (int)cboSupplier.SelectedValue;
                _currentPurchase.ProductId = (int)cboProduct.SelectedValue;
                _currentPurchase.Quantity = qty;
                _currentPurchase.Price = price;
                _currentPurchase.Sum = qty * price;
                _currentPurchase.StatusId = (int)cboStatus.SelectedValue;
                _currentPurchase.ResponsibleId = (int)cboResponsible.SelectedValue;
                _currentPurchase.Note = txtNote.Text;

                try
                {
                    _purchaseService.Update(_currentPurchase);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex) when (ex.Message == "Запись была изменена другим пользователем.")
                {
                    MessageBox.Show(
                        ex.Message,
                        "Конфликт",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    DialogResult = DialogResult.Retry;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка");
                }
            }
            else
            {
                var purchase = new Purchase
                {
                    PurchaseNumber = txtPurchaseNumber.Text,
                    Date = dtpDate.Value,
                    SupplierId = (int)cboSupplier.SelectedValue,
                    ProductId = (int)cboProduct.SelectedValue,
                    Quantity = qty,
                    Price = price,
                    Sum = qty * price,
                    StatusId = (int)cboStatus.SelectedValue,
                    ResponsibleId = (int)cboResponsible.SelectedValue,
                    Note = txtNote.Text
                };

                try
                {
                    _purchaseService.Add(purchase);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка");
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            using (var form = new SupplierForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadComboBoxes();
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var form = new ProductForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadComboBoxes();
            }
        }

        private void btnAddStatus_Click(object sender, EventArgs e)
        {
            using (var form = new StatusForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadComboBoxes();
            }
        }

        private void btnAddResponsible_Click(object sender, EventArgs e)
        {
            using (var form = new EmployeeForm(_referenceService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadComboBoxes();
            }
        }
    }
}