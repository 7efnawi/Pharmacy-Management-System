// PharmacyApp.Presentation/Forms/MedicineForm.Designer.cs
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyApp.Presentation.Forms
{
    partial class MedicineForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle, lblName, lblCategory, lblManufacturer;
        private Label lblPrice, lblStock, lblMinStock, lblExpiry, lblUnit, lblError;
        private TextBox txtName, txtManufacturer;
        private NumericUpDown nudPrice, nudStock, nudMinStock;
        private ComboBox cboCategory, cboUnit;
        private DateTimePicker dtpExpiry;
        private Button btnSave, btnCancel;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(this.components) { BlinkStyle = ErrorBlinkStyle.NeverBlink, ContainerControl = this };
            toolTip1 = new ToolTip(this.components);

            lblTitle = new Label { Text = "Medicine Details", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 15), Size = new Size(300, 25) };

            lblName = new Label { Text = "Name*:", Location = new Point(20, 60), Size = new Size(100, 20) };
            txtName = new TextBox { Location = new Point(130, 57), Size = new Size(275, 23), PlaceholderText = "e.g. Paracetamol 500mg", MaxLength = 100, TabIndex = 0 };

            lblCategory = new Label { Text = "Category*:", Location = new Point(20, 95), Size = new Size(100, 20) };
            cboCategory = new ComboBox { Location = new Point(130, 92), Size = new Size(180, 23), DropDownStyle = ComboBoxStyle.DropDownList, TabIndex = 1 };
            cboCategory.Items.AddRange(new object[] { "Analgesic", "Antibiotic", "Antihistamine", "Cardiovascular", "Dermatology", "Gastrointestinal", "NSAID", "Vitamin" });

            lblManufacturer = new Label { Text = "Manufacturer*:", Location = new Point(20, 130), Size = new Size(105, 20) };
            txtManufacturer = new TextBox { Location = new Point(130, 127), Size = new Size(275, 23), TabIndex = 2 };

            lblPrice = new Label { Text = "Price ($)*:", Location = new Point(20, 165), Size = new Size(100, 20) };
            nudPrice = new NumericUpDown { Location = new Point(130, 162), Size = new Size(120, 23), DecimalPlaces = 2, Minimum = 0.01m, Maximum = 100000m, Increment = 0.50m, Value = 1.00m, TabIndex = 3 };

            lblStock = new Label { Text = "In Stock*:", Location = new Point(20, 200), Size = new Size(100, 20) };
            nudStock = new NumericUpDown { Location = new Point(130, 197), Size = new Size(120, 23), DecimalPlaces = 0, Minimum = 0, Maximum = 100000, Value = 0, TabIndex = 4 };

            lblMinStock = new Label { Text = "Min Level*:", Location = new Point(20, 235), Size = new Size(100, 20) };
            nudMinStock = new NumericUpDown { Location = new Point(130, 232), Size = new Size(120, 23), DecimalPlaces = 0, Minimum = 0, Maximum = 100000, Value = 10, TabIndex = 5 };

            lblExpiry = new Label { Text = "Expiry Date*:", Location = new Point(20, 270), Size = new Size(100, 20) };
            dtpExpiry = new DateTimePicker { Location = new Point(130, 267), Size = new Size(180, 23), Format = DateTimePickerFormat.Short, MinDate = DateTime.Today.AddDays(1), TabIndex = 6 };

            lblUnit = new Label { Text = "Unit*:", Location = new Point(20, 305), Size = new Size(100, 20) };
            cboUnit = new ComboBox { Location = new Point(130, 302), Size = new Size(130, 23), DropDownStyle = ComboBoxStyle.DropDownList, TabIndex = 7 };
            cboUnit.Items.AddRange(new object[] { "Box", "Bottle", "Strip", "Tablet", "Capsule", "Vial", "Sachet" });

            lblError = new Label { Location = new Point(20, 340), Size = new Size(390, 20), ForeColor = Color.Crimson, Font = new Font("Segoe UI", 8.5F), Visible = false };

            btnSave = new Button { Text = "&Save", Location = new Point(130, 370), Size = new Size(90, 30), BackColor = Color.SeaGreen, ForeColor = Color.White, TabIndex = 8 };
            btnSave.Click += new EventHandler(this.BtnSave_Click);
            btnCancel = new Button { Text = "&Cancel", Location = new Point(230, 370), Size = new Size(90, 30), TabIndex = 9 };
            btnCancel.Click += new EventHandler(this.BtnCancel_Click);

            toolTip1.SetToolTip(nudPrice, "Unit selling price in USD ($0.01 - $100,000)");
            toolTip1.SetToolTip(nudStock, "Current available quantity in inventory");
            toolTip1.SetToolTip(nudMinStock, "Low-stock warning threshold for red chart/grid alerts");
            toolTip1.SetToolTip(dtpExpiry, "Must be a future expiration date");

            this.ClientSize = new Size(450, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
            this.Controls.AddRange(new Control[] {
                lblTitle, lblName, txtName, lblCategory, cboCategory,
                lblManufacturer, txtManufacturer, lblPrice, nudPrice,
                lblStock, nudStock, lblMinStock, nudMinStock,
                lblExpiry, dtpExpiry, lblUnit, cboUnit,
                lblError, btnSave, btnCancel
            });
        }
    }
}
