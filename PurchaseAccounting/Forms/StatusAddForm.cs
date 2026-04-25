using System;
using System.Windows.Forms;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class StatusAddForm : Form
    {
        private readonly IReferenceService _referenceService;

        public StatusAddForm(IReferenceService referenceService)
        {
            InitializeComponent();
            _referenceService = referenceService;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите наименование статуса", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _referenceService.AddStatus(name);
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