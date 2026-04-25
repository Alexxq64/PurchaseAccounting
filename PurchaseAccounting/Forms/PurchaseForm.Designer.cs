using System.Windows.Forms;

namespace PurchaseAccounting.Forms
{
    partial class PurchaseForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPurchaseNumber;
        private DateTimePicker dtpDate;
        private ComboBox cboSupplier;
        private ComboBox cboProduct;
        private TextBox txtQuantity;
        private TextBox txtPrice;
        private TextBox txtSum;
        private ComboBox cboStatus;
        private ComboBox cboResponsible;
        private TextBox txtNote;
        private Button btnSave;
        private Button btnCancel;
        private Button btnAddSupplier;
        private Button btnAddProduct;
        private Button btnAddStatus;
        private Button btnAddResponsible;
        private Label lblPurchaseNumber;
        private Label lblDate;
        private Label lblSupplier;
        private Label lblProduct;
        private Label lblQuantity;
        private Label lblPrice;
        private Label lblSum;
        private Label lblStatus;
        private Label lblResponsible;
        private Label lblNote;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPurchaseNumber = new TextBox();
            this.dtpDate = new DateTimePicker();
            this.cboSupplier = new ComboBox();
            this.cboProduct = new ComboBox();
            this.txtQuantity = new TextBox();
            this.txtPrice = new TextBox();
            this.txtSum = new TextBox();
            this.cboStatus = new ComboBox();
            this.cboResponsible = new ComboBox();
            this.txtNote = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.btnAddSupplier = new Button();
            this.btnAddProduct = new Button();
            this.btnAddStatus = new Button();
            this.btnAddResponsible = new Button();
            this.lblPurchaseNumber = new Label();
            this.lblDate = new Label();
            this.lblSupplier = new Label();
            this.lblProduct = new Label();
            this.lblQuantity = new Label();
            this.lblPrice = new Label();
            this.lblSum = new Label();
            this.lblStatus = new Label();
            this.lblResponsible = new Label();
            this.lblNote = new Label();
            this.SuspendLayout();

            // txtPurchaseNumber
            this.txtPurchaseNumber.Location = new System.Drawing.Point(150, 20);
            this.txtPurchaseNumber.Name = "txtPurchaseNumber";
            this.txtPurchaseNumber.Size = new System.Drawing.Size(200, 27);
            this.txtPurchaseNumber.TabIndex = 0;
            this.txtPurchaseNumber.ReadOnly = true;

            // dtpDate
            this.dtpDate.Location = new System.Drawing.Point(150, 55);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(200, 27);
            this.dtpDate.TabIndex = 1;

            // cboSupplier
            this.cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboSupplier.Location = new System.Drawing.Point(150, 90);
            this.cboSupplier.Name = "cboSupplier";
            this.cboSupplier.Size = new System.Drawing.Size(180, 28);
            this.cboSupplier.TabIndex = 2;

            // btnAddSupplier
            this.btnAddSupplier.Location = new System.Drawing.Point(335, 89);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(30, 30);
            this.btnAddSupplier.Text = "+";
            this.btnAddSupplier.UseVisualStyleBackColor = true;
            this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);

            // cboProduct
            this.cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboProduct.Location = new System.Drawing.Point(150, 125);
            this.cboProduct.Name = "cboProduct";
            this.cboProduct.Size = new System.Drawing.Size(180, 28);
            this.cboProduct.TabIndex = 3;

            // btnAddProduct
            this.btnAddProduct.Location = new System.Drawing.Point(335, 124);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(30, 30);
            this.btnAddProduct.Text = "+";
            this.btnAddProduct.UseVisualStyleBackColor = true;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);

            // txtQuantity
            this.txtQuantity.Location = new System.Drawing.Point(150, 160);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 27);
            this.txtQuantity.TabIndex = 4;
            this.txtQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);

            // txtPrice
            this.txtPrice.Location = new System.Drawing.Point(150, 195);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(100, 27);
            this.txtPrice.TabIndex = 5;
            this.txtPrice.TextChanged += new System.EventHandler(this.txtPrice_TextChanged);

            // txtSum
            this.txtSum.Location = new System.Drawing.Point(150, 230);
            this.txtSum.Name = "txtSum";
            this.txtSum.Size = new System.Drawing.Size(100, 27);
            this.txtSum.TabIndex = 6;
            this.txtSum.ReadOnly = true;

            // cboStatus
            this.cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboStatus.Location = new System.Drawing.Point(150, 265);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(180, 28);
            this.cboStatus.TabIndex = 7;

            // btnAddStatus
            this.btnAddStatus.Location = new System.Drawing.Point(335, 264);
            this.btnAddStatus.Name = "btnAddStatus";
            this.btnAddStatus.Size = new System.Drawing.Size(30, 30);
            this.btnAddStatus.Text = "+";
            this.btnAddStatus.UseVisualStyleBackColor = true;
            this.btnAddStatus.Click += new System.EventHandler(this.btnAddStatus_Click);

            // cboResponsible
            this.cboResponsible.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboResponsible.Location = new System.Drawing.Point(150, 300);
            this.cboResponsible.Name = "cboResponsible";
            this.cboResponsible.Size = new System.Drawing.Size(180, 28);
            this.cboResponsible.TabIndex = 8;

            // btnAddResponsible
            this.btnAddResponsible.Location = new System.Drawing.Point(335, 299);
            this.btnAddResponsible.Name = "btnAddResponsible";
            this.btnAddResponsible.Size = new System.Drawing.Size(30, 30);
            this.btnAddResponsible.Text = "+";
            this.btnAddResponsible.UseVisualStyleBackColor = true;
            this.btnAddResponsible.Click += new System.EventHandler(this.btnAddResponsible_Click);

            // txtNote
            this.txtNote.Location = new System.Drawing.Point(150, 335);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(350, 27);
            this.txtNote.TabIndex = 9;

            // Labels
            this.lblPurchaseNumber.Text = "Номер закупки:";
            this.lblPurchaseNumber.Location = new System.Drawing.Point(20, 23);
            this.lblPurchaseNumber.Size = new System.Drawing.Size(120, 23);

            this.lblDate.Text = "Дата:";
            this.lblDate.Location = new System.Drawing.Point(20, 58);
            this.lblDate.Size = new System.Drawing.Size(120, 23);

            this.lblSupplier.Text = "Поставщик:";
            this.lblSupplier.Location = new System.Drawing.Point(20, 93);
            this.lblSupplier.Size = new System.Drawing.Size(120, 23);

            this.lblProduct.Text = "Товар:";
            this.lblProduct.Location = new System.Drawing.Point(20, 128);
            this.lblProduct.Size = new System.Drawing.Size(120, 23);

            this.lblQuantity.Text = "Количество:";
            this.lblQuantity.Location = new System.Drawing.Point(20, 163);
            this.lblQuantity.Size = new System.Drawing.Size(120, 23);

            this.lblPrice.Text = "Цена:";
            this.lblPrice.Location = new System.Drawing.Point(20, 198);
            this.lblPrice.Size = new System.Drawing.Size(120, 23);

            this.lblSum.Text = "Сумма:";
            this.lblSum.Location = new System.Drawing.Point(20, 233);
            this.lblSum.Size = new System.Drawing.Size(120, 23);

            this.lblStatus.Text = "Статус:";
            this.lblStatus.Location = new System.Drawing.Point(20, 268);
            this.lblStatus.Size = new System.Drawing.Size(120, 23);

            this.lblResponsible.Text = "Ответственный:";
            this.lblResponsible.Location = new System.Drawing.Point(20, 303);
            this.lblResponsible.Size = new System.Drawing.Size(120, 23);

            this.lblNote.Text = "Примечание:";
            this.lblNote.Location = new System.Drawing.Point(20, 338);
            this.lblNote.Size = new System.Drawing.Size(120, 23);

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(150, 380);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(270, 380);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // PurchaseForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 440);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.lblResponsible);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblSum);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblPurchaseNumber);
            this.Controls.Add(this.txtNote);
            this.Controls.Add(this.btnAddResponsible);
            this.Controls.Add(this.btnAddStatus);
            this.Controls.Add(this.btnAddProduct);
            this.Controls.Add(this.btnAddSupplier);
            this.Controls.Add(this.cboResponsible);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.txtSum);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.cboProduct);
            this.Controls.Add(this.cboSupplier);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.txtPurchaseNumber);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PurchaseForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Закупка";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}