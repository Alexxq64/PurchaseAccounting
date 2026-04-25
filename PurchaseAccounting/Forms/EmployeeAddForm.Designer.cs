using System.Windows.Forms;

namespace PurchaseAccounting.Forms
{
    partial class EmployeeAddForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtFullName;
        private TextBox txtPosition;
        private Button btnSave;
        private Button btnCancel;
        private Label lblFullName;
        private Label lblPosition;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtFullName = new TextBox();
            this.txtPosition = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblFullName = new Label();
            this.lblPosition = new Label();
            this.SuspendLayout();

            // lblFullName
            this.lblFullName.Text = "ФИО сотрудника:";
            this.lblFullName.Location = new System.Drawing.Point(20, 20);
            this.lblFullName.Size = new System.Drawing.Size(120, 23);

            // txtFullName
            this.txtFullName.Location = new System.Drawing.Point(150, 17);
            this.txtFullName.Size = new System.Drawing.Size(250, 27);
            this.txtFullName.TabIndex = 0;

            // lblPosition
            this.lblPosition.Text = "Должность:";
            this.lblPosition.Location = new System.Drawing.Point(20, 55);
            this.lblPosition.Size = new System.Drawing.Size(120, 23);

            // txtPosition
            this.txtPosition.Location = new System.Drawing.Point(150, 52);
            this.txtPosition.Size = new System.Drawing.Size(250, 27);
            this.txtPosition.TabIndex = 1;

            // btnSave
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(150, 100);
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 2;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(270, 100);
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // EmployeeAddForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 170);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtPosition);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblFullName);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EmployeeAddForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Добавление сотрудника";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}