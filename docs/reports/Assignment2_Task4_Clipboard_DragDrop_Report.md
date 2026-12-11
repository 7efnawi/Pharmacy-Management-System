# Assignment 2 — Task 4 Report: Clipboard Operations and Drag-and-Drop

**Unit:** Windows Programming I (`ICT-D-415`) — NCT Software Engineering Year 4  
**Project:** Pharmacy Management System (`PharmacyApp`) — Extended from Assignment 1  
**Criteria Covered:** `P12` (Pass) & `M4` / `M3` (Merit)  
**Date:** 2026-12-11  

---

## 1. Summary of Modifications & Additions (Assignment 1 → Assignment 2 Task 4)

| Component / File | Change Type | Description of Extension |
| :--- | :---: | :--- |
| `PharmacyApp.Presentation/Helpers/MedicineClipboardHelper.cs` | **Added** | Dual-format `DataObject` builder & parser (`PharmacyApp.MedicineJson` + `DataFormats.UnicodeText`) for Copy/Cut/Paste. |
| `PharmacyApp.Presentation/MainForm.cs` & `MainForm.Designer.cs` | **Modified** | Added `CopySelectedMedicine()`, `CutSelectedMedicine()` (with `InventoryHistoryStack` push), `PasteMedicine()`, `Ctrl+C`/`X`/`V` handlers, `AllowDrop = true`, and `.json` `FileDrop` import (`TryGetDroppedJsonFile`, `ApplySnapshot`). |
| `PharmacyApp.Presentation/Forms/SaleForm.cs` & `SaleForm.Designer.cs` | **Modified** | Added Catalog → Cart Drag-and-Drop (`MouseDown`/`MouseMove` with `DragSize` guard, `DragEnter`/`DragDrop` with `DragDropEffects.Copy`) sharing `TryAddMedicineToCart`. |
| `PharmacyApp.Tests/Presentation/ClipboardAndDragDropTests.cs` | **Added** | Added 5 TDD tests verifying dual-format clipboard round-trips, corrupt/missing data guards, cart Copy semantics, and `.json` FileDrop filtering (`52/52` total passing). |

---

## 2. Clipboard Operations Specification (`P12`)

### Dual-Format Payload (`MedicineClipboardHelper`)
Every Copy or Cut packs a `System.Windows.Forms.DataObject` with two representations simultaneously:
1. **`PharmacyApp.MedicineJson` (Custom Structured Format):** Serialized clone of the `Medicine` entity. When extracted on `Paste`, `MedicineId` is cleared so `_medicineRepository.Add(med)` assigns a fresh sequential SKU ID (preventing primary-key collision).
2. **`DataFormats.UnicodeText` (Plain Text Summary):** Formats a readable line (`Name | Category | $Price | Stock: N | Expiry: yyyy-MM-dd`) so pharmacists can paste directly into Notepad, Excel, or emails.

### Supported Operations (`MainForm`)
| Operation | Shortcut | Behavior | Undo / Input Guard |
| :--- | :---: | :--- | :--- |
| **Copy** | `Ctrl+C` | Copies selected `Medicine` row via `MedicineClipboardHelper.Copy(med)`; leaves inventory unchanged. | When `txtSearch.Focused` is true, native `TextBox` text copy works normally. |
| **Cut** | `Ctrl+X` | Copies selected `Medicine` to clipboard, pushes `InventoryActionType.Delete` (`med.Clone()`) onto `_historyStack`, deletes record, refreshes grid & chart. | Can be rolled back via `Undo`; when `txtSearch.Focused`, text cut works normally. |
| **Paste** | `Ctrl+V` | Reads `Medicine` from `MedicineClipboardHelper.Read()`, inserts as a new SKU with auto-generated ID, pushes `Add` snapshot onto `_historyStack`, refreshes UI. | Safely no-ops if clipboard lacks `PharmacyApp.MedicineJson` or contains malformed JSON. |

---

## 3. Drag-and-Drop Design & Interaction Matrix (`P12`)

| Workflow | Drag Source | Drop Target | Transferred Data | Drag Effect | Expected Result |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **1. Add Catalog Medicine to POS Cart** (`SaleForm`) | `dgvAvailable` (`MouseDown` + `MouseMove` exceeding `SystemInformation.DragSize`) | `dgvCart` (`AllowDrop = true`, `DragEnter` + `DragDrop`) | `Medicine` CLR object (`typeof(Medicine)`) | **`DragDropEffects.Copy`** | Calls shared `TryAddMedicineToCart(med, qty)` to add/merge item in active cart, validates remaining stock, updates `lblTotal`, and leaves catalog SKU intact until checkout. |
| **2. Import Snapshot File into Workspace** (`MainForm`) | Windows Explorer / Desktop (`.json` file) | `MainForm` (`AllowDrop = true`, `DragEnter` + `DragDrop`) | `DataFormats.FileDrop` (`string[]` file paths) | **`DragDropEffects.Copy`** | Confirms import via Yes/No dialog, loads `PharmacyDataSnapshot` via `JsonDataStorageService`, hydrates all repositories & FIFO queue via `ApplySnapshot`, and refreshes all tabs & GDI+ chart. |

### Drag-and-Drop Event Sequence (`SaleForm`)

```mermaid
sequenceDiagram
    autonumber
    actor Cashier
    participant Catalog as dgvAvailable (Source)
    participant Win32 as WinForms DragLoop
    participant Cart as dgvCart (Target)

    Cashier->>Catalog: Left MouseDown on Medicine Row (records _dragStartPoint)
    Cashier->>Catalog: MouseMove past SystemInformation.DragSize
    Catalog->>Win32: DoDragDrop(med, DragDropEffects.Copy)
    Win32->>Cart: DragEnter(e.Data)
    Cart-->>Win32: e.Data.GetDataPresent(typeof(Medicine)) -> DragDropEffects.Copy
    Cashier->>Cart: Release Mouse (DragDrop)
    Cart->>Cart: TryAddMedicineToCart(med, (int)nudQuantity.Value)
    Cart-->>Cashier: Updates Active Cart & lblTotal (Catalog unchanged)
```

---

## 4. Design Decisions & Justification (`M4` / `M3`)

1. **Why Dual-Format `DataObject` (`Custom JSON + UnicodeText`)?**  
   Storing only plain text loses typed fields like `MinStockLevel`, `Unit`, and exact `DateTime ExpiryDate` during internal Paste; storing only custom binary/JSON breaks pasting into external apps like Notepad or Excel. Providing both formats satisfies internal cloning accuracy and external interoperability cleanly.
2. **Why Clear `MedicineId` on `Paste`?**  
   In Task 1, `InMemoryMedicineRepository` enforces unique dictionary keys (`_byId`). Duplicating a medicine template (e.g., copying `Panadol 500mg` to create `Panadol Extra`) must receive a brand-new ID (`MED-006`) instead of overwriting `MED-001`.
3. **Why `SystemInformation.DragSize` Threshold in `SaleForm`?**  
   Starting `DoDragDrop` immediately on `MouseDown` breaks normal row clicking and double-clicking inside `DataGridView`. Checking cursor displacement against `SystemInformation.DragSize` distinguishes an intentional drag from a click while sharing `TryAddMedicineToCart` eliminates validation duplication between mouse clicks and drag-drops.
4. **Why `DragDropEffects.Copy` (Not `Move` or `Link`)?**  
   - **SaleForm:** Dragging a medicine into a customer's cart copies an order line from the permanent pharmacy catalog; moving it out of inventory before checkout would falsely delete unsold SKUs if the sale is canceled.
   - **MainForm `.json` Drop:** Importing a backup file reads and applies its snapshot into the app without deleting or moving the source file from the user's folder.
5. **Focus-Aware Shortcut Guard (`!txtSearch.Focused`):**  
   Intercepting `Ctrl+C`, `Ctrl+X`, and `Ctrl+V` globally without checking focus would hijack text editing inside the search box. Guarding with `!txtSearch.Focused` keeps text editing natural while enabling row-level clipboard actions whenever the grid/form has focus.

---

## 5. Verification Evidence

- **Test Suite:** `PharmacyApp.Tests/Presentation/ClipboardAndDragDropTests.cs` (5 automated tests verifying dual-format `DataObject`, `TryExtractMedicine` ID reset & invalid/null handling, `SaleForm` Copy semantics + stock bounds, and `MainForm.TryGetDroppedJsonFile` extension validation).
- **Command Run:** `dotnet test "PharmacyApp.Tests\PharmacyApp.Tests.csproj" --no-restore /p:UseSharedCompilation=false` → **52/52 Passed (100%)**.
- **Build Gate:** `dotnet build "PharmacyApp.Presentation\PharmacyApp.Presentation.csproj" --no-restore /p:UseSharedCompilation=false` → **0 Warnings, 0 Errors**.
