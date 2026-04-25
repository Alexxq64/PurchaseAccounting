using System.Windows.Forms;

namespace PurchaseAccounting.Forms
{
    partial class StatusAddForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtName;
        private Button btnSave;
        private Button btnCancel;
        private Label lblName;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtName = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblName = new Label();
            this.SuspendLayout();

            // lblName
            this.lblName.Text = "Наименование статуса:";
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Size = new System.Drawing.Size(150, 23);

            // txtName
            this.txtName.Location = new System.Drawing.Point(180, 17);
            this.txtName.Size = new System.Drawing.Size(200, 27);
            this.txtName.TabIndex = 0;

            // btnSave
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(180, 70);
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 1;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(300, 70);
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // StatusAddForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 140);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StatusAddForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Добавление статуса";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}