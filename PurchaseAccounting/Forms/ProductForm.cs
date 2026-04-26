using System;
using System.Windows.Forms;
using PurchaseAccounting.Models;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class ProductForm : Form
    {
        private readonly IReferenceService _referenceService;
        private readonly int? _productId;
        private Product _product;

        public ProductForm(IReferenceService referenceService, int? productId = null)
        {
            InitializeComponent();
            _referenceService = referenceService;
            _productId = productId;

            LoadUnits();

            if (productId.HasValue)
            {
                this.Text = "Редактирование товара";
                LoadData();
            }
            else
            {
                this.Text = "Добавление товара";
                _product = new Product();
            }
        }

        private void LoadUnits()
        {
            cboUnit.DataSource = _referenceService.GetUnits();
        }

        private void LoadData()
        {
            _product = _referenceService.GetProductById(_productId.Value);
            if (_product != null)
            {
                txtName.Text = _product.Name;
                cboUnit.SelectedItem = _product.Unit;
            }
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

            _product.Name = name;
            _product.Unit = unit;

            try
            {
                if (_productId.HasValue)
                    _referenceService.UpdateProduct(_product);
                else
                    _referenceService.AddProduct(_product);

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