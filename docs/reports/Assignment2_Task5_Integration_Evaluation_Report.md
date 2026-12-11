# Assignment 2 — Task 5 Report: Integration, Demonstration & Critical Evaluation

**Unit:** Windows Programming I (`ICT-D-415`) — NCT Software Engineering Year 4  
**Project:** Pharmacy Management System (`PharmacyApp`) — Extended from Assignment 1  
**Criteria Covered:** `P13`, `P7`, `P8` (Pass) & `D1`, `D2` (Distinction)  
**Date:** 2026-12-11  

---

## 1. Master Changelog: Modifications & Additions (Assignment 1 → Assignment 2)

| Area | Assignment 1 Baseline | Assignment 2 Additions & Modifications | Task |
| :--- | :--- | :--- | :---: |
| **Data Structures** | `List<T>` only in repositories ($O(n)$ ID scans) | Added $O(1)$ `Dictionary<string, T>` secondary indexes + `IdSequenceHelper`; added `PrescriptionDispenseQueue` (`Queue<Prescription>`); added `InventoryHistoryStack` (`Stack<InventoryAction>`) + `Medicine.Clone()`. | Task 1 (`P9`, `M2`) |
| **File Persistence** | Volatile in-memory state lost on exit | Added `PharmacyDataSnapshot`, `IDataStorageService`, `JsonDataStorageService` (`FileStream` Open/Read/Write/Flush/Close + atomic `.tmp` swap + `.corrupt.bak`), `LoadAll()` hydration, and auto-load/auto-save on `MainForm`. | Task 2 (`P10`, `M2`) |
| **Windows Controls** | Numeric `TextBox` inputs, bottom `Label` errors, flat `TableLayoutPanel`, redundant boolean grid columns | Upgraded numeric inputs to `NumericUpDown`, added `ErrorProvider` & `ToolTip`, added `GroupBox` (`SaleForm`), upgraded notes to `RichTextBox` (`PrescriptionForm`), upgraded `MainForm` to `TabControl` (`Inventory`, `Dispensing Queue`, `Sales History`) + `SplitContainer` + `ListView` + `dgvSales`, set `dgvMedicines.AutoGenerateColumns = false`. | Task 3 (`P11`, `M3`) |
| **Clipboard & Drag-Drop** | None | Added `MedicineClipboardHelper` (dual `DataObject`: `PharmacyApp.MedicineJson` + `UnicodeText`), `Ctrl+C`/`X`/`V` with `!txtSearch.Focused` guard, `SaleForm` Catalog → Cart `DragDropEffects.Copy`, and `MainForm` `.json` `FileDrop`. | Task 4 (`P12`, `M4`) |
| **Menus, Commands & Flows** | 13 commands in `AppCommands` | Expanded to **20 commands** (`Save Data`, `Load Data`, `Undo`, `Copy`, `Cut`, `Paste`, `Dispense Next`), wired into `MenuStrip`, `ToolStrip`, `ContextMenuStrip`, `KeyDown`, and dynamic `UpdateCommandStates()`. | Task 5 (`P13`, `D2`) |

---

## 2. Full System Integration Architecture (`P13`)

```mermaid
flowchart TB
    User["Pharmacist / Cashier"] --> Inputs["Menus (20) | ToolStrip | ContextMenu | Shortcuts | Drag-and-Drop"]
    Inputs --> Main["MainForm (TabControl + SplitContainer + ToolTip)"]
    Main -->|Inventory Tab| GridChart["dgvMedicines + GDI+ StockChartControl"]
    Main -->|Queue Tab| QueueUI["lvQueue (ListView) + Dispense Next (FIFO)"]
    Main -->|Sales Tab| SalesUI["dgvSales (Sales Ledger)"]
    Main -->|Clipboard| Clip["MedicineClipboardHelper (JSON + UnicodeText)"]
    Main -->|Dialogs| Forms["MedicineForm / SaleForm / PrescriptionForm (NumericUpDown + ErrorProvider + RichTextBox)"]
    Forms --> Domain["Repositories (List + O(1) Dictionary) | PrescriptionDispenseQueue | InventoryHistoryStack"]
    Main --> Storage["JsonDataStorageService (Data\\pharmacy_data.json)"]
    Storage --> Domain
```

### Expanded `AppCommands` Additions (13 → 20 Commands)
| Command ID | Command Name | Menu / Toolbar / Context | Shortcut | Dynamic Enable Condition |
| :--- | :--- | :--- | :---: | :--- |
| `CMD_FILE_SAVE_DATA` | Save Data (JSON) | File Menu + ToolStrip | `Ctrl+Shift+S` | Always enabled |
| `CMD_FILE_LOAD_DATA` | Load Data (JSON) | File Menu | `Ctrl+Shift+O` | Always enabled |
| `CMD_EDIT_UNDO` | Undo Inventory Change | Edit Menu + ToolStrip | `Ctrl+Z` | Enabled when `_historyStack.CanUndo` |
| `CMD_EDIT_COPY` | Copy Medicine | Edit Menu + Context Menu | `Ctrl+C` | Enabled when row selected |
| `CMD_EDIT_CUT` | Cut Medicine | Edit Menu + Context Menu | `Ctrl+X` | Enabled when row selected |
| `CMD_EDIT_PASTE` | Paste Medicine | Edit Menu + Context Menu | `Ctrl+V` | Always enabled (`null`-safe read) |
| `CMD_OP_DISPENSE_NEXT` | Dispense Next (FIFO) | Operations Menu + Queue Button | `Ctrl+D` | Enabled when `_dispenseQueue.Count > 0` |

---

## 3. Demonstration of Integrated Workflows (`P8` & `P13`)

Verified automatically in `PharmacyApp.Tests/Integration/Assignment2ScenarioTests.cs`:
1. **Scenario 1 — Data Structures, Undo & JSON Restart Persistence:** Adds medicine, edits price, rolls back via LIFO `InventoryHistoryStack`, archives and enqueues a prescription in `PrescriptionDispenseQueue`, dequeues FIFO head and deducts stock, saves JSON snapshot, reloads into fresh empty repositories, and confirms exact state and ID sequence continuity.
2. **Scenario 2 — Clipboard Copy/Cut/Paste & Undo Recovery:** Builds dual-format `DataObject`, cuts item to `InventoryHistoryStack`, restores via Undo (`MED-001`), and pastes cloned item with cleared ID receiving fresh `MED-002`.
3. **Scenario 3 — `SaleForm` Drag-and-Drop (`DragDropEffects.Copy`):** Calls `TryAddMedicineToCart` cleanly while preserving catalog stock until checkout completes.
4. **Scenario 4 — Defensive File Error Handling:** Simulates corrupt JSON load and confirms `.corrupt.bak` preservation plus safe `InvalidDataException`.
5. **Scenario 5 — Unified Command Registry Integrity:** Verifies all 20 `AppCommands` entries maintain unique Command IDs and non-colliding shortcuts.

---

## 4. Critical Integration Evaluation Across All 9 Course Topics (`D2`)

| Course Topic | Contribution in Updated System | Integration Synergy & Critical Assessment |
| :--- | :--- | :--- |
| **1. Events & Event Handling** | Coordinates `Load`, `FormClosing`, `TextChanged`, `DragEnter`/`DragDrop`, `SelectionChanged`, and `Click`. | `RefreshData()` acts as the single UI synchronization hub updating `dgvMedicines`, `StockChartControl`, `lvQueue`, `dgvSales`, and `UpdateCommandStates()` together. |
| **2. Graphics & Drawing (GDI+)** | `StockChartControl` renders stock bars with red/amber/green severity coding and dashed threshold line. | Now lives inside a horizontal `SplitContainer`, allowing pharmacists to resize the chart dynamically and automatically benefiting from every Paste, Undo, FileDrop, or FIFO Dispense. |
| **3. Keyboard, Mouse & Input** | `KeyPreview = true`, global shortcuts, `SystemInformation.DragSize`, and `NumericUpDown` bounds. | Guarding `!txtSearch.Focused` prevents `Ctrl+C`/`X`/`V`/`Z`/`A`/`Delete` from colliding with search-box text editing. |
| **4. Menus, Commands & Resources** | 20 centralized `AppCommands` accessible via MenuStrip, ToolStrip, ContextMenu, and Shortcuts. | Using `ShortcutKeyDisplayString` on Clipboard/Undo menu items displays shortcuts visually while letting `MainForm_KeyDown` enforce focus safety. |
| **5. Forms** | Modal `MedicineForm`, `SaleForm`, `PrescriptionForm` + tabbed `MainForm`. | `TabControl` exposes Queue and Sales History cleanly without modal fatigue, while keeping `ShowDialog()` for transactional workflows. |
| **6. Data Structures** | `List<T>`, `Dictionary<string, T>`, `Queue<Prescription>`, `Stack<InventoryAction>`. | `Dictionary` eliminates $O(n)$ stock checks during POS & FIFO dispensing; `Stack` + `Medicine.Clone()` enable safe non-corrupting Undo across Add/Edit/Delete/Cut/Paste. |
| **7. File Handling & Persistence** | `JsonDataStorageService` (`FileStream` + atomic `.tmp` swap + `.corrupt.bak`). | Bridges volatile in-memory structures to persistent disk storage (`Data\pharmacy_data.json`) with zero external DB overhead and clean error prompts on `FormClosing`. |
| **8. Windows Controls** | `NumericUpDown`, `ErrorProvider`, `RichTextBox`, `GroupBox`, `TabControl`, `SplitContainer`, `ListView`, `ToolTip`. | Eliminates invalid numeric text at input boundaries and removes auto-generated redundant boolean columns from `dgvMedicines`. |
| **9. Clipboard & Drag-and-Drop** | Dual-format `MedicineClipboardHelper`, `SaleForm` cart Drag-Drop, `MainForm` `.json` FileDrop. | Speeds up repetitive SKU creation (`Copy`/`Paste`), accelerates cashier checkout (drag row into cart), and makes backup restoration 1-step (drag `.json` file onto window). |

---

## 5. Updated Usability Evaluation Summary (`D1`)

- **Improvements Verified Over Assignment 1:**
  1. Replaced fragile numeric text fields with bounded `NumericUpDown` + anchored `ErrorProvider` icons (directly addressing Assignment 1 usability feedback).
  2. Made the GDI+ stock chart resizable via `SplitContainer` and hid raw boolean flags on `dgvMedicines`.
  3. Eliminated volatile data loss via startup/shutdown JSON persistence, `.tmp` atomic saves, and one-step `Ctrl+Z` Undo.
- **Remaining Trade-Offs & Future Enhancements:**
  1. `Undo` (`InventoryHistoryStack`) covers inventory CRUD, Cut, and Paste, while finalized `Sale` transactions are intentionally immutable audit records.
  2. Switching from JSON snapshot storage to SQLite in a future multi-terminal deployment would only require implementing `IMedicineRepository`/`ISaleRepository`/`IPrescriptionRepository` without modifying any WinForms UI code.

---

## 6. Final Verification Evidence

- **Command Run:** `dotnet test "PharmacyApp.Tests\PharmacyApp.Tests.csproj" --no-restore /p:UseSharedCompilation=false`
  - **Result:** **57 / 57 Passed (100%)** (`Failed: 0, Skipped: 0`) — covers all 33 Assignment 1 tests + 24 new Assignment 2 unit & integration tests.
- **Command Run:** `dotnet build "PharmacyApp.Presentation\PharmacyApp.Presentation.csproj" --no-restore /p:UseSharedCompilation=false`
  - **Result:** **Build succeeded — 0 Warning(s), 0 Error(s)**.
