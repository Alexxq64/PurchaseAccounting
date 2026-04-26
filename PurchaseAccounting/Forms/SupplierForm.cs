using System;
using System.Windows.Forms;
using PurchaseAccounting.Models;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class SupplierForm : Form
    {
        private readonly IReferenceService _referenceService;
        private readonly int? _supplierId;
        private Supplier _supplier;

        public SupplierForm(IReferenceService referenceService, int? supplierId = null)
        {
            InitializeComponent();
            _referenceService = referenceService;
            _supplierId = supplierId;

            if (supplierId.HasValue)
            {
                this.Text = "Редактирование поставщика";
                LoadData();
            }
            else
            {
                this.Text = "Добавление поставщика";
                _supplier = new Supplier();
            }
        }

        private void LoadData()
        {
            _supplier = _referenceService.GetSupplierById(_supplierId.Value);
            if (_supplier != null)
            {
                txtName.Text = _supplier.Name;
                txtINN.Text = _supplier.INN;
                txtContactPerson.Text = _supplier.ContactPerson;
                txtPhone.Text = _supplier.Phone;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите наименование поставщика", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _supplier.Name = name;
            _supplier.INN = txtINN.Text.Trim();
            _supplier.ContactPerson = txtContactPerson.Text.Trim();
            _supplier.Phone = txtPhone.Text.Trim();

            try
            {
                if (_supplierId.HasValue)
                    _referenceService.UpdateSupplier(_supplier);
                else
                    _referenceService.AddSupplier(_supplier);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}