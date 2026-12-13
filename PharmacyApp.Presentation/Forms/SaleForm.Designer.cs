// PharmacyApp.Presentation/Forms/SaleForm.Designer.cs
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyApp.Presentation.Forms
{
    partial class SaleForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private GroupBox grpCatalog;
        private TextBox txtSearch;
        private DataGridView dgvAvailable;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Button btnAddToCart;

        private GroupBox grpCart;
        private DataGridView dgvCart;
        private Button btnRemoveFromCart;
        private Label lblPayment;
        private ComboBox cboPayment;
        private Label lblTotal;
        private Label lblError;
        private Button btnCheckout;
        private Button btnCancel;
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

            lblTitle = new Label
            {
                Text = "Point of Sale (POS) — New Sale",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(15, 12),
                Size = new Size(450, 25)
            };

            // Left GroupBox: Catalog
            grpCatalog = new GroupBox
            {
                Text = "1. Select Medicine (or Drag to Cart)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(15, 45),
                Size = new Size(395, 360)
            };

            txtSearch = new TextBox
            {
                Location = new Point(12, 26),
                Size = new Size(370, 23),
                Font = new Font("Segoe UI", 9F),
                PlaceholderText = "Search medicine by name or category...",
                TabIndex = 0
            };
            txtSearch.TextChanged += new EventHandler(this.TxtSearch_TextChanged);

            dgvAvailable = new DataGridView
            {
                Location = new Point(12, 56),
                Size = new Size(370, 255),
                Font = new Font("Segoe UI", 9F),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                TabIndex = 1
            };
            dgvAvailable.SelectionChanged += new EventHandler(this.DgvAvailable_SelectionChanged);
            dgvAvailable.MouseDown += new MouseEventHandler(this.DgvAvailable_MouseDown);
            dgvAvailable.MouseMove += new MouseEventHandler(this.DgvAvailable_MouseMove);
            dgvAvailable.MouseUp += new MouseEventHandler(this.DgvAvailable_MouseUp);

            lblQuantity = new Label
            {
                Text = "Quantity:",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(12, 323),
                Size = new Size(65, 20)
            };

            nudQuantity = new NumericUpDown
            {
                Location = new Point(82, 320),
                Size = new Size(80, 23),
                Font = new Font("Segoe UI", 9F),
                Minimum = 1,
                Maximum = 10000,
                Value = 1,
                TabIndex = 2
            };

            btnAddToCart = new Button
            {
                Text = "➕ Add to Cart",
                Location = new Point(172, 318),
                Size = new Size(120, 27),
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                TabIndex = 3
            };
            btnAddToCart.Click += new EventHandler(this.BtnAddToCart_Click);

            grpCatalog.Controls.AddRange(new Control[] { txtSearch, dgvAvailable, lblQuantity, nudQuantity, btnAddToCart });

            // Right GroupBox: Cart & Checkout
            grpCart = new GroupBox
            {
                Text = "2. Active Cart && Payment",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(420, 45),
                Size = new Size(395, 360)
            };

            dgvCart = new DataGridView
            {
                Location = new Point(12, 26),
                Size = new Size(370, 220),
                Font = new Font("Segoe UI", 9F),
                AllowDrop = true,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                TabIndex = 4
            };
            dgvCart.DragEnter += new DragEventHandler(this.DgvCart_DragEnter);
            dgvCart.DragDrop += new DragEventHandler(this.DgvCart_DragDrop);

            btnRemoveFromCart = new Button
            {
                Text = "❌ Remove Item",
                Location = new Point(12, 256),
                Size = new Size(120, 26),
                Font = new Font("Segoe UI", 9F),
                TabIndex = 5
            };
            btnRemoveFromCart.Click += new EventHandler(this.BtnRemoveFromCart_Click);

            lblPayment = new Label
            {
                Text = "Payment Method*:",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(12, 294),
                Size = new Size(115, 20)
            };

            cboPayment = new ComboBox
            {
                Location = new Point(132, 291),
                Size = new Size(170, 23),
                Font = new Font("Segoe UI", 9F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                TabIndex = 6
            };
            cboPayment.Items.AddRange(new object[] { "Cash", "Credit Card", "Debit Card", "Insurance" });
            cboPayment.SelectedIndex = 0;

            lblTotal = new Label
            {
                Text = "Total: $0.00",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Location = new Point(12, 326),
                Size = new Size(300, 25)
            };

            grpCart.Controls.AddRange(new Control[] { dgvCart, btnRemoveFromCart, lblPayment, cboPayment, lblTotal });

            lblError = new Label
            {
                Location = new Point(15, 415),
                Size = new Size(790, 20),
                ForeColor = Color.Crimson,
                Font = new Font("Segoe UI", 8.5F),
                Visible = false
            };

            btnCheckout = new Button
            {
                Text = "✔ Complete Sale",
                Location = new Point(535, 445),
                Size = new Size(155, 35),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TabIndex = 7
            };
            btnCheckout.Click += new EventHandler(this.BtnCheckout_Click);

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(700, 445),
                Size = new Size(100, 35),
                TabIndex = 8
            };
            btnCancel.Click += new EventHandler(this.BtnCancel_Click);

            toolTip1.SetToolTip(nudQuantity, "Units to add to the cart (checked against available stock)");
            toolTip1.SetToolTip(btnCheckout, "Finalize sale and deduct sold quantities from inventory");

            this.ClientSize = new Size(830, 495);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = btnCheckout;
            this.CancelButton = btnCancel;

            this.Controls.AddRange(new Control[] {
                lblTitle, grpCatalog, grpCart, lblError, btnCheckout, btnCancel
            });
        }
    }
}
