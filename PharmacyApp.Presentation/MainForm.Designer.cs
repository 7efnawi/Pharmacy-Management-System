using System.Drawing;
using System.Windows.Forms;
using PharmacyApp.Presentation.Controls;

namespace PharmacyApp.Presentation
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // MenuStrip & Menus
        private MenuStrip menuStripMain;
        private ToolStripMenuItem menuFile;
        private ToolStripMenuItem menuFileNewMedicine;
        private ToolStripMenuItem menuFileSaveData;
        private ToolStripMenuItem menuFileLoadData;
        private ToolStripMenuItem menuFileExportCsv;
        private ToolStripMenuItem menuFileExit;

        private ToolStripMenuItem menuEdit;
        private ToolStripMenuItem menuEditUndo;
        private ToolStripMenuItem menuEditCopy;
        private ToolStripMenuItem menuEditCut;
        private ToolStripMenuItem menuEditPaste;
        private ToolStripMenuItem menuEditMedicine;
        private ToolStripMenuItem menuEditDelete;
        private ToolStripMenuItem menuEditFind;

        private ToolStripMenuItem menuView;
        private ToolStripMenuItem menuViewRefresh;
        private ToolStripMenuItem menuViewFilterLow;
        private ToolStripMenuItem menuViewFilterExpiring;
        private ToolStripMenuItem menuViewFilterAll;

        private ToolStripMenuItem menuOperations;
        private ToolStripMenuItem menuOperationsNewSale;
        private ToolStripMenuItem menuOperationsPrescription;
        private ToolStripMenuItem menuOperationsDispenseNext;

        private ToolStripMenuItem menuHelp;
        private ToolStripMenuItem menuHelpAbout;

        // ToolStrip
        private ToolStrip toolStripMain;
        private ToolStripButton btnToolNewMedicine;
        private ToolStripButton btnToolNewSale;
        private ToolStripButton btnToolPrescription;
        private ToolStripButton btnToolUndo;
        private ToolStripButton btnToolSaveData;
        private ToolStripButton btnToolExport;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton btnToolRefresh;
        private ToolStripButton btnToolFilterLow;
        private ToolStripButton btnToolFilterExpiring;
        private ToolStripButton btnToolFilterAll;

        // ContextMenuStrip for DataGridView
        private ContextMenuStrip contextMenuGrid;
        private ToolStripMenuItem menuContextCopy;
        private ToolStripMenuItem menuContextCut;
        private ToolStripMenuItem menuContextPaste;
        private ToolStripMenuItem menuContextEdit;
        private ToolStripMenuItem menuContextDelete;
        private ToolStripMenuItem menuContextNew;
        private ToolStripMenuItem menuContextRefresh;

        // Workspace TabControl, SplitContainer, Grids, Chart & Queue ListView
        private Panel panelSearch;
        private Label lblSearch;
        private TextBox txtSearch;
        private TabControl tabWorkspace;
        private TabPage tabInventory;
        private TabPage tabQueue;
        private TabPage tabSales;
        private SplitContainer splitInventory;
        private DataGridView dgvMedicines;
        private StockChartControl stockChart;
        private Panel panelQueueActions;
        private Button btnDispenseNext;
        private Label lblQueueCount;
        private ListView lvQueue;
        private DataGridView dgvSales;
        private ToolTip toolTipMain;
        private StatusStrip statusStripMain;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblFilterState;
        private ToolStripStatusLabel lblAlertSummary;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStripMain = new MenuStrip();
            this.menuFile = new ToolStripMenuItem();
            this.menuFileNewMedicine = new ToolStripMenuItem();
            this.menuFileSaveData = new ToolStripMenuItem();
            this.menuFileLoadData = new ToolStripMenuItem();
            this.menuFileExportCsv = new ToolStripMenuItem();
            this.menuFileExit = new ToolStripMenuItem();

            this.menuEdit = new ToolStripMenuItem();
            this.menuEditUndo = new ToolStripMenuItem();
            this.menuEditCopy = new ToolStripMenuItem();
            this.menuEditCut = new ToolStripMenuItem();
            this.menuEditPaste = new ToolStripMenuItem();
            this.menuEditMedicine = new ToolStripMenuItem();
            this.menuEditDelete = new ToolStripMenuItem();
            this.menuEditFind = new ToolStripMenuItem();

            this.menuView = new ToolStripMenuItem();
            this.menuViewRefresh = new ToolStripMenuItem();
            this.menuViewFilterLow = new ToolStripMenuItem();
            this.menuViewFilterExpiring = new ToolStripMenuItem();
            this.menuViewFilterAll = new ToolStripMenuItem();

            this.menuOperations = new ToolStripMenuItem();
            this.menuOperationsNewSale = new ToolStripMenuItem();
            this.menuOperationsPrescription = new ToolStripMenuItem();
            this.menuOperationsDispenseNext = new ToolStripMenuItem();

            this.menuHelp = new ToolStripMenuItem();
            this.menuHelpAbout = new ToolStripMenuItem();

            this.toolStripMain = new ToolStrip();
            this.btnToolNewMedicine = new ToolStripButton();
            this.btnToolNewSale = new ToolStripButton();
            this.btnToolPrescription = new ToolStripButton();
            this.btnToolUndo = new ToolStripButton();
            this.btnToolSaveData = new ToolStripButton();
            this.btnToolExport = new ToolStripButton();
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.btnToolRefresh = new ToolStripButton();
            this.btnToolFilterLow = new ToolStripButton();
            this.btnToolFilterExpiring = new ToolStripButton();
            this.btnToolFilterAll = new ToolStripButton();

            this.contextMenuGrid = new ContextMenuStrip(this.components);
            this.menuContextCopy = new ToolStripMenuItem();
            this.menuContextCut = new ToolStripMenuItem();
            this.menuContextPaste = new ToolStripMenuItem();
            this.menuContextEdit = new ToolStripMenuItem();
            this.menuContextDelete = new ToolStripMenuItem();
            this.menuContextNew = new ToolStripMenuItem();
            this.menuContextRefresh = new ToolStripMenuItem();

            this.panelSearch = new Panel();
            this.lblSearch = new Label();
            this.txtSearch = new TextBox();
            this.tabWorkspace = new TabControl();
            this.tabInventory = new TabPage();
            this.tabQueue = new TabPage();
            this.tabSales = new TabPage();
            this.splitInventory = new SplitContainer();
            this.dgvMedicines = new DataGridView();
            this.stockChart = new StockChartControl();
            this.panelQueueActions = new Panel();
            this.btnDispenseNext = new Button();
            this.lblQueueCount = new Label();
            this.lvQueue = new ListView();
            this.dgvSales = new DataGridView();
            this.toolTipMain = new ToolTip(this.components);
            this.statusStripMain = new StatusStrip();
            this.lblStatus = new ToolStripStatusLabel();
            this.lblFilterState = new ToolStripStatusLabel();
            this.lblAlertSummary = new ToolStripStatusLabel();

            ((System.ComponentModel.ISupportInitialize)(this.splitInventory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).BeginInit();

            // 
            // menuStripMain
            // 
            this.menuStripMain.Items.AddRange(new ToolStripItem[] {
                this.menuFile,
                this.menuEdit,
                this.menuView,
                this.menuOperations,
                this.menuHelp
            });
            this.menuStripMain.Location = new Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Size = new Size(1020, 24);
            this.menuStripMain.TabIndex = 0;

            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuFileNewMedicine,
                new ToolStripSeparator(),
                this.menuFileSaveData,
                this.menuFileLoadData,
                this.menuFileExportCsv,
                new ToolStripSeparator(),
                this.menuFileExit
            });
            this.menuFile.Name = "menuFile";
            this.menuFile.Text = "&File";

            // 
            // menuFileNewMedicine
            // 
            this.menuFileNewMedicine.Name = "menuFileNewMedicine";
            this.menuFileNewMedicine.ShortcutKeys = Keys.Control | Keys.N;
            this.menuFileNewMedicine.Text = "&New Medicine";
            this.menuFileNewMedicine.Click += new System.EventHandler(this.MenuFileNewMedicine_Click);

            // 
            // menuFileSaveData
            // 
            this.menuFileSaveData.Name = "menuFileSaveData";
            this.menuFileSaveData.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            this.menuFileSaveData.Text = "&Save Data (JSON)...";
            this.menuFileSaveData.Click += new System.EventHandler(this.MenuFileSaveData_Click);

            // 
            // menuFileLoadData
            // 
            this.menuFileLoadData.Name = "menuFileLoadData";
            this.menuFileLoadData.ShortcutKeys = Keys.Control | Keys.Shift | Keys.O;
            this.menuFileLoadData.Text = "&Load Data (JSON)...";
            this.menuFileLoadData.Click += new System.EventHandler(this.MenuFileLoadData_Click);

            // 
            // menuFileExportCsv
            // 
            this.menuFileExportCsv.Name = "menuFileExportCsv";
            this.menuFileExportCsv.ShortcutKeys = Keys.Control | Keys.S;
            this.menuFileExportCsv.Text = "&Export to CSV...";
            this.menuFileExportCsv.Click += new System.EventHandler(this.MenuFileExportCsv_Click);

            // 
            // menuFileExit
            // 
            this.menuFileExit.Name = "menuFileExit";
            this.menuFileExit.ShortcutKeys = Keys.Alt | Keys.F4;
            this.menuFileExit.Text = "E&xit";
            this.menuFileExit.Click += new System.EventHandler(this.MenuFileExit_Click);

            // 
            // menuEdit
            // 
            this.menuEdit.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuEditUndo,
                new ToolStripSeparator(),
                this.menuEditCopy,
                this.menuEditCut,
                this.menuEditPaste,
                new ToolStripSeparator(),
                this.menuEditMedicine,
                this.menuEditDelete,
                new ToolStripSeparator(),
                this.menuEditFind
            });
            this.menuEdit.Name = "menuEdit";
            this.menuEdit.Text = "&Edit";

            // 
            // menuEditUndo
            // 
            this.menuEditUndo.Name = "menuEditUndo";
            this.menuEditUndo.ShortcutKeyDisplayString = "Ctrl+Z";
            this.menuEditUndo.Text = "&Undo Inventory Change";
            this.menuEditUndo.Click += new System.EventHandler(this.MenuEditUndo_Click);

            // 
            // menuEditCopy
            // 
            this.menuEditCopy.Name = "menuEditCopy";
            this.menuEditCopy.ShortcutKeyDisplayString = "Ctrl+C";
            this.menuEditCopy.Text = "&Copy Medicine";
            this.menuEditCopy.Click += new System.EventHandler(this.MenuEditCopy_Click);

            // 
            // menuEditCut
            // 
            this.menuEditCut.Name = "menuEditCut";
            this.menuEditCut.ShortcutKeyDisplayString = "Ctrl+X";
            this.menuEditCut.Text = "Cu&t Medicine";
            this.menuEditCut.Click += new System.EventHandler(this.MenuEditCut_Click);

            // 
            // menuEditPaste
            // 
            this.menuEditPaste.Name = "menuEditPaste";
            this.menuEditPaste.ShortcutKeyDisplayString = "Ctrl+V";
            this.menuEditPaste.Text = "&Paste Medicine";
            this.menuEditPaste.Click += new System.EventHandler(this.MenuEditPaste_Click);

            // 
            // menuEditMedicine
            // 
            this.menuEditMedicine.Name = "menuEditMedicine";
            this.menuEditMedicine.ShortcutKeys = Keys.F2;
            this.menuEditMedicine.Text = "&Edit Selected...";
            this.menuEditMedicine.Click += new System.EventHandler(this.MenuEditMedicine_Click);

            // 
            // menuEditDelete
            // 
            this.menuEditDelete.Name = "menuEditDelete";
            this.menuEditDelete.ShortcutKeys = Keys.Delete;
            this.menuEditDelete.Text = "&Delete Selected";
            this.menuEditDelete.Click += new System.EventHandler(this.MenuEditDelete_Click);

            // 
            // menuEditFind
            // 
            this.menuEditFind.Name = "menuEditFind";
            this.menuEditFind.ShortcutKeys = Keys.Control | Keys.F;
            this.menuEditFind.Text = "&Find Medicine";
            this.menuEditFind.Click += new System.EventHandler(this.MenuEditFind_Click);

            // 
            // menuView
            // 
            this.menuView.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuViewRefresh,
                new ToolStripSeparator(),
                this.menuViewFilterLow,
                this.menuViewFilterExpiring,
                this.menuViewFilterAll
            });
            this.menuView.Name = "menuView";
            this.menuView.Text = "&View";

            // 
            // menuViewRefresh
            // 
            this.menuViewRefresh.Name = "menuViewRefresh";
            this.menuViewRefresh.ShortcutKeys = Keys.F5;
            this.menuViewRefresh.Text = "&Refresh All";
            this.menuViewRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            // 
            // menuViewFilterLow
            // 
            this.menuViewFilterLow.Name = "menuViewFilterLow";
            this.menuViewFilterLow.ShortcutKeys = Keys.Control | Keys.L;
            this.menuViewFilterLow.Text = "Filter: &Low Stock Only";
            this.menuViewFilterLow.Click += new System.EventHandler(this.MenuFilterLowStock_Click);

            // 
            // menuViewFilterExpiring
            // 
            this.menuViewFilterExpiring.Name = "menuViewFilterExpiring";
            this.menuViewFilterExpiring.ShortcutKeys = Keys.Control | Keys.E;
            this.menuViewFilterExpiring.Text = "Filter: &Expiring Soon Only";
            this.menuViewFilterExpiring.Click += new System.EventHandler(this.MenuFilterExpiring_Click);

            // 
            // menuViewFilterAll
            // 
            this.menuViewFilterAll.Name = "menuViewFilterAll";
            this.menuViewFilterAll.ShortcutKeys = Keys.Control | Keys.A;
            this.menuViewFilterAll.Text = "Show &All Items";
            this.menuViewFilterAll.Click += new System.EventHandler(this.MenuFilterShowAll_Click);

            // 
            // menuOperations
            // 
            this.menuOperations.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuOperationsNewSale,
                this.menuOperationsPrescription,
                new ToolStripSeparator(),
                this.menuOperationsDispenseNext
            });
            this.menuOperations.Name = "menuOperations";
            this.menuOperations.Text = "&Operations";

            // 
            // menuOperationsNewSale
            // 
            this.menuOperationsNewSale.Name = "menuOperationsNewSale";
            this.menuOperationsNewSale.ShortcutKeys = Keys.Control | Keys.O;
            this.menuOperationsNewSale.Text = "Point of &Sale (POS)";
            this.menuOperationsNewSale.Click += new System.EventHandler(this.MenuOperationsNewSale_Click);

            // 
            // menuOperationsPrescription
            // 
            this.menuOperationsPrescription.Name = "menuOperationsPrescription";
            this.menuOperationsPrescription.ShortcutKeys = Keys.Control | Keys.K;
            this.menuOperationsPrescription.Text = "New &Prescription";
            this.menuOperationsPrescription.Click += new System.EventHandler(this.MenuOperationsPrescription_Click);

            // 
            // menuOperationsDispenseNext
            // 
            this.menuOperationsDispenseNext.Name = "menuOperationsDispenseNext";
            this.menuOperationsDispenseNext.ShortcutKeys = Keys.Control | Keys.D;
            this.menuOperationsDispenseNext.Text = "&Dispense Next (FIFO)";
            this.menuOperationsDispenseNext.Click += new System.EventHandler(this.BtnDispenseNext_Click);

            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuHelpAbout
            });
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Text = "&Help";

            // 
            // menuHelpAbout
            // 
            this.menuHelpAbout.Name = "menuHelpAbout";
            this.menuHelpAbout.ShortcutKeys = Keys.F1;
            this.menuHelpAbout.Text = "&About PMS";
            this.menuHelpAbout.Click += new System.EventHandler(this.MenuHelpAbout_Click);

            // 
            // toolStripMain
            // 
            this.toolStripMain.Items.AddRange(new ToolStripItem[] {
                this.btnToolNewMedicine,
                this.btnToolNewSale,
                this.btnToolPrescription,
                this.btnToolUndo,
                this.btnToolSaveData,
                this.btnToolExport,
                this.toolStripSeparator1,
                this.btnToolRefresh,
                this.btnToolFilterLow,
                this.btnToolFilterExpiring,
                this.btnToolFilterAll
            });
            this.toolStripMain.Location = new Point(0, 24);
            this.toolStripMain.Name = "toolStripMain";
            this.toolStripMain.Size = new Size(1020, 25);
            this.toolStripMain.TabIndex = 1;

            // 
            // btnToolNewMedicine
            // 
            this.btnToolNewMedicine.Name = "btnToolNewMedicine";
            this.btnToolNewMedicine.Text = "➕ New Med";
            this.btnToolNewMedicine.ToolTipText = "Register New Medicine (Ctrl+N)";
            this.btnToolNewMedicine.Click += new System.EventHandler(this.MenuFileNewMedicine_Click);

            // 
            // btnToolNewSale
            // 
            this.btnToolNewSale.Name = "btnToolNewSale";
            this.btnToolNewSale.Text = "🛒 New Sale";
            this.btnToolNewSale.ToolTipText = "Point of Sale Checkout (Ctrl+O)";
            this.btnToolNewSale.Click += new System.EventHandler(this.MenuOperationsNewSale_Click);

            // 
            // btnToolPrescription
            // 
            this.btnToolPrescription.Name = "btnToolPrescription";
            this.btnToolPrescription.Text = "💊 Prescription";
            this.btnToolPrescription.ToolTipText = "Archive Prescription (Ctrl+K)";
            this.btnToolPrescription.Click += new System.EventHandler(this.MenuOperationsPrescription_Click);

            // 
            // btnToolUndo
            // 
            this.btnToolUndo.Name = "btnToolUndo";
            this.btnToolUndo.Text = "↩️ Undo";
            this.btnToolUndo.ToolTipText = "Undo Last Inventory Action (Ctrl+Z)";
            this.btnToolUndo.Click += new System.EventHandler(this.MenuEditUndo_Click);

            // 
            // btnToolSaveData
            // 
            this.btnToolSaveData.Name = "btnToolSaveData";
            this.btnToolSaveData.Text = "💾 Save";
            this.btnToolSaveData.ToolTipText = "Save JSON Data Snapshot (Ctrl+Shift+S)";
            this.btnToolSaveData.Click += new System.EventHandler(this.MenuFileSaveData_Click);

            // 
            // btnToolExport
            // 
            this.btnToolExport.Name = "btnToolExport";
            this.btnToolExport.Text = "📄 Export CSV";
            this.btnToolExport.ToolTipText = "Export Inventory to CSV (Ctrl+S)";
            this.btnToolExport.Click += new System.EventHandler(this.MenuFileExportCsv_Click);

            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new Size(6, 25);

            // 
            // btnToolRefresh
            // 
            this.btnToolRefresh.Name = "btnToolRefresh";
            this.btnToolRefresh.Text = "🔄 Refresh (F5)";
            this.btnToolRefresh.ToolTipText = "Refresh Data (F5)";
            this.btnToolRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            // 
            // btnToolFilterLow
            // 
            this.btnToolFilterLow.Name = "btnToolFilterLow";
            this.btnToolFilterLow.Text = "⚠️ Low Stock";
            this.btnToolFilterLow.ToolTipText = "Show Low Stock Items Only (Ctrl+L)";
            this.btnToolFilterLow.Click += new System.EventHandler(this.MenuFilterLowStock_Click);

            // 
            // btnToolFilterExpiring
            // 
            this.btnToolFilterExpiring.Name = "btnToolFilterExpiring";
            this.btnToolFilterExpiring.Text = "⏳ Expiring";
            this.btnToolFilterExpiring.ToolTipText = "Show Expiring Items Only (Ctrl+E)";
            this.btnToolFilterExpiring.Click += new System.EventHandler(this.MenuFilterExpiring_Click);

            // 
            // btnToolFilterAll
            // 
            this.btnToolFilterAll.Name = "btnToolFilterAll";
            this.btnToolFilterAll.Text = "📋 Show All";
            this.btnToolFilterAll.ToolTipText = "Clear Filters and Show All Items (Ctrl+A)";
            this.btnToolFilterAll.Click += new System.EventHandler(this.MenuFilterShowAll_Click);

            // 
            // contextMenuGrid
            // 
            this.contextMenuGrid.Items.AddRange(new ToolStripItem[] {
                this.menuContextCopy,
                this.menuContextCut,
                this.menuContextPaste,
                new ToolStripSeparator(),
                this.menuContextEdit,
                this.menuContextDelete,
                new ToolStripSeparator(),
                this.menuContextNew,
                this.menuContextRefresh
            });
            this.contextMenuGrid.Name = "contextMenuGrid";
            this.contextMenuGrid.Size = new Size(215, 160);

            // 
            // menuContextCopy
            // 
            this.menuContextCopy.Name = "menuContextCopy";
            this.menuContextCopy.Text = "📋 Copy Medicine (Ctrl+C)";
            this.menuContextCopy.Click += new System.EventHandler(this.MenuEditCopy_Click);

            // 
            // menuContextCut
            // 
            this.menuContextCut.Name = "menuContextCut";
            this.menuContextCut.Text = "✂️ Cut Medicine (Ctrl+X)";
            this.menuContextCut.Click += new System.EventHandler(this.MenuEditCut_Click);

            // 
            // menuContextPaste
            // 
            this.menuContextPaste.Name = "menuContextPaste";
            this.menuContextPaste.Text = "📥 Paste Medicine (Ctrl+V)";
            this.menuContextPaste.Click += new System.EventHandler(this.MenuEditPaste_Click);

            // 
            // menuContextEdit
            // 
            this.menuContextEdit.Name = "menuContextEdit";
            this.menuContextEdit.Text = "✏️ Edit Medicine Details (F2)";
            this.menuContextEdit.Click += new System.EventHandler(this.MenuEditMedicine_Click);

            // 
            // menuContextDelete
            // 
            this.menuContextDelete.Name = "menuContextDelete";
            this.menuContextDelete.Text = "🗑️ Delete Medicine (Delete)";
            this.menuContextDelete.Click += new System.EventHandler(this.MenuEditDelete_Click);

            // 
            // menuContextNew
            // 
            this.menuContextNew.Name = "menuContextNew";
            this.menuContextNew.Text = "➕ Register New Medicine";
            this.menuContextNew.Click += new System.EventHandler(this.MenuFileNewMedicine_Click);

            // 
            // menuContextRefresh
            // 
            this.menuContextRefresh.Name = "menuContextRefresh";
            this.menuContextRefresh.Text = "🔄 Refresh List";
            this.menuContextRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            // 
            // panelSearch
            // 
            this.panelSearch.Dock = DockStyle.Top;
            this.panelSearch.Height = 45;
            this.panelSearch.Padding = new Padding(10, 8, 10, 8);
            this.panelSearch.Controls.Add(this.txtSearch);
            this.panelSearch.Controls.Add(this.lblSearch);
            this.panelSearch.TabIndex = 2;

            // 
            // lblSearch
            // 
            this.lblSearch.Location = new Point(12, 12);
            this.lblSearch.Size = new Size(130, 20);
            this.lblSearch.Text = "🔍 Search (Ctrl+F):";
            this.lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // 
            // txtSearch
            // 
            this.txtSearch.Location = new Point(150, 10);
            this.txtSearch.Size = new Size(320, 25);
            this.txtSearch.PlaceholderText = "Search by Medicine Name or Category...";
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);

            // 
            // dgvMedicines
            // 
            this.dgvMedicines.Dock = DockStyle.Fill;
            this.dgvMedicines.AutoGenerateColumns = false;
            this.dgvMedicines.ReadOnly = true;
            this.dgvMedicines.AllowUserToAddRows = false;
            this.dgvMedicines.AllowUserToDeleteRows = false;
            this.dgvMedicines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicines.MultiSelect = false;
            this.dgvMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedicines.ContextMenuStrip = this.contextMenuGrid;
            this.dgvMedicines.TabIndex = 3;
            this.dgvMedicines.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvMedicines_CellDoubleClick);
            this.dgvMedicines.SelectionChanged += new System.EventHandler(this.DgvMedicines_SelectionChanged);

            // 
            // stockChart
            // 
            this.stockChart.Dock = DockStyle.Fill;
            this.stockChart.BorderStyle = BorderStyle.FixedSingle;

            // 
            // splitInventory — resizable chart (top) + grid (bottom)
            // 
            this.splitInventory.Dock = DockStyle.Fill;
            this.splitInventory.Orientation = Orientation.Horizontal;
            this.splitInventory.SplitterDistance = 190;
            this.splitInventory.Panel1MinSize = 120;
            this.splitInventory.Panel2MinSize = 150;
            this.splitInventory.Panel1.Controls.Add(this.stockChart);
            this.splitInventory.Panel2.Controls.Add(this.dgvMedicines);

            // 
            // tabInventory
            // 
            this.tabInventory.Text = "📦 Inventory & Stock Chart";
            this.tabInventory.Padding = new Padding(4);
            this.tabInventory.Controls.Add(this.splitInventory);

            // 
            // lvQueue & panelQueueActions
            // 
            this.btnDispenseNext.Text = "✔ Dispense Next (FIFO)";
            this.btnDispenseNext.Location = new Point(10, 8);
            this.btnDispenseNext.Size = new Size(215, 28);
            this.btnDispenseNext.BackColor = Color.SeaGreen;
            this.btnDispenseNext.ForeColor = Color.White;
            this.btnDispenseNext.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnDispenseNext.Click += new System.EventHandler(this.BtnDispenseNext_Click);

            this.lblQueueCount.Location = new Point(235, 13);
            this.lblQueueCount.Size = new Size(300, 20);
            this.lblQueueCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblQueueCount.Text = "Pending in FIFO Queue: 0";

            this.panelQueueActions.Dock = DockStyle.Top;
            this.panelQueueActions.Height = 44;
            this.panelQueueActions.Controls.Add(this.btnDispenseNext);
            this.panelQueueActions.Controls.Add(this.lblQueueCount);

            this.lvQueue.Dock = DockStyle.Fill;
            this.lvQueue.View = View.Details;
            this.lvQueue.FullRowSelect = true;
            this.lvQueue.GridLines = true;
            this.lvQueue.Columns.Add("Ref ID", 90);
            this.lvQueue.Columns.Add("Patient Name", 190);
            this.lvQueue.Columns.Add("Doctor Name", 190);
            this.lvQueue.Columns.Add("Date", 110);
            this.lvQueue.Columns.Add("Items", 70);
            this.lvQueue.Columns.Add("Notes", 280);

            // 
            // tabQueue
            // 
            this.tabQueue.Text = "⏳ Dispensing Queue (0)";
            this.tabQueue.Padding = new Padding(4);
            this.tabQueue.Controls.Add(this.lvQueue);
            this.tabQueue.Controls.Add(this.panelQueueActions);

            // 
            // dgvSales & tabSales
            // 
            this.dgvSales.Dock = DockStyle.Fill;
            this.dgvSales.AutoGenerateColumns = false;
            this.dgvSales.ReadOnly = true;
            this.dgvSales.AllowUserToAddRows = false;
            this.dgvSales.AllowUserToDeleteRows = false;
            this.dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSales.MultiSelect = false;
            this.dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.tabSales.Text = "🧾 Sales History (0)";
            this.tabSales.Padding = new Padding(4);
            this.tabSales.Controls.Add(this.dgvSales);

            // 
            // tabWorkspace
            // 
            this.tabWorkspace.Dock = DockStyle.Fill;
            this.tabWorkspace.TabIndex = 5;
            this.tabWorkspace.Controls.Add(this.tabInventory);
            this.tabWorkspace.Controls.Add(this.tabQueue);
            this.tabWorkspace.Controls.Add(this.tabSales);
            this.tabWorkspace.SelectedIndexChanged += new System.EventHandler(this.TabWorkspace_SelectedIndexChanged);

            this.toolTipMain.SetToolTip(this.txtSearch, "Type medicine name, category, or ID to filter live");
            this.toolTipMain.SetToolTip(this.btnDispenseNext, "Dequeue oldest prescription (FIFO) and deduct inventory");

            // 
            // statusStripMain
            // 
            this.statusStripMain.Items.AddRange(new ToolStripItem[] {
                this.lblStatus,
                this.lblFilterState,
                this.lblAlertSummary
            });
            this.statusStripMain.Location = new Point(0, 578);
            this.statusStripMain.Name = "statusStripMain";
            this.statusStripMain.Size = new Size(1020, 22);
            this.statusStripMain.TabIndex = 4;

            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(40, 17);
            this.lblStatus.Text = "Ready";

            // 
            // lblFilterState
            // 
            this.lblFilterState.Name = "lblFilterState";
            this.lblFilterState.Size = new Size(80, 17);
            this.lblFilterState.Text = "View: All Items";
            this.lblFilterState.ForeColor = Color.DarkSlateGray;

            // 
            // lblAlertSummary
            // 
            this.lblAlertSummary.Name = "lblAlertSummary";
            this.lblAlertSummary.Spring = true;
            this.lblAlertSummary.TextAlign = ContentAlignment.MiddleRight;
            this.lblAlertSummary.Text = "No alerts";

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1020, 620);
            this.Controls.Add(this.tabWorkspace);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.toolStripMain);
            this.Controls.Add(this.menuStripMain);
            this.Controls.Add(this.statusStripMain);
            this.MainMenuStrip = this.menuStripMain;
            this.KeyPreview = true;
            this.Name = "MainForm";
            this.AllowDrop = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Pharmacy Management System — Windows Programming I";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new FormClosingEventHandler(this.MainForm_FormClosing);
            this.KeyDown += new KeyEventHandler(this.MainForm_KeyDown);
            this.DragEnter += new DragEventHandler(this.MainForm_DragEnter);
            this.DragDrop += new DragEventHandler(this.MainForm_DragDrop);

            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.toolStripMain.ResumeLayout(false);
            this.toolStripMain.PerformLayout();
            this.contextMenuGrid.ResumeLayout(false);
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitInventory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).EndInit();
            this.statusStripMain.ResumeLayout(false);
            this.statusStripMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
