// PharmacyApp.Presentation/Constants/AppCommands.cs
using System.Collections.Generic;

namespace PharmacyApp.Presentation.Constants
{
    public record CommandDescriptor(
        string CommandId,
        string Name,
        string Category,
        string ShortcutText,
        string Description,
        string ResourceId);

    public static class AppCommands
    {
        // Command IDs — Assignment 1 + Assignment 2
        public const string CmdNewMedicine       = "CMD_FILE_NEW_MEDICINE";
        public const string CmdSaveData          = "CMD_FILE_SAVE_DATA";
        public const string CmdLoadData          = "CMD_FILE_LOAD_DATA";
        public const string CmdExportCsv         = "CMD_FILE_EXPORT_CSV";
        public const string CmdExit              = "CMD_FILE_EXIT";
        public const string CmdUndo              = "CMD_EDIT_UNDO";
        public const string CmdCopy              = "CMD_EDIT_COPY";
        public const string CmdCut               = "CMD_EDIT_CUT";
        public const string CmdPaste             = "CMD_EDIT_PASTE";
        public const string CmdEditMedicine      = "CMD_EDIT_MEDICINE";
        public const string CmdDeleteMedicine    = "CMD_EDIT_DELETE";
        public const string CmdSearch            = "CMD_VIEW_SEARCH";
        public const string CmdRefresh           = "CMD_VIEW_REFRESH";
        public const string CmdFilterLowStock    = "CMD_VIEW_FILTER_LOW";
        public const string CmdFilterExpiring    = "CMD_VIEW_FILTER_EXPIRY";
        public const string CmdFilterAll         = "CMD_VIEW_FILTER_ALL";
        public const string CmdNewSale           = "CMD_OP_NEW_SALE";
        public const string CmdPrescription      = "CMD_OP_PRESCRIPTION";
        public const string CmdDispenseNext      = "CMD_OP_DISPENSE_NEXT";
        public const string CmdAbout             = "CMD_HELP_ABOUT";

        // Resource IDs
        public const string IdrMenuMain          = "IDR_MENU_MAIN";
        public const string IdrMenuContextGrid   = "IDR_MENU_CONTEXT_GRID";
        public const string IdrToolbarMain       = "IDR_TOOLBAR_MAIN";
        public const string IddMedicineDialog    = "IDD_MEDICINE_DIALOG";
        public const string IddSaleDialog        = "IDD_SALE_DIALOG";
        public const string IddPrescriptionDialog= "IDD_PRESCRIPTION_DIALOG";
        public const string IddAboutDialog       = "IDD_ABOUT_DIALOG";
        public const string IdaMainAccelerators  = "IDA_MAIN_ACCELERATORS";

        private static readonly List<CommandDescriptor> _commands = new()
        {
            new(CmdNewMedicine,    "New Medicine",       "File",       "Ctrl+N",       "Registers a new drug SKU into repository",            IddMedicineDialog),
            new(CmdSaveData,       "Save Data (JSON)",   "File",       "Ctrl+Shift+S", "Saves persistent pharmacy snapshot to JSON file",     IdrMenuMain),
            new(CmdLoadData,       "Load Data (JSON)",   "File",       "Ctrl+Shift+O", "Loads persistent pharmacy snapshot from JSON file",   IdrMenuMain),
            new(CmdExportCsv,      "Export to CSV",      "File",       "Ctrl+S",       "Exports inventory snapshot to CSV file",              IdrMenuMain),
            new(CmdExit,           "Exit",               "File",       "Alt+F4",       "Safely saves and closes application",                 IdrMenuMain),
            new(CmdUndo,           "Undo",               "Edit",       "Ctrl+Z",       "Rolls back latest inventory change via LIFO stack",  IdrMenuMain),
            new(CmdCopy,           "Copy Medicine",      "Edit",       "Ctrl+C",       "Copies selected medicine record to Clipboard",        IdrMenuContextGrid),
            new(CmdCut,            "Cut Medicine",       "Edit",       "Ctrl+X",       "Cuts selected medicine to Clipboard with Undo support",IdrMenuContextGrid),
            new(CmdPaste,          "Paste Medicine",     "Edit",       "Ctrl+V",       "Pastes cloned medicine from Clipboard as new SKU",    IdrMenuContextGrid),
            new(CmdEditMedicine,   "Edit Selected",      "Edit",       "F2",           "Opens edit dialog for selected medicine",             IddMedicineDialog),
            new(CmdDeleteMedicine, "Delete Selected",    "Edit",       "Delete",       "Removes selected medicine with Undo snapshot",        IdrMenuContextGrid),
            new(CmdSearch,         "Find Medicine",      "Edit",       "Ctrl+F",       "Shifts focus to live search input box",               IdrMenuMain),
            new(CmdRefresh,        "Refresh All",        "View",       "F5",           "Reloads grids, queue, and GDI+ stock chart",          IdrToolbarMain),
            new(CmdFilterLowStock, "Filter: Low Stock",  "View",       "Ctrl+L",       "Restricts view to medicines below minimum threshold", IdrToolbarMain),
            new(CmdFilterExpiring, "Filter: Expiring",   "View",       "Ctrl+E",       "Restricts view to medicines expiring within 30 days", IdrToolbarMain),
            new(CmdFilterAll,      "Show All SKUs",      "View",       "Ctrl+A",       "Clears filters and displays full inventory",          IdrToolbarMain),
            new(CmdNewSale,        "Point of Sale (POS)","Operations", "Ctrl+O",       "Opens checkout register with Drag-and-Drop cart",     IddSaleDialog),
            new(CmdPrescription,   "New Prescription",   "Operations", "Ctrl+K",       "Archives prescription and enqueues for FIFO dispensing",IddPrescriptionDialog),
            new(CmdDispenseNext,   "Dispense Next (FIFO)","Operations","Ctrl+D",       "Dequeues oldest prescription and deducts inventory",  IdrMenuMain),
            new(CmdAbout,          "About PMS",          "Help",       "F1",           "Displays application version and academic credits",   IddAboutDialog)
        };

        public static IReadOnlyList<CommandDescriptor> GetAllCommands() => _commands;
    }
}
