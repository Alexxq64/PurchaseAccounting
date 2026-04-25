using System.Windows.Forms;

namespace PurchaseAccounting.Forms
{
    partial class ProductAddForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtName;
        private ComboBox cboUnit;
        private Button btnSave;
        private Button btnCancel;
        private Label lblName;
        private Label lblUnit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtName = new TextBox();
            this.cboUnit = new ComboBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblName = new Label();
            this.lblUnit = new Label();
            this.SuspendLayout();

            // lblName
            this.lblName.Text = "Наименование товара:";
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Size = new System.Drawing.Size(150, 23);

            // txtName
            this.txtName.Location = new System.Drawing.Point(180, 17);
            this.txtName.Size = new System.Drawing.Size(200, 27);
            this.txtName.TabIndex = 0;

            // lblUnit
            this.lblUnit.Text = "Единица измерения:";
            this.lblUnit.Location = new System.Drawing.Point(20, 55);
            this.lblUnit.Size = new System.Drawing.Size(150, 23);

            // cboUnit
            this.cboUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboUnit.Location = new System.Drawing.Point(180, 52);
            this.cboUnit.Size = new System.Drawing.Size(120, 28);
            this.cboUnit.TabIndex = 1;

            // btnSave
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(180, 100);
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 2;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(300, 100);
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // ProductAddForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 170);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cboUnit);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductAddForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Добавление товара";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}