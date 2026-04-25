using System.Windows.Forms;

namespace PurchaseAccounting.Forms
{
    partial class SupplierAddForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtName;
        private TextBox txtINN;
        private TextBox txtContactPerson;
        private TextBox txtPhone;
        private Button btnSave;
        private Button btnCancel;
        private Label lblName;
        private Label lblINN;
        private Label lblContactPerson;
        private Label lblPhone;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtName = new TextBox();
            this.txtINN = new TextBox();
            this.txtContactPerson = new TextBox();
            this.txtPhone = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblName = new Label();
            this.lblINN = new Label();
            this.lblContactPerson = new Label();
            this.lblPhone = new Label();
            this.SuspendLayout();

            // lblName
            this.lblName.Text = "Наименование:";
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Size = new System.Drawing.Size(100, 23);

            // txtName
            this.txtName.Location = new System.Drawing.Point(130, 17);
            this.txtName.Size = new System.Drawing.Size(250, 27);
            this.txtName.TabIndex = 0;

            // lblINN
            this.lblINN.Text = "ИНН:";
            this.lblINN.Location = new System.Drawing.Point(20, 55);
            this.lblINN.Size = new System.Drawing.Size(100, 23);

            // txtINN
            this.txtINN.Location = new System.Drawing.Point(130, 52);
            this.txtINN.Size = new System.Drawing.Size(250, 27);
            this.txtINN.TabIndex = 1;

            // lblContactPerson
            this.lblContactPerson.Text = "Контактное лицо:";
            this.lblContactPerson.Location = new System.Drawing.Point(20, 90);
            this.lblContactPerson.Size = new System.Drawing.Size(100, 23);

            // txtContactPerson
            this.txtContactPerson.Location = new System.Drawing.Point(130, 87);
            this.txtContactPerson.Size = new System.Drawing.Size(250, 27);
            this.txtContactPerson.TabIndex = 2;

            // lblPhone
            this.lblPhone.Text = "Телефон:";
            this.lblPhone.Location = new System.Drawing.Point(20, 125);
            this.lblPhone.Size = new System.Drawing.Size(100, 23);

            // txtPhone
            this.txtPhone.Location = new System.Drawing.Point(130, 122);
            this.txtPhone.Size = new System.Drawing.Size(250, 27);
            this.txtPhone.TabIndex = 3;

            // btnSave
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(130, 170);
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 4;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(250, 170);
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // SupplierAddForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 230);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtContactPerson);
            this.Controls.Add(this.lblContactPerson);
            this.Controls.Add(this.txtINN);
            this.Controls.Add(this.lblINN);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SupplierAddForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Добавление поставщика";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}