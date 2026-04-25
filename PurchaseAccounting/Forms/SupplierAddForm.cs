using System;
using System.Windows.Forms;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class SupplierAddForm : Form
    {
        private readonly IReferenceService _referenceService;

        public SupplierAddForm(IReferenceService referenceService)
        {
            InitializeComponent();
            _referenceService = referenceService;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите наименование поставщика", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string inn = txtINN.Text.Trim();
            if (!string.IsNullOrEmpty(inn))
            {
                if (inn.Length != 10 && inn.Length != 12)
                {
                    MessageBox.Show("ИНН должен содержать 10 или 12 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                foreach (char c in inn)
                {
                    if (!char.IsDigit(c))
                    {
                        MessageBox.Show("ИНН должен содержать только цифры", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            string contactPerson = txtContactPerson.Text.Trim();
            string phone = txtPhone.Text.Trim();

            try
            {
                _referenceService.AddSupplier(name, inn, contactPerson, phone);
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