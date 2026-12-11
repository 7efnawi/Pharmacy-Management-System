using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PharmacyApp.Domain.DataStructures;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;
using PharmacyApp.Domain.Persistence;
using PharmacyApp.Domain.Repositories;
using PharmacyApp.Presentation.Constants;
using PharmacyApp.Presentation.Controls;
using PharmacyApp.Presentation.Forms;
using PharmacyApp.Presentation.Helpers;

namespace PharmacyApp.Presentation
{
    public partial class MainForm : Form
    {
        private enum FilterMode { All, LowStock, Expiring }
        private FilterMode _currentFilter = FilterMode.All;

        private readonly IMedicineRepository _medicineRepository;
        private readonly ISaleRepository _saleRepository;
        private readonly IPrescriptionRepository _prescriptionRepository;
        private readonly IPrescriptionDispenseQueue _dispenseQueue;
        private readonly IInventoryHistoryStack _historyStack;
        private readonly IDataStorageService _storageService;
        private readonly string _dataFilePath;

        public MainForm() : this(null)
        {
        }

        public MainForm(string? dataFilePath)
        {
            InitializeComponent();
            _medicineRepository = new InMemoryMedicineRepository(seedSampleData: true);
            _saleRepository = new InMemorySaleRepository();
            _prescriptionRepository = new InMemoryPrescriptionRepository();
            _dispenseQueue = new PrescriptionDispenseQueue();
            _historyStack = new InventoryHistoryStack();
            _storageService = new JsonDataStorageService();
            _dataFilePath = string.IsNullOrWhiteSpace(dataFilePath)
                ? Path.Combine(AppContext.BaseDirectory, "Data", "pharmacy_data.json")
                : dataFilePath;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            SetupGridColumns();
            LoadPersistedData();
            RefreshData();
        }

        private void LoadPersistedData()
        {
            if (!File.Exists(_dataFilePath))
            {
                SeedInitialWorkspaceData();
                return;
            }

            try
            {
                ApplySnapshot(_storageService.Load(_dataFilePath));
            }
            catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(
                    $"Could not load saved pharmacy data from:\n{_dataFilePath}\n\nReason: {ex.Message}\n\nDefault sample data will be used.",
                    "Data Load Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void SeedInitialWorkspaceData()
        {
            _medicineRepository.Add(new Medicine { Name = "Vitamin D3 1000IU", Category = "Vitamin", Manufacturer = "Bayer", Price = 22.00m, StockQuantity = 85, MinStockLevel = 20, ExpiryDate = DateTime.Now.AddMonths(16), Unit = "Box" });
            _medicineRepository.Add(new Medicine { Name = "Zyrtec 10mg", Category = "Antihistamine", Manufacturer = "UCB", Price = 35.00m, StockQuantity = 6, MinStockLevel = 15, ExpiryDate = DateTime.Now.AddMonths(9), Unit = "Strip" });
            _medicineRepository.Add(new Medicine { Name = "Nexium 40mg", Category = "Gastrointestinal", Manufacturer = "AstraZeneca", Price = 110.00m, StockQuantity = 40, MinStockLevel = 10, ExpiryDate = DateTime.Now.AddMonths(14), Unit = "Box" });
            _medicineRepository.Add(new Medicine { Name = "Fucidin Cream", Category = "Dermatology", Manufacturer = "LEO Pharma", Price = 42.00m, StockQuantity = 18, MinStockLevel = 12, ExpiryDate = DateTime.Now.AddDays(18), Unit = "Box" });
            _medicineRepository.Add(new Medicine { Name = "Lipitor 20mg", Category = "Cardiovascular", Manufacturer = "Pfizer", Price = 88.00m, StockQuantity = 70, MinStockLevel = 20, ExpiryDate = DateTime.Now.AddMonths(20), Unit = "Box" });

            _saleRepository.Add(new Sale
            {
                SaleDate = DateTime.Now.AddHours(-4),
                PaymentMethod = "Cash",
                Items = new List<SaleItem>
                {
                    new() { MedicineId = "MED-001", MedicineName = "Panadol Extra 500mg", Quantity = 2, UnitPrice = 18.00m },
                    new() { MedicineId = "MED-004", MedicineName = "Cataflam 50mg", Quantity = 1, UnitPrice = 28.00m }
                }
            });
            _saleRepository.Add(new Sale
            {
                SaleDate = DateTime.Now.AddHours(-2),
                PaymentMethod = "Credit Card",
                Items = new List<SaleItem>
                {
                    new() { MedicineId = "MED-008", MedicineName = "Nexium 40mg", Quantity = 1, UnitPrice = 110.00m }
                }
            });

            var rxDone = new Prescription
            {
                PatientName = "Youssef Ali",
                DoctorName = "Dr. Sara Medhat",
                Date = DateTime.Today,
                Notes = "Take 1 tablet after breakfast",
                Items = new List<SaleItem> { new() { MedicineId = "MED-010", MedicineName = "Lipitor 20mg", Quantity = 1, UnitPrice = 88.00m } }
            };
            _prescriptionRepository.Add(rxDone);
            _saleRepository.Add(new Sale
            {
                SaleDate = DateTime.Now.AddHours(-1),
                PaymentMethod = "Prescription",
                PrescriptionId = rxDone.PrescriptionId,
                Items = new List<SaleItem>(rxDone.Items)
            });

            var rxQueue1 = new Prescription
            {
                PatientName = "Mariam Hassan",
                DoctorName = "Dr. Ahmed Nabil",
                Date = DateTime.Today,
                Notes = "1 box every 12 hours for 7 days",
                Items = new List<SaleItem> { new() { MedicineId = "MED-003", MedicineName = "Augmentin 1g", Quantity = 1, UnitPrice = 95.00m } }
            };
            var rxQueue2 = new Prescription
            {
                PatientName = "Khaled Mahmoud",
                DoctorName = "Dr. Mona Samir",
                Date = DateTime.Today,
                Notes = "Apply twice daily + Vitamin D3 daily",
                Items = new List<SaleItem>
                {
                    new() { MedicineId = "MED-009", MedicineName = "Fucidin Cream", Quantity = 1, UnitPrice = 42.00m },
                    new() { MedicineId = "MED-006", MedicineName = "Vitamin D3 1000IU", Quantity = 1, UnitPrice = 22.00m }
                }
            };
            _prescriptionRepository.Add(rxQueue1);
            _prescriptionRepository.Add(rxQueue2);
            _dispenseQueue.Enqueue(rxQueue1);
            _dispenseQueue.Enqueue(rxQueue2);

            try { _storageService.Save(_dataFilePath, BuildSnapshot()); } catch { }
        }

        private void ApplySnapshot(PharmacyDataSnapshot snapshot)
        {
            _medicineRepository.LoadAll(snapshot.Medicines);
            _saleRepository.LoadAll(snapshot.Sales);
            _prescriptionRepository.LoadAll(snapshot.Prescriptions);
            _dispenseQueue.LoadAll(snapshot.PendingQueue);
            _historyStack.Clear();
        }

        private PharmacyDataSnapshot BuildSnapshot() => new()
        {
            Medicines = _medicineRepository.GetAll().ToList(),
            Sales = _saleRepository.GetAll().ToList(),
            Prescriptions = _prescriptionRepository.GetAll().ToList(),
            PendingQueue = _dispenseQueue.GetPending().ToList()
        };

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                _storageService.Save(_dataFilePath, BuildSnapshot());
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                var choice = MessageBox.Show(
                    $"Failed to save pharmacy data to:\n{_dataFilePath}\n\nReason: {ex.Message}\n\nExit anyway without saving?",
                    "Data Save Error",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error);
                if (choice == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void SetupGridColumns()
        {
            dgvMedicines.Columns.Clear();
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MedicineId", HeaderText = "ID", FillWeight = 40 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Medicine Name", FillWeight = 120 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Category", FillWeight = 70 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Price ($)", FillWeight = 45 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StockQuantity", HeaderText = "In Stock", FillWeight = 45 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MinStockLevel", HeaderText = "Min Level", FillWeight = 45 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Unit", HeaderText = "Unit", FillWeight = 40 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ExpiryDate", HeaderText = "Expiry Date", FillWeight = 65 });

            dgvSales.Columns.Clear();
            dgvSales.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SaleId", HeaderText = "Sale ID", FillWeight = 45 });
            dgvSales.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SaleDate", HeaderText = "Date & Time", FillWeight = 85 });
            dgvSales.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaymentMethod", HeaderText = "Payment Method", FillWeight = 60 });
            dgvSales.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalAmount", HeaderText = "Total ($)", FillWeight = 50, DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" } });
            dgvSales.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PrescriptionId", HeaderText = "Prescription Ref", FillWeight = 55 });
        }

        public void RefreshData()
        {
            var query = txtSearch.Text.Trim();
            var allMatching = _medicineRepository.Search(query);

            var displayed = _currentFilter switch
            {
                FilterMode.LowStock => allMatching.Where(m => m.IsLowStock).ToList(),
                FilterMode.Expiring => allMatching.Where(m => m.IsExpiringSoon).ToList(),
                _ => allMatching.ToList()
            };

            dgvMedicines.DataSource = displayed;

            // Update GDI+ stock chart with latest repository data
            stockChart.SetData(_medicineRepository.GetAll());

            // Highlight alerts in grid
            foreach (DataGridViewRow row in dgvMedicines.Rows)
            {
                if (row.DataBoundItem is Medicine med)
                {
                    if (med.IsLowStock)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    }
                    else if (med.IsExpiringSoon)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 220);
                        row.DefaultCellStyle.ForeColor = Color.DarkGoldenrod;
                    }
                }
            }

            // Update status & alert summary
            var lowStockCount = _medicineRepository.GetLowStock().Count();
            var expiringCount = _medicineRepository.GetExpiringSoon(30).Count();

            lblStatus.Text = $"Total SKUs: {_medicineRepository.GetAll().Count()} | Shown: {displayed.Count}";
            lblFilterState.Text = _currentFilter switch
            {
                FilterMode.LowStock => "View: Low Stock Only",
                FilterMode.Expiring => "View: Expiring Soon",
                _ => "View: All Items"
            };

            // Update menu checkmarks for active view filter
            menuViewFilterLow.Checked = (_currentFilter == FilterMode.LowStock);
            menuViewFilterExpiring.Checked = (_currentFilter == FilterMode.Expiring);
            menuViewFilterAll.Checked = (_currentFilter == FilterMode.All);

            RefreshQueueAndSalesViews();

            // Update command enabled/disabled states after grid and queue refresh
            UpdateCommandStates();

            if (lowStockCount > 0 || expiringCount > 0)
            {
                lblAlertSummary.Text = $"⚠️ Alerts: {lowStockCount} Low Stock | {expiringCount} Expiring Soon";
                lblAlertSummary.ForeColor = Color.DarkRed;
            }
            else
            {
                lblAlertSummary.Text = "✅ All stock levels normal";
                lblAlertSummary.ForeColor = Color.DarkGreen;
            }
        }

        private void RefreshQueueAndSalesViews()
        {
            var pending = _dispenseQueue.GetPending();
            lvQueue.BeginUpdate();
            lvQueue.Items.Clear();
            foreach (var rx in pending)
            {
                var item = new ListViewItem(rx.PrescriptionId);
                item.SubItems.Add(rx.PatientName);
                item.SubItems.Add(rx.DoctorName);
                item.SubItems.Add(rx.Date.ToShortDateString());
                item.SubItems.Add(rx.Items.Count.ToString());
                item.SubItems.Add(rx.Notes);
                lvQueue.Items.Add(item);
            }
            lvQueue.EndUpdate();

            lblQueueCount.Text = $"Pending in FIFO Queue: {pending.Count}";
            tabQueue.Text = $"⏳ Dispensing Queue ({pending.Count})";

            var sales = _saleRepository.GetAll().OrderByDescending(s => s.SaleDate).ToList();
            dgvSales.DataSource = sales;
            tabSales.Text = $"🧾 Sales History ({sales.Count})";
        }

        private void BtnDispenseNext_Click(object? sender, EventArgs e)
        {
            var next = _dispenseQueue.Peek();
            if (next is null) return;

            var requiredByMedicine = next.Items
                .GroupBy(i => i.MedicineId, StringComparer.OrdinalIgnoreCase)
                .Select(g => new { MedicineId = g.Key, Name = g.First().MedicineName, TotalQty = g.Sum(x => x.Quantity) });

            foreach (var req in requiredByMedicine)
            {
                var med = _medicineRepository.GetById(req.MedicineId);
                if (med is null || med.StockQuantity < req.TotalQty)
                {
                    MessageBox.Show(
                        $"Cannot dispense {next.PrescriptionId}: insufficient stock for '{req.Name}'.",
                        "Dispense Blocked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            _dispenseQueue.Dequeue();
            foreach (var item in next.Items)
            {
                var med = _medicineRepository.GetById(item.MedicineId)!;
                med.StockQuantity -= item.Quantity;
                _medicineRepository.Update(med);
            }

            _saleRepository.Add(new Sale
            {
                SaleDate = DateTime.Now,
                PaymentMethod = "Prescription",
                PrescriptionId = next.PrescriptionId,
                Items = new List<SaleItem>(next.Items)
            });

            RefreshData();
            MessageBox.Show(
                $"Dispensed {next.PrescriptionId} for {next.PatientName}. Inventory and Sales History updated.",
                "Prescription Dispensed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void DgvMedicines_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateCommandStates();
        }

        private void TabWorkspace_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateCommandStates();
        }

        private void UpdateCommandStates()
        {
            bool onInventoryTab = tabWorkspace.SelectedTab == tabInventory;
            bool hasSelection = onInventoryTab && dgvMedicines.CurrentRow != null && dgvMedicines.CurrentRow.Index >= 0;
            menuEditMedicine.Enabled = hasSelection;
            menuEditDelete.Enabled = hasSelection;
            menuEditCopy.Enabled = hasSelection;
            menuEditCut.Enabled = hasSelection;
            menuContextEdit.Enabled = hasSelection;
            menuContextDelete.Enabled = hasSelection;
            menuContextCopy.Enabled = hasSelection;
            menuContextCut.Enabled = hasSelection;

            bool canUndo = _historyStack.CanUndo;
            menuEditUndo.Enabled = canUndo;
            btnToolUndo.Enabled = canUndo;

            bool hasPendingQueue = _dispenseQueue.Count > 0;
            menuOperationsDispenseNext.Enabled = hasPendingQueue;
            btnDispenseNext.Enabled = hasPendingQueue;
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            RefreshData();
        }

        private void DgvMedicines_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMedicines.Rows[e.RowIndex].DataBoundItem is Medicine med)
            {
                EditMedicineWithUndo(med);
            }
        }

        private void EditMedicineWithUndo(Medicine med)
        {
            var before = med.Clone();
            using var form = new MedicineForm(_medicineRepository, med);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _historyStack.Push(new InventoryAction
                {
                    ActionType = InventoryActionType.Update,
                    BeforeSnapshot = before,
                    AfterSnapshot = med.Clone(),
                    Description = $"Updated {med.Name} ({med.MedicineId})"
                });
                RefreshData();
            }
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            // Ctrl+F -> Search
            if (e.Control && e.KeyCode == Keys.F)
            {
                MenuEditFind_Click(sender, e);
                e.Handled = true;
            }
            // F5 -> Refresh
            else if (e.KeyCode == Keys.F5)
            {
                BtnRefresh_Click(sender, e);
                e.Handled = true;
            }
            // F2 -> Edit Selected (Inventory tab only)
            else if (e.KeyCode == Keys.F2 && tabWorkspace.SelectedTab == tabInventory)
            {
                MenuEditMedicine_Click(sender, e);
                e.Handled = true;
            }
            // Delete -> Delete Selected (Inventory tab & not inside search textbox)
            else if (e.KeyCode == Keys.Delete && tabWorkspace.SelectedTab == tabInventory && !txtSearch.Focused)
            {
                MenuEditDelete_Click(sender, e);
                e.Handled = true;
            }
            // Ctrl+L -> Filter Low Stock
            else if (e.Control && e.KeyCode == Keys.L)
            {
                MenuFilterLowStock_Click(sender, e);
                e.Handled = true;
            }
            // Ctrl+E -> Filter Expiring Soon
            else if (e.Control && e.KeyCode == Keys.E)
            {
                MenuFilterExpiring_Click(sender, e);
                e.Handled = true;
            }
            // Ctrl+A -> Show All Items
            else if (e.Control && e.KeyCode == Keys.A && !txtSearch.Focused)
            {
                MenuFilterShowAll_Click(sender, e);
                e.Handled = true;
            }
            // Ctrl+C -> Copy Selected Medicine (Inventory tab & not typing in search box)
            else if (e.Control && e.KeyCode == Keys.C && tabWorkspace.SelectedTab == tabInventory && !txtSearch.Focused)
            {
                CopySelectedMedicine();
                e.Handled = true;
            }
            // Ctrl+X -> Cut Selected Medicine (Inventory tab & not typing in search box)
            else if (e.Control && e.KeyCode == Keys.X && tabWorkspace.SelectedTab == tabInventory && !txtSearch.Focused)
            {
                CutSelectedMedicine();
                e.Handled = true;
            }
            // Ctrl+V -> Paste Medicine from Clipboard (Inventory tab & not typing in search box)
            else if (e.Control && e.KeyCode == Keys.V && tabWorkspace.SelectedTab == tabInventory && !txtSearch.Focused)
            {
                PasteMedicine();
                e.Handled = true;
            }
            // Ctrl+Z -> Undo Last Inventory Action (when not typing in search box)
            else if (e.Control && e.KeyCode == Keys.Z && !txtSearch.Focused)
            {
                UndoLastInventoryAction();
                e.Handled = true;
            }
        }

        private void MenuEditUndo_Click(object? sender, EventArgs e) => UndoLastInventoryAction();
        private void MenuEditCopy_Click(object? sender, EventArgs e) => CopySelectedMedicine();
        private void MenuEditCut_Click(object? sender, EventArgs e) => CutSelectedMedicine();
        private void MenuEditPaste_Click(object? sender, EventArgs e) => PasteMedicine();

        private void UndoLastInventoryAction()
        {
            var action = _historyStack.Pop();
            if (action is null) return;

            switch (action.ActionType)
            {
                case InventoryActionType.Add when action.AfterSnapshot is not null:
                    _medicineRepository.Delete(action.AfterSnapshot.MedicineId);
                    break;
                case InventoryActionType.Delete when action.BeforeSnapshot is not null:
                    _medicineRepository.Add(action.BeforeSnapshot.Clone());
                    break;
                case InventoryActionType.Update when action.BeforeSnapshot is not null:
                    _medicineRepository.Update(action.BeforeSnapshot.Clone());
                    break;
            }

            RefreshData();
            lblStatus.Text = $"Undid: {action.Description}";
        }

        private void CopySelectedMedicine()
        {
            if (dgvMedicines.CurrentRow?.DataBoundItem is not Medicine med) return;
            MedicineClipboardHelper.Copy(med);
            lblStatus.Text = $"Copied '{med.Name}' to clipboard";
        }

        private void CutSelectedMedicine()
        {
            if (dgvMedicines.CurrentRow?.DataBoundItem is not Medicine med) return;
            MedicineClipboardHelper.Copy(med);
            _historyStack.Push(new InventoryAction
            {
                ActionType = InventoryActionType.Delete,
                BeforeSnapshot = med.Clone(),
                Description = $"Cut {med.Name} ({med.MedicineId})"
            });
            _medicineRepository.Delete(med.MedicineId);
            RefreshData();
            lblStatus.Text = $"Cut '{med.Name}' to clipboard";
        }

        private void PasteMedicine()
        {
            var med = MedicineClipboardHelper.Read();
            if (med is null)
            {
                lblStatus.Text = "Clipboard does not contain a Medicine record";
                return;
            }

            _medicineRepository.Add(med);
            _historyStack.Push(new InventoryAction
            {
                ActionType = InventoryActionType.Add,
                AfterSnapshot = med.Clone(),
                Description = $"Pasted {med.Name} ({med.MedicineId})"
            });
            RefreshData();
            lblStatus.Text = $"Pasted '{med.Name}' as {med.MedicineId}";
        }

        public static bool TryGetDroppedJsonFile(IDataObject? data, out string? filePath)
        {
            filePath = null;
            if (data is null || !data.GetDataPresent(DataFormats.FileDrop))
            {
                return false;
            }

            if (data.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0)
            {
                return false;
            }

            var candidate = files[0];
            if (string.IsNullOrWhiteSpace(candidate) ||
                !File.Exists(candidate) ||
                !string.Equals(Path.GetExtension(candidate), ".json", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            filePath = candidate;
            return true;
        }

        private void MainForm_DragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = TryGetDroppedJsonFile(e.Data, out _)
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private void MainForm_DragDrop(object? sender, DragEventArgs e)
        {
            if (!TryGetDroppedJsonFile(e.Data, out var droppedPath) || droppedPath is null) return;

            var confirm = MessageBox.Show(
                $"Load pharmacy snapshot from:\n{droppedPath}?\n\nCurrent in-memory data will be replaced.",
                "Import JSON Data",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                ApplySnapshot(_storageService.Load(droppedPath));
                RefreshData();
                lblStatus.Text = $"Imported snapshot from {Path.GetFileName(droppedPath)}";
            }
            catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(
                    $"Could not import JSON file:\n{ex.Message}",
                    "Import Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            RefreshData();
        }

        private void MenuFileNewMedicine_Click(object? sender, EventArgs e)
        {
            var existingIds = _medicineRepository.GetAll().Select(m => m.MedicineId).ToHashSet();
            using var form = new MedicineForm(_medicineRepository);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                var added = _medicineRepository.GetAll().FirstOrDefault(m => !existingIds.Contains(m.MedicineId));
                if (added is not null)
                {
                    _historyStack.Push(new InventoryAction
                    {
                        ActionType = InventoryActionType.Add,
                        AfterSnapshot = added.Clone(),
                        Description = $"Added {added.Name} ({added.MedicineId})"
                    });
                }
                RefreshData();
            }
        }

        private void MenuFileSaveData_Click(object? sender, EventArgs e)
        {
            var initialDir = Path.GetDirectoryName(_dataFilePath) ?? AppContext.BaseDirectory;
            Directory.CreateDirectory(initialDir);

            using var sfd = new SaveFileDialog
            {
                Filter = "JSON Data Files (*.json)|*.json|All Files (*.*)|*.*",
                FileName = Path.GetFileName(_dataFilePath),
                InitialDirectory = initialDir,
                Title = "Save Pharmacy Data Snapshot"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _storageService.Save(sfd.FileName, BuildSnapshot());
                lblStatus.Text = $"Saved snapshot to {Path.GetFileName(sfd.FileName)}";
                MessageBox.Show($"Pharmacy data saved to:\n{sfd.FileName}", "Save Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show($"Failed to save JSON data: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MenuFileLoadData_Click(object? sender, EventArgs e)
        {
            var dataDir = Path.GetDirectoryName(_dataFilePath);
            using var ofd = new OpenFileDialog
            {
                Filter = "JSON Data Files (*.json)|*.json|All Files (*.*)|*.*",
                InitialDirectory = !string.IsNullOrEmpty(dataDir) && Directory.Exists(dataDir) ? dataDir : AppContext.BaseDirectory,
                Title = "Load Pharmacy Data Snapshot"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                ApplySnapshot(_storageService.Load(ofd.FileName));
                RefreshData();
                lblStatus.Text = $"Loaded snapshot from {Path.GetFileName(ofd.FileName)}";
            }
            catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show($"Failed to load JSON data: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MenuFileExportCsv_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                FileName = $"Pharmacy_Inventory_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                Title = "Export Inventory to CSV"
            };

            if (sfd.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    var csv = CsvExporter.GenerateMedicineCsv(_medicineRepository.GetAll());
                    File.WriteAllText(sfd.FileName, csv);
                    MessageBox.Show(
                        $"Inventory successfully exported to:\n{sfd.FileName}",
                        "Export Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export CSV: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void MenuEditMedicine_Click(object? sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow?.DataBoundItem is Medicine med)
            {
                EditMedicineWithUndo(med);
            }
            else
            {
                MessageBox.Show("Please select a medicine row to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void MenuEditDelete_Click(object? sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow?.DataBoundItem is Medicine med)
            {
                var confirm = MessageBox.Show(
                    $"Are you sure you want to delete '{med.Name}' (ID: {med.MedicineId})?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    _historyStack.Push(new InventoryAction
                    {
                        ActionType = InventoryActionType.Delete,
                        BeforeSnapshot = med.Clone(),
                        Description = $"Deleted {med.Name} ({med.MedicineId})"
                    });
                    _medicineRepository.Delete(med.MedicineId);
                    RefreshData();
                }
            }
            else
            {
                MessageBox.Show("Please select a medicine row to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void MenuEditFind_Click(object? sender, EventArgs e)
        {
            txtSearch.Focus();
            txtSearch.SelectAll();
        }

        private void MenuFilterLowStock_Click(object? sender, EventArgs e)
        {
            _currentFilter = FilterMode.LowStock;
            RefreshData();
        }

        private void MenuFilterExpiring_Click(object? sender, EventArgs e)
        {
            _currentFilter = FilterMode.Expiring;
            RefreshData();
        }

        private void MenuFilterShowAll_Click(object? sender, EventArgs e)
        {
            _currentFilter = FilterMode.All;
            RefreshData();
        }

        private void MenuOperationsNewSale_Click(object? sender, EventArgs e)
        {
            using var form = new SaleForm(_medicineRepository, _saleRepository);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void MenuOperationsPrescription_Click(object? sender, EventArgs e)
        {
            using var form = new PrescriptionForm(_medicineRepository, _prescriptionRepository, _dispenseQueue);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void MenuHelpAbout_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Pharmacy Management System (PMS)\nWindows Programming I (ICT-D-415) — Assignment 2\n\nIntegrates Event-Driven WinForms, GDI+ Charts, Data Structures (List, Dictionary, Queue, Stack), JSON Persistence, Upgraded Controls, Clipboard & Drag-and-Drop.",
                "About PMS",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void MenuFileExit_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
