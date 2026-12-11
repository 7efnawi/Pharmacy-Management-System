// PharmacyApp.Presentation/Forms/MedicineForm.cs
using System;
using System.Windows.Forms;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;
using PharmacyApp.Presentation.Helpers;

namespace PharmacyApp.Presentation.Forms
{
    public partial class MedicineForm : Form
    {
        private readonly IMedicineRepository _repo;
        private readonly Medicine? _existing;  // null = Add mode; non-null = Edit mode

        public MedicineForm(IMedicineRepository repo, Medicine? existing = null)
        {
            InitializeComponent();
            _repo = repo;
            _existing = existing;
            Text = existing == null ? "New Medicine" : "Edit Medicine";

            if (existing != null)
            {
                txtName.Text         = existing.Name;
                cboCategory.Text     = existing.Category;
                txtManufacturer.Text = existing.Manufacturer;
                nudPrice.Value       = Math.Clamp(existing.Price, nudPrice.Minimum, nudPrice.Maximum);
                nudStock.Value       = Math.Clamp(existing.StockQuantity, nudStock.Minimum, nudStock.Maximum);
                nudMinStock.Value    = Math.Clamp(existing.MinStockLevel, nudMinStock.Minimum, nudMinStock.Maximum);
                dtpExpiry.Value      = existing.ExpiryDate.Date >= dtpExpiry.MinDate.Date ? existing.ExpiryDate : dtpExpiry.MinDate;
                cboUnit.Text         = existing.Unit;
            }
            else
            {
                dtpExpiry.Value = DateTime.Today.AddMonths(12);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            lblError.Visible = false;
            errorProvider1.Clear();

            var (nameOk, nameErr) = InputValidator.ValidateName(txtName.Text);
            if (!nameOk) { ShowFieldError(txtName, nameErr); return; }

            if (cboCategory.SelectedIndex < 0 && string.IsNullOrWhiteSpace(cboCategory.Text))
            {
                ShowFieldError(cboCategory, "Please select a category.");
                return;
            }

            if (nudPrice.Value <= 0)
            {
                ShowFieldError(nudPrice, "Price must be greater than zero.");
                return;
            }

            var (expiryOk, expiryErr) = InputValidator.ValidateExpiryDate(dtpExpiry.Value);
            if (!expiryOk) { ShowFieldError(dtpExpiry, expiryErr); return; }

            if (cboUnit.SelectedIndex < 0 && string.IsNullOrWhiteSpace(cboUnit.Text))
            {
                ShowFieldError(cboUnit, "Please select a unit.");
                return;
            }

            if (_existing == null)
            {
                _repo.Add(new Medicine
                {
                    Name           = txtName.Text.Trim(),
                    Category       = cboCategory.Text,
                    Manufacturer   = txtManufacturer.Text.Trim(),
                    Price          = nudPrice.Value,
                    StockQuantity  = (int)nudStock.Value,
                    MinStockLevel  = (int)nudMinStock.Value,
                    ExpiryDate     = dtpExpiry.Value,
                    Unit           = cboUnit.Text
                });
            }
            else
            {
                _existing.Name          = txtName.Text.Trim();
                _existing.Category      = cboCategory.Text;
                _existing.Manufacturer  = txtManufacturer.Text.Trim();
                _existing.Price         = nudPrice.Value;
                _existing.StockQuantity = (int)nudStock.Value;
                _existing.MinStockLevel = (int)nudMinStock.Value;
                _existing.ExpiryDate    = dtpExpiry.Value;
                _existing.Unit          = cboUnit.Text;
                _repo.Update(_existing);
            }

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void ShowFieldError(Control control, string message)
        {
            errorProvider1.SetError(control, message);
            lblError.Text    = $"⚠ {message}";
            lblError.Visible = true;
            control.Focus();
        }
    }
}
