using System;
using System.Windows.Forms;
using PurchaseAccounting.Models;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class StatusForm : Form
    {
        private readonly IReferenceService _referenceService;
        private readonly int? _statusId;
        private Status _status;

        public StatusForm(IReferenceService referenceService, int? statusId = null)
        {
            InitializeComponent();
            _referenceService = referenceService;
            _statusId = statusId;

            if (statusId.HasValue)
            {
                this.Text = "Редактирование статуса";
                LoadData();
            }
            else
            {
                this.Text = "Добавление статуса";
                _status = new Status();
            }
        }

        private void LoadData()
        {
            _status = _referenceService.GetStatusById(_statusId.Value);
            if (_status != null)
            {
                txtName.Text = _status.Name;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите наименование статуса", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _status.Name = name;

            try
            {
                if (_statusId.HasValue)
                    _referenceService.UpdateStatus(_status);
                else
                    _referenceService.AddStatus(_status);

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