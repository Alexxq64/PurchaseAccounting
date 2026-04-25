using System;
using System.Windows.Forms;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class ProductAddForm : Form
    {
        private readonly IReferenceService _referenceService;

        public ProductAddForm(IReferenceService referenceService)
        {
            InitializeComponent();
            _referenceService = referenceService;
            LoadUnits();
        }

        private void LoadUnits()
        {
            var units = _referenceService.GetUnits();
            cboUnit.DataSource = units;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string unit = cboUnit.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(unit))
            {
                MessageBox.Show("Выберите единицу измерения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _referenceService.AddProduct(name, unit);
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