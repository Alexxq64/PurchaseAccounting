using System.Windows.Forms;

namespace PurchaseAccounting.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvPurchases;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnReport;
        private Button btnAdmin;
        private Button btnRefresh;
        private Button btnExit;
        private Panel pnlTop;
        private Panel pnlBottom;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvPurchases = new DataGridView();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.btnReport = new Button();
            this.btnAdmin = new Button();
            this.btnRefresh = new Button();
            this.btnExit = new Button();
            this.pnlTop = new Panel();
            this.pnlBottom = new Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchases)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // dgvPurchases
            this.dgvPurchases.AllowUserToOrderColumns = true;
            this.dgvPurchases.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchases.Dock = DockStyle.Fill;
            this.dgvPurchases.Location = new System.Drawing.Point(0, 0);
            this.dgvPurchases.Name = "dgvPurchases";
            this.dgvPurchases.RowHeadersWidth = 51;
            this.dgvPurchases.Size = new System.Drawing.Size(1100, 450);
            this.dgvPurchases.TabIndex = 0;
            this.dgvPurchases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvPurchases.MultiSelect = false;
            this.dgvPurchases.ReadOnly = true;
            this.dgvPurchases.AllowUserToAddRows = false;
            this.dgvPurchases.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvPurchases_ColumnHeaderMouseClick);

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(10, 10);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 40);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit.Location = new System.Drawing.Point(140, 10);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(120, 40);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "Редактировать";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(270, 10);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 40);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnReport
            this.btnReport.Location = new System.Drawing.Point(400, 10);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(120, 40);
            this.btnReport.TabIndex = 3;
            this.btnReport.Text = "Отчет";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);

            // btnAdmin
            this.btnAdmin.Location = new System.Drawing.Point(530, 10);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(120, 40);
            this.btnAdmin.TabIndex = 4;
            this.btnAdmin.Text = "Админ-панель";
            this.btnAdmin.UseVisualStyleBackColor = true;
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(660, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 40);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // btnExit
            this.btnExit.Location = new System.Drawing.Point(900, 10);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 40);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // pnlTop
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.btnEdit);
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Controls.Add(this.btnReport);
            this.pnlTop.Controls.Add(this.btnAdmin);
            this.pnlTop.Controls.Add(this.btnExit);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 60;
            this.pnlTop.TabIndex = 1;

            // pnlBottom
            this.pnlBottom.Controls.Add(this.dgvPurchases);
            this.pnlBottom.Dock = DockStyle.Fill;
            this.pnlBottom.TabIndex = 2;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 550);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Учет закупок";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchases)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureDataGridView()
        {
            dgvPurchases.AutoGenerateColumns = false;
            dgvPurchases.Columns.Clear();

            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", DataPropertyName = "Id", Visible = false });
            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "PurchaseNumber", HeaderText = "Номер", DataPropertyName = "PurchaseNumber", Width = 120 });
            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Дата", DataPropertyName = "Date", Width = 100 });
            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "Supplier", HeaderText = "Поставщик", DataPropertyName = "SupplierName", Width = 150 });
            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "Product", HeaderText = "Товар", DataPropertyName = "ProductName", Width = 150 });
            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Кол-во", DataPropertyName = "Quantity", Width = 80 });
            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Цена", DataPropertyName = "Price", Width = 80 });
            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "Sum", HeaderText = "Сумма", DataPropertyName = "Sum", Width = 100 });
            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Статус", DataPropertyName = "StatusName", Width = 100 });
            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "Responsible", HeaderText = "Ответственный", DataPropertyName = "ResponsibleName", Width = 120 });
            dgvPurchases.Columns.Add(new DataGridViewTextBoxColumn { Name = "Note", HeaderText = "Примечание", DataPropertyName = "Note", Width = 150 });
        }
    }
}