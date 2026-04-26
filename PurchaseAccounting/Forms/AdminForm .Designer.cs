namespace PurchaseAccounting.Forms
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tcMain;
        private TabPage tpSuppliers;
        private TabPage tpProducts;
        private TabPage tpEmployees;
        private TabPage tpStatuses;
        private TabPage tpUsers;
        private DataGridView dgvSuppliers;
        private DataGridView dgvProducts;
        private DataGridView dgvEmployees;
        private DataGridView dgvStatuses;
        private DataGridView dgvUsers;
        private Panel pnlSuppliers;
        private Panel pnlProducts;
        private Panel pnlEmployees;
        private Panel pnlStatuses;
        private Panel pnlUsers;
        private Button btnAddSupplier;
        private Button btnEditSupplier;
        private Button btnDeleteSupplier;
        private Button btnAddProduct;
        private Button btnEditProduct;
        private Button btnDeleteProduct;
        private Button btnAddEmployee;
        private Button btnEditEmployee;
        private Button btnDeleteEmployee;
        private Button btnAddStatus;
        private Button btnEditStatus;
        private Button btnDeleteStatus;
        private Button btnAddUser;
        private Button btnEditUser;
        private Button btnDeleteUser;
        private Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tcMain = new TabControl();
            this.tpSuppliers = new TabPage();
            this.pnlSuppliers = new Panel();
            this.btnAddSupplier = new Button();
            this.btnEditSupplier = new Button();
            this.btnDeleteSupplier = new Button();
            this.dgvSuppliers = new DataGridView();
            this.tpProducts = new TabPage();
            this.pnlProducts = new Panel();
            this.btnAddProduct = new Button();
            this.btnEditProduct = new Button();
            this.btnDeleteProduct = new Button();
            this.dgvProducts = new DataGridView();
            this.tpEmployees = new TabPage();
            this.pnlEmployees = new Panel();
            this.btnAddEmployee = new Button();
            this.btnEditEmployee = new Button();
            this.btnDeleteEmployee = new Button();
            this.dgvEmployees = new DataGridView();
            this.tpStatuses = new TabPage();
            this.pnlStatuses = new Panel();
            this.btnAddStatus = new Button();
            this.btnEditStatus = new Button();
            this.btnDeleteStatus = new Button();
            this.dgvStatuses = new DataGridView();
            this.tpUsers = new TabPage();
            this.pnlUsers = new Panel();
            this.btnAddUser = new Button();
            this.btnEditUser = new Button();
            this.btnDeleteUser = new Button();
            this.dgvUsers = new DataGridView();
            this.btnRefresh = new Button();
            this.tcMain.SuspendLayout();
            this.tpSuppliers.SuspendLayout();
            this.pnlSuppliers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
            this.tpProducts.SuspendLayout();
            this.pnlProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.tpEmployees.SuspendLayout();
            this.pnlEmployees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.tpStatuses.SuspendLayout();
            this.pnlStatuses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatuses)).BeginInit();
            this.tpUsers.SuspendLayout();
            this.pnlUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            // tcMain
            this.tcMain.Controls.Add(this.tpSuppliers);
            this.tcMain.Controls.Add(this.tpProducts);
            this.tcMain.Controls.Add(this.tpEmployees);
            this.tcMain.Controls.Add(this.tpStatuses);
            this.tcMain.Controls.Add(this.tpUsers);
            this.tcMain.Dock = DockStyle.Fill;
            this.tcMain.Location = new System.Drawing.Point(0, 40);
            this.tcMain.Name = "tcMain";
            this.tcMain.SelectedIndex = 0;
            this.tcMain.Size = new System.Drawing.Size(900, 500);
            this.tcMain.TabIndex = 0;

            // tpSuppliers
            this.tpSuppliers.Controls.Add(this.pnlSuppliers);
            this.tpSuppliers.Controls.Add(this.dgvSuppliers);
            this.tpSuppliers.Text = "Поставщики";

            this.pnlSuppliers.Controls.Add(this.btnAddSupplier);
            this.pnlSuppliers.Controls.Add(this.btnEditSupplier);
            this.pnlSuppliers.Controls.Add(this.btnDeleteSupplier);
            this.pnlSuppliers.Dock = DockStyle.Bottom;
            this.pnlSuppliers.Height = 50;

            this.btnAddSupplier.Text = "Добавить";
            this.btnAddSupplier.Location = new System.Drawing.Point(10, 10);
            this.btnAddSupplier.Size = new System.Drawing.Size(100, 30);
            this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);

            this.btnEditSupplier.Text = "Изменить";
            this.btnEditSupplier.Location = new System.Drawing.Point(120, 10);
            this.btnEditSupplier.Size = new System.Drawing.Size(100, 30);
            this.btnEditSupplier.Click += new System.EventHandler(this.btnEditSupplier_Click);

            this.btnDeleteSupplier.Text = "Удалить";
            this.btnDeleteSupplier.Location = new System.Drawing.Point(230, 10);
            this.btnDeleteSupplier.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteSupplier.Click += new System.EventHandler(this.btnDeleteSupplier_Click);

            this.dgvSuppliers.Dock = DockStyle.Fill;
            this.dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuppliers.MultiSelect = false;
            this.dgvSuppliers.ReadOnly = true;

            // tpProducts
            this.tpProducts.Controls.Add(this.pnlProducts);
            this.tpProducts.Controls.Add(this.dgvProducts);
            this.tpProducts.Text = "Товары";

            this.pnlProducts.Controls.Add(this.btnAddProduct);
            this.pnlProducts.Controls.Add(this.btnEditProduct);
            this.pnlProducts.Controls.Add(this.btnDeleteProduct);
            this.pnlProducts.Dock = DockStyle.Bottom;
            this.pnlProducts.Height = 50;

            this.btnAddProduct.Text = "Добавить";
            this.btnAddProduct.Location = new System.Drawing.Point(10, 10);
            this.btnAddProduct.Size = new System.Drawing.Size(100, 30);
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);

            this.btnEditProduct.Text = "Изменить";
            this.btnEditProduct.Location = new System.Drawing.Point(120, 10);
            this.btnEditProduct.Size = new System.Drawing.Size(100, 30);
            this.btnEditProduct.Click += new System.EventHandler(this.btnEditProduct_Click);

            this.btnDeleteProduct.Text = "Удалить";
            this.btnDeleteProduct.Location = new System.Drawing.Point(230, 10);
            this.btnDeleteProduct.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteProduct.Click += new System.EventHandler(this.btnDeleteProduct_Click);

            this.dgvProducts.Dock = DockStyle.Fill;
            this.dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.ReadOnly = true;

            // tpEmployees
            this.tpEmployees.Controls.Add(this.pnlEmployees);
            this.tpEmployees.Controls.Add(this.dgvEmployees);
            this.tpEmployees.Text = "Сотрудники";

            this.pnlEmployees.Controls.Add(this.btnAddEmployee);
            this.pnlEmployees.Controls.Add(this.btnEditEmployee);
            this.pnlEmployees.Controls.Add(this.btnDeleteEmployee);
            this.pnlEmployees.Dock = DockStyle.Bottom;
            this.pnlEmployees.Height = 50;

            this.btnAddEmployee.Text = "Добавить";
            this.btnAddEmployee.Location = new System.Drawing.Point(10, 10);
            this.btnAddEmployee.Size = new System.Drawing.Size(100, 30);
            this.btnAddEmployee.Click += new System.EventHandler(this.btnAddEmployee_Click);

            this.btnEditEmployee.Text = "Изменить";
            this.btnEditEmployee.Location = new System.Drawing.Point(120, 10);
            this.btnEditEmployee.Size = new System.Drawing.Size(100, 30);
            this.btnEditEmployee.Click += new System.EventHandler(this.btnEditEmployee_Click);

            this.btnDeleteEmployee.Text = "Удалить";
            this.btnDeleteEmployee.Location = new System.Drawing.Point(230, 10);
            this.btnDeleteEmployee.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteEmployee.Click += new System.EventHandler(this.btnDeleteEmployee_Click);

            this.dgvEmployees.Dock = DockStyle.Fill;
            this.dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployees.MultiSelect = false;
            this.dgvEmployees.ReadOnly = true;

            // tpStatuses
            this.tpStatuses.Controls.Add(this.pnlStatuses);
            this.tpStatuses.Controls.Add(this.dgvStatuses);
            this.tpStatuses.Text = "Статусы";

            this.pnlStatuses.Controls.Add(this.btnAddStatus);
            this.pnlStatuses.Controls.Add(this.btnEditStatus);
            this.pnlStatuses.Controls.Add(this.btnDeleteStatus);
            this.pnlStatuses.Dock = DockStyle.Bottom;
            this.pnlStatuses.Height = 50;

            this.btnAddStatus.Text = "Добавить";
            this.btnAddStatus.Location = new System.Drawing.Point(10, 10);
            this.btnAddStatus.Size = new System.Drawing.Size(100, 30);
            this.btnAddStatus.Click += new System.EventHandler(this.btnAddStatus_Click);

            this.btnEditStatus.Text = "Изменить";
            this.btnEditStatus.Location = new System.Drawing.Point(120, 10);
            this.btnEditStatus.Size = new System.Drawing.Size(100, 30);
            this.btnEditStatus.Click += new System.EventHandler(this.btnEditStatus_Click);

            this.btnDeleteStatus.Text = "Удалить";
            this.btnDeleteStatus.Location = new System.Drawing.Point(230, 10);
            this.btnDeleteStatus.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteStatus.Click += new System.EventHandler(this.btnDeleteStatus_Click);

            this.dgvStatuses.Dock = DockStyle.Fill;
            this.dgvStatuses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvStatuses.MultiSelect = false;
            this.dgvStatuses.ReadOnly = true;

            // tpUsers
            this.tpUsers.Controls.Add(this.pnlUsers);
            this.tpUsers.Controls.Add(this.dgvUsers);
            this.tpUsers.Text = "Пользователи";

            this.pnlUsers.Controls.Add(this.btnAddUser);
            this.pnlUsers.Controls.Add(this.btnEditUser);
            this.pnlUsers.Controls.Add(this.btnDeleteUser);
            this.pnlUsers.Dock = DockStyle.Bottom;
            this.pnlUsers.Height = 50;

            this.btnAddUser.Text = "Добавить";
            this.btnAddUser.Location = new System.Drawing.Point(10, 10);
            this.btnAddUser.Size = new System.Drawing.Size(100, 30);
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);

            this.btnEditUser.Text = "Изменить";
            this.btnEditUser.Location = new System.Drawing.Point(120, 10);
            this.btnEditUser.Size = new System.Drawing.Size(100, 30);
            this.btnEditUser.Click += new System.EventHandler(this.btnEditUser_Click);

            this.btnDeleteUser.Text = "Удалить";
            this.btnDeleteUser.Location = new System.Drawing.Point(230, 10);
            this.btnDeleteUser.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);

            this.dgvUsers.Dock = DockStyle.Fill;
            this.dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.ReadOnly = true;

            // btnRefresh
            this.btnRefresh.Dock = DockStyle.Top;
            this.btnRefresh.Text = "Обновить все";
            this.btnRefresh.Height = 40;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // AdminForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.tcMain);
            this.Controls.Add(this.btnRefresh);
            this.Name = "AdminForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Администрирование";
            this.tcMain.ResumeLayout(false);
            this.tpSuppliers.ResumeLayout(false);
            this.pnlSuppliers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
            this.tpProducts.ResumeLayout(false);
            this.pnlProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.tpEmployees.ResumeLayout(false);
            this.pnlEmployees.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.tpStatuses.ResumeLayout(false);
            this.pnlStatuses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatuses)).EndInit();
            this.tpUsers.ResumeLayout(false);
            this.pnlUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
        }
    }
}