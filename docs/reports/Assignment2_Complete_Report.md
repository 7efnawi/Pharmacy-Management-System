# Windows Programming I (ICT-D-415) — Assignment 2 Complete Submission Report
## Pharmacy Management System (PMS) | C# Windows Forms (.NET 10)

---

## 1. Student and Assignment Information

| Field | Value |
| :--- | :--- |
| **Institution** | New Cairo Technological University (NCT) — Faculty of Industry & Energy Technology |
| **Qualification** | Bachelor of Technology in Information Technology (Software Engineering Track) — Year 4 |
| **Unit Title** | Windows Programming 1 (`ICT-D-415`) |
| **Assignment No.** | **2** *(Modifying & Extending Assignment 1 Application)* |
| **Team Members** | Yousef Mahmoud (`@7efnawi`) • Malak Mostafa • Youmna Mohammed • Maria Emad |
| **Hand Out Date** | 8 December 2026 |
| **Hand In Date** | 15 December 2026 |
| **Assessor Name** | Dr. Sara Medhat |
| **IV Name** | Dr. Rasha Stohy |
| **GitHub Repository (v2)** | https://github.com/7efnawi/Pharmacy-Management-System/tree/v2 |

---

## 2. Assessment Criteria Coverage Matrix (Copied from Assignment Brief)

| LO1 | Grade | Criteria | Task | Status | LO2 | Grade | Criteria | Task | Status |
| :---: | :---: | :--- | :---: | :---: | :---: | :---: | :--- | :---: | :---: |
| **LO1** | P | **P1** – Identify application users, problem, and requirements. | A1 1.1 | ✅ | **LO2** | P | **P5** – Design menus, commands, and resources. | A1 3.1 | ✅ |
| | P | **P2** – Demonstrate events and event handling. | A1 1.2 | ✅ | | P | **P6** – Design forms and suitable controls. | A1 3.1–3.2 | ✅ |
| | P | **P3** – Apply keyboard, mouse, and user input. | A1 1.3 | ✅ | | P | **P7** – Integrate application components. | A1 5.1 / A2 5.1 | ✅ |
| | P | **P4** – Apply graphics and drawing. | A1 1.4 | ✅ | | P | **P8** – Demonstrate application behavior. | A1 5.2 / A2 5.2 | ✅ |
| | M | **M1** – Analyze event flow and interaction. | A1 1.5 | ✅ | | P | **P9** – Select and apply suitable data structures for application records and operations. | **A2 1.1–1.3** | ✅ |
| | D | **D1** – Evaluate usability and improve design. | A1 5.3 / A2 5.3 | ✅ | | P | **P10** – Apply file handling and persistent data operations. | **A2 2.1–2.3** | ✅ |
| | | | | | | P | **P11** – Review and update Windows controls in application forms. | **A2 3.1–3.2** | ✅ |
| | | | | | | P | **P12** – Apply Clipboard operations and Drag-and-Drop. | **A2 4.1–4.3** | ✅ |
| | | | | | | P | **P13** – Integrate all new features into original application. | **A2 5.1** | ✅ |
| | | | | | | M | **M2** – Justify data structure and file-handling decisions. | **A2 1.2, 2.1–2.3** | ✅ |
| | | | | | | M | **M3** – Justify design and resource decisions. | **A2 3.3** | ✅ |
| | | | | | | M | **M4** – Justify Clipboard and Drag-and-Drop design decisions. | **A2 4.1–4.3** | ✅ |
| | | | | | | D | **D2** – Evaluate the integrated application, including the new features. | **A2 5.3–5.4** | ✅ |

**Student Declaration:**  
*"I certify that this assignment is my own work, written in my own words. Any other person's work included in my assignment is referenced / acknowledged."*

---

## 3. Master Changelog: Modifications & Additions (Assignment 1 → Assignment 2)

This submission directly modifies and extends the Assignment 1 `PharmacyApp` solution without creating a separate project, integrating all **9 course topics**:

| Category | Assignment 1 Baseline | Assignment 2 Modifications & Additions | Target Files |
| :--- | :--- | :--- | :--- |
| **Data Structures** | `List<T>` linear scan ($O(n)$) in repositories | Added $O(1)$ `Dictionary<string, T>` secondary indexes + `IdSequenceHelper`; added `PrescriptionDispenseQueue` (`Queue<Prescription>`); added `InventoryHistoryStack` (`Stack<InventoryAction>`) + `Medicine.Clone()`. | `InMemory*Repository.cs`, `PrescriptionDispenseQueue.cs`, `InventoryHistoryStack.cs`, `Medicine.cs` |
| **File Persistence** | Volatile RAM data reset on close | Added `PharmacyDataSnapshot`, `IDataStorageService`, `JsonDataStorageService` (`FileStream` Open/Read/Write/Flush/Close + atomic `.tmp` swap + `.corrupt.bak`), `LoadAll()` hydration, startup/shutdown auto-persistence. | `JsonDataStorageService.cs`, `PharmacyDataSnapshot.cs`, `MainForm.cs` |
| **Windows Controls** | Numeric `TextBox` inputs, bottom error `Label`, rigid `TableLayoutPanel`, redundant boolean columns | Replaced numeric inputs with `NumericUpDown`; added `ErrorProvider` & `ToolTip`; added `GroupBox` (`SaleForm`); replaced `txtNotes` with `RichTextBox` (`PrescriptionForm`); added `TabControl` + `SplitContainer` + `ListView` (`lvQueue`) + `dgvSales`; set `dgvMedicines.AutoGenerateColumns = false`. | `MainForm.Designer.cs`, `MedicineForm.*`, `SaleForm.*`, `PrescriptionForm.*` |
| **Clipboard & Drag-Drop** | None | Added dual-format `MedicineClipboardHelper` (`PharmacyApp.MedicineJson` + `UnicodeText`), `Ctrl+C`/`X`/`V` with `!txtSearch.Focused` guard, `SaleForm` Catalog → Cart `DragDropEffects.Copy`, and `MainForm` `.json` `FileDrop`. | `MedicineClipboardHelper.cs`, `SaleForm.cs`, `MainForm.cs` |
| **Commands & Integration** | 13 commands in `AppCommands` | Expanded to **20 commands** (`Save Data`, `Load Data`, `Undo`, `Copy`, `Cut`, `Paste`, `Dispense Next`), wired into `MenuStrip`, `ToolStrip`, `ContextMenuStrip`, `KeyDown`, and dynamic `UpdateCommandStates()`. | `AppCommands.cs`, `MainForm.cs`, `MainForm.Designer.cs` |

---

## 4. Task 1 — Data Structures in Windows Applications (`P9`, `M2`)

### 4.1 Managed Information & Structure Selection
1. **`List<T>` (`_medicines`, `_sales`, `_prescriptions`):** Maintains insertion order for `DataGridView` data binding, LINQ substring search (`Name`, `Category`, `MedicineId`), low-stock/expiry filtering, and GDI+ chart rendering.
2. **`Dictionary<string, T>` (`_byId`, `StringComparer.OrdinalIgnoreCase`):** Secondary hash-table index synchronized with `List<T>` under `lock (_lock)`. Upgrades `GetById`, `Update`, and `Delete` from $O(n)$ linear scan to **$O(1)$ average lookup** and prevents primary-key collisions after deletions (`GenerateNextId()`).
3. **`Queue<Prescription>` (`PrescriptionDispenseQueue`):** Models prescriptions awaiting pharmacist counter dispensing in strict **First-In, First-Out (FIFO)** order (`Enqueue`, `Peek`, `Dequeue`, `GetPending`, `LoadAll`), guarded by a `HashSet<string>` to prevent duplicate queueing.
4. **`Stack<InventoryAction>` (`InventoryHistoryStack`):** Tracks inventory mutations (`Add`, `Update`, `Delete`) in **Last-In, First-Out (LIFO)** order (`Push`, `Peek`, `Pop`) using independent `Medicine.Clone()` snapshots for safe one-step Undo (`Ctrl+Z`).

### 4.2 System Data Structures & Architecture Flow

```mermaid
flowchart LR
    UI["MainForm & Dialogs"] -->|Ordered Display & Search| List["List&lt;T&gt;"]
    UI -->|O(1) Lookup / Update / Delete| Dict["Dictionary&lt;string, T&gt;"]
    Rx["PrescriptionForm Save"] -->|Enqueue FIFO| Queue["PrescriptionDispenseQueue (Queue)"]
    Queue -->|Dispense Next (Dequeue)| Stock["Deduct Stock & Record Sale"]
    Mut["Add / Edit / Delete / Cut / Paste"] -->|Push Clone Snapshot| Stack["InventoryHistoryStack (Stack)"]
    Stack -->|Pop LIFO (Ctrl+Z)| UI
```

### 4.3 Complexity Comparison & `M2` Justification
| Operation | Assignment 1 (`List<T>`) | Assignment 2 (Upgraded) | Engineering Justification (`M2`) |
| :--- | :---: | :---: | :--- |
| `GetById` / `Update` / `Delete` | $O(n)$ | **$O(1)$** (`Dictionary`) | POS checkout & FIFO dispensing validate SKU stock repeatedly; $O(1)$ lookup keeps UI responsive as inventory grows. |
| Ordered Grid & Substring Search | $O(n)$ | **$O(n)$** (`List<T>`) | WinForms `DataGridView` and partial text `Search()` require ordered traversal, justifying the dual `List` + `Dictionary` design. |
| Counter Dispensing Order | N/A | **$O(1)$** (`Queue`) | Avoids $O(n)$ element shifts of `List.RemoveAt(0)` while enforcing fair FIFO patient service. |
| Undo Rollback | N/A | **$O(1)$** (`Stack`) | LIFO directly models reversing the most recent edit, cut, or deletion with zero index tracking. |

---

## 5. Task 2 — File Handling & Persistent Data (`P10`, `M2`)

### 5.1 File Format Specification & Justification (`M2`)
- **Chosen Persistence Format:** **UTF-8 JSON** (`Data\pharmacy_data.json`) serialized with built-in .NET `System.Text.Json`.
- **Why JSON fits best:** Preserves nested relational structures (`Sale.Items`, `Prescription.Items`, `PendingQueue`) inside a single snapshot (`PharmacyDataSnapshot`), supports zero external NuGet dependencies, avoids deprecated `BinaryFormatter` security issues, and remains human-readable (`WriteIndented = true`). `CsvExporter` from Assignment 1 remains dedicated to spreadsheet exports.

### 5.2 Explicit File Lifecycle & Atomic Save Safety (`P10`)
1. **Save Lifecycle (`Open -> Write -> Flush -> Close -> Atomic Move`):**
   - Ensures directory exists (`Directory.CreateDirectory`), opens `pharmacy_data.json.tmp` via `new FileStream(..., FileMode.Create, FileAccess.Write, FileShare.None)`, serializes JSON, flushes stream buffers, closes cleanly via `using`, and swaps atomically with `File.Move(tempPath, filePath, overwrite: true)`.
2. **Load Lifecycle (`Exists -> Open -> Read -> Close`):**
   - Checks `File.Exists`, opens `new FileStream(..., FileMode.Open, FileAccess.Read, FileShare.Read)`, deserializes `PharmacyDataSnapshot`, closes cleanly via `using`, and hydrates repositories + advances ID sequences via `IdSequenceHelper.NextSequenceAfter(...)`.
3. **Persistence Across Restarts:** `MainForm_Load` calls `LoadPersistedData()` (or `SeedInitialWorkspaceData()` on first run with 10 medicines, 3 sales, and 2 queued prescriptions) and `MainForm_FormClosing` auto-saves the updated snapshot. Verified end-to-end by `RestartSimulation_SaveFromRepositories_LoadIntoFreshRepositories_PreservesAllStateAndSequences` in `FilePersistenceTests.cs`.

### 5.3 File Error Handling Matrix
| Error Condition | Exception / Trigger | Storage & UI Response |
| :--- | :--- | :--- |
| **Missing File (First Launch)** | `!File.Exists(_dataFilePath)` | Seeds default workspace catalog + sample sales/queue cleanly without crashing. |
| **Corrupted / Invalid JSON** | `JsonException` → `InvalidDataException` | Copies broken file to `*.corrupt.bak` for recovery, displays warning `MessageBox`, falls back safely to defaults. |
| **Locked File / Access Denied** | `IOException` / `UnauthorizedAccessException` | Cleans up `.tmp` in `finally` leaving original JSON intact; on close, prompts user `Yes/No` (`e.Cancel = true` if `No`). |

---

## 6. Task 3 — Windows Controls Review, Upgrade & Live Screenshots (`P11`, `M3`)

### 6.1 Control Audit Summary (`Added` / `Replaced` / `Modified`)
| Form | Control | Change | Old → New Control | Purpose & Justification (`M3`) |
| :--- | :--- | :---: | :--- | :--- |
| `MedicineForm` | `nudPrice`, `nudStock`, `nudMinStock` | **Replaced** | `TextBox` → `NumericUpDown` | Prevents invalid decimals, letters, or blank numbers at input boundary. |
| `MedicineForm` | `errorProvider1`, `toolTip1` | **Added** | — → `ErrorProvider`, `ToolTip` | Anchors visual error icons directly beside invalid fields + hover hints. |
| `SaleForm` | `nudQuantity`, `grpCatalog`, `grpCart`, `errorProvider1` | **Replaced / Added** | `TextBox` / flat layout → `NumericUpDown`, `GroupBox`, `ErrorProvider` | Enforces integer quantity $\ge 1$ and separates catalog selection from active cart. |
| `PrescriptionForm` | `nudQuantity`, `rtbNotes`, `errorProvider1` | **Replaced / Added** | `TextBox` → `NumericUpDown`, `RichTextBox`, `ErrorProvider` | Provides scrollable multiline dosage instructions with native clipboard keys. |
| `MainForm` | `tabWorkspace`, `splitInventory`, `lvQueue`, `dgvSales`, `dgvMedicines` | **Added / Modified** | `TableLayoutPanel` → `TabControl` (3 tabs), `SplitContainer`, `ListView`, `DataGridView`, `AutoGenerateColumns = false` | Exposes FIFO Queue & Sales History in tabs, lets users resize the GDI+ chart, and hides redundant auto-generated boolean columns. |

### 6.2 Live Screenshots of Updated Version 2 Application

![Main Dashboard — Inventory & GDI+ Chart](docs/ScreenShots/v2_dashboard_inventory.png)
*Figure 1: `MainForm` Tab 1 (`Inventory & Stock Chart`) showing 20-command toolbar with Undo & Save buttons, TabControl, resizable `SplitContainer`, GDI+ Stock Chart, and clean color-coded `dgvMedicines` (`AutoGenerateColumns = false`).*

![Dispensing Queue Tab — ListView FIFO](docs/ScreenShots/v2_dispensing_queue.png)
*Figure 2: `MainForm` Tab 2 (`Dispensing Queue (2)`) featuring `ListView` (`lvQueue`) in Details mode displaying queued prescriptions in FIFO arrival order with `✔ Dispense Next (FIFO)` action.*

![Sales History Tab](docs/ScreenShots/v2_sales_history.png)
*Figure 3: `MainForm` Tab 3 (`Sales History (3)`) showing completed POS and prescription-linked sales (`SAL-0001`..`SAL-0003`).*

![Upgraded MedicineForm with NumericUpDown & ErrorProvider](docs/ScreenShots/v2_medicine_dialog.png)
*Figure 4: `MedicineForm` demonstrating `NumericUpDown` inputs and live `ErrorProvider` validation icon beside the empty required Name field.*

![Upgraded SaleForm POS Dialog](docs/ScreenShots/v2_pos_dialog.png)
*Figure 5: `SaleForm` organized with `grpCatalog` & `grpCart` `GroupBox`es, `NumericUpDown` quantity selector, live subtotal calculation, and Catalog → Cart Drag-and-Drop support.*

![Upgraded PrescriptionForm with RichTextBox](docs/ScreenShots/v2_prescription_dialog.png)
*Figure 6: `PrescriptionForm` featuring `NumericUpDown` quantity, itemized prescription grid, and `RichTextBox` (`rtbNotes`) dosage editor.*

---

## 7. Task 4 — Clipboard Operations & Drag-and-Drop (`P12`, `M4`)

### 7.1 Dual-Format Clipboard (`MedicineClipboardHelper`)
- **Dual-Format `DataObject`:** Stores structured JSON under custom format **`PharmacyApp.MedicineJson`** (for exact internal cloning with `MedicineId` cleared so pasted items get a new sequential ID) alongside **`DataFormats.UnicodeText`** (for pasting summaries into Notepad/Excel).
- **Operations:** `Copy` (`Ctrl+C`), `Cut` (`Ctrl+X` — pushes `Delete` snapshot onto `InventoryHistoryStack` so Cut can be undone!), and `Paste` (`Ctrl+V` — registers a new SKU and pushes `Add` snapshot onto `InventoryHistoryStack`). All three are guarded by `tabWorkspace.SelectedTab == tabInventory && !txtSearch.Focused` so typing in `txtSearch` retains standard text editing.

### 7.2 Drag-and-Drop Specification Matrix
| Workflow | Drag Source | Drop Target | Transferred Data | Drag Effect | Expected Result |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **Catalog → Cart (`SaleForm`)** | `dgvAvailable` (`MouseDown` + `MouseMove` > `SystemInformation.DragSize`; cleared on `MouseUp`) | `dgvCart` (`AllowDrop = true`) | `Medicine` CLR object | **`Copy`** | Calls shared `TryAddMedicineToCart(med, qty)` to merge/add item, checks stock, updates `lblTotal`, keeps catalog unchanged until checkout. |
| **JSON Snapshot Import (`MainForm`)** | Windows Explorer (`.json` file) | `MainForm` (`AllowDrop = true`) | `DataFormats.FileDrop` | **`Copy`** | Confirms Yes/No, loads `PharmacyDataSnapshot` via `JsonDataStorageService`, hydrates all repositories & queue via `ApplySnapshot`, preserves source file. |

---

## 8. Task 5 — Full Integration, Demonstration & Evaluation (`P13`, `P7`, `P8`, `D1`, `D2`)

### 8.1 Expanded 20-Command Registry (`AppCommands.cs`)
- **New Assignment 2 Commands (added to Assignment 1's 13):** `CMD_FILE_SAVE_DATA` (`Ctrl+Shift+S`), `CMD_FILE_LOAD_DATA` (`Ctrl+Shift+O`), `CMD_EDIT_UNDO` (`Ctrl+Z`), `CMD_EDIT_COPY` (`Ctrl+C`), `CMD_EDIT_CUT` (`Ctrl+X`), `CMD_EDIT_PASTE` (`Ctrl+V`), `CMD_OP_DISPENSE_NEXT` (`Ctrl+D`).
- **Dynamic Command State Synchronization (`UpdateCommandStates()`):** Automatically enables/disables `Edit`, `Delete`, `Copy`, `Cut` based on active Inventory tab & row selection, `Undo` based on `_historyStack.CanUndo`, and `Dispense Next` based on `_dispenseQueue.Count > 0`.

### 8.2 Critical Integration Evaluation Across All 9 Course Topics (`D2`)
1. **Events & Event Handling + Keyboard/Mouse:** `RefreshData()` synchronizes grid rows, GDI+ chart bars, `lvQueue`, `dgvSales`, status labels, and command states in one pass, while focus-aware key guards prevent shortcut collisions.
2. **Graphics (GDI+) + Upgraded Controls:** Placing `StockChartControl` inside `SplitContainer` gives dynamic sizing and visual chart updates immediately after every Paste, Undo, FileDrop, POS checkout, or FIFO prescription dispense.
3. **Data Structures + File Persistence:** `Dictionary<string, T>` powers fast $O(1)$ stock lookups during sales/dispensing, `Queue` drives `lvQueue`, `Stack` powers `Undo`, and `JsonDataStorageService` persists the entire multi-structure state across application restarts with atomic swap safety.
4. **Menus/Commands + Forms + Clipboard/Drag-Drop:** Unified Triple-Path access (`MenuStrip`, `ToolStrip`, `ContextMenuStrip`, `KeyDown`) seamlessly connects modal dialogs (`MedicineForm`, `SaleForm`, `PrescriptionForm`) with clipboard and drag-and-drop accelerators.

### 8.3 Automated Verification Evidence
- **Test Suite (`dotnet test`):** **59 / 59 Passed (100%)** (`Failed: 0, Skipped: 0`) — 33 Assignment 1 tests + 26 Assignment 2 tests (`DataStructureTests`, `FilePersistenceTests`, `ClipboardAndDragDropTests`, `Assignment2ScenarioTests`).
- **Build Gate (`dotnet build`):** **0 Warnings, 0 Errors** across `PharmacyApp.Domain`, `PharmacyApp.Presentation`, and `PharmacyApp.Tests`.
