using System;
using System.Windows.Forms;
using PurchaseAccounting.Models;
using PurchaseAccounting.Services;

namespace PurchaseAccounting.Forms
{
    public partial class EmployeeForm : Form
    {
        private readonly IReferenceService _referenceService;
        private readonly int? _employeeId;
        private Employee _employee;

        public EmployeeForm(IReferenceService referenceService, int? employeeId = null)
        {
            InitializeComponent();
            _referenceService = referenceService;
            _employeeId = employeeId;

            if (employeeId.HasValue)
            {
                this.Text = "Редактирование сотрудника";
                LoadData();
            }
            else
            {
                this.Text = "Добавление сотрудника";
                _employee = new Employee();
            }
        }

        private void LoadData()
        {
            _employee = _referenceService.GetEmployeeById(_employeeId.Value);
            if (_employee != null)
            {
                txtFullName.Text = _employee.FullName;
                txtPosition.Text = _employee.Position;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Введите ФИО сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _employee.FullName = fullName;
            _employee.Position = txtPosition.Text.Trim();

            try
            {
                if (_employeeId.HasValue)
                    _referenceService.UpdateEmployee(_employee);
                else
                    _referenceService.AddEmployee(_employee);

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