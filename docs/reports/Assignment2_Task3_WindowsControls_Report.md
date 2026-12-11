# Assignment 2 — Task 3 Report: Windows Controls Review & Upgrade

**Unit:** Windows Programming I (`ICT-D-415`) — NCT Software Engineering Year 4  
**Project:** Pharmacy Management System (`PharmacyApp`) — Extended from Assignment 1  
**Criteria Covered:** `P11` (Pass) & `M3` (Merit)  
**Date:** 2026-12-11  

---

## 1. Review of Assignment 1 Controls (`P11`)

After auditing Assignment 1's four WinForms screens (`MainForm`, `MedicineForm`, `SaleForm`, `PrescriptionForm`), four concrete control weaknesses were identified:
1. **Unconstrained Numeric `TextBox` Inputs:** `MedicineForm` (`txtPrice`, `txtStock`, `txtMinStock`), `SaleForm` (`txtQuantity`), and `PrescriptionForm` (`txtQuantity`) relied on `TextBox` + `KeyPress` filtering, allowing invalid inputs such as empty text, multiple decimal points (`12..5`), or pasted letters.
2. **Lack of Field-Anchored Validation:** Forms only displayed a bottom banner (`lblError`) without pointing visually to which control failed validation.
3. **Plain Notes Field & Unframed POS Layout:** `PrescriptionForm` used a plain `TextBox` for dosage notes (`txtNotes`), and `SaleForm` placed catalog and cart controls on flat coordinates without `GroupBox` visual grouping.
4. **MainForm Layout & Redundant Grid Columns:** `MainForm` had a rigid 180px `TableLayoutPanel` row for the chart (unable to resize at runtime), `dgvMedicines` auto-generated raw boolean helper properties (`IsLowStock`, `IsExpiringSoon`, `IsExpired`), and neither the `PrescriptionDispenseQueue` (`Queue<Prescription>`) nor `InMemorySaleRepository` had a dedicated UI view.

---

## 2. Modifications & Additions Summary (`Added` / `Replaced` / `Modified`)

| Form | Control Name | Action | Assignment 1 Control | Assignment 2 Control | Purpose & Expected Behavior |
| :--- | :--- | :---: | :--- | :--- | :--- |
| **MedicineForm** | `nudPrice`, `nudStock`, `nudMinStock` | **Replaced** | `txtPrice`, `txtStock`, `txtMinStock` (`TextBox`) | `NumericUpDown` | Enforces min/max bounds (`0.01–100000` decimal for price; `0–100000` integer for stock) with spinner arrows. |
| **MedicineForm** | `errorProvider1`, `toolTip1` | **Added** | *(None)* | `ErrorProvider`, `ToolTip` | Displays non-blinking field error icon + hover tips on numeric/date controls. |
| **SaleForm** | `nudQuantity` | **Replaced** | `txtQuantity` (`TextBox`) | `NumericUpDown` | Guarantees integer quantity $\ge 1$ with spinner increment/decrement. |
| **SaleForm** | `grpCatalog`, `grpCart`, `errorProvider1`, `toolTip1` | **Added** | *(None)* | `GroupBox`, `ErrorProvider`, `ToolTip` | Visually separates catalog selection from active cart & payment checkout. |
| **PrescriptionForm** | `nudQuantity` | **Replaced** | `txtQuantity` (`TextBox`) | `NumericUpDown` | Guarantees integer quantity $\ge 1$. |
| **PrescriptionForm** | `rtbNotes` | **Replaced** | `txtNotes` (`TextBox`) | `RichTextBox` | Multiline scrollable editor for dosage instructions with native clipboard shortcuts. |
| **PrescriptionForm** | `errorProvider1`, `toolTip1` | **Added** | *(None)* | `ErrorProvider`, `ToolTip` | Anchors patient/doctor/date/item validation messages to the exact control. |
| **MainForm** | `tabWorkspace` (`tabInventory`, `tabQueue`, `tabSales`) | **Added** | `tableLayoutMain` (single view) | `TabControl` + 3 `TabPage`s | Organizes Inventory, FIFO Dispensing Queue, and Sales History without extra windows. |
| **MainForm** | `splitInventory` | **Added** | Fixed 180px `TableLayoutPanel` | `SplitContainer` (Horizontal) | Allows dragging the splitter between `StockChartControl` and `dgvMedicines`. |
| **MainForm** | `lvQueue`, `btnDispenseNext`, `lblQueueCount` | **Added** | *(None)* | `ListView` (`View.Details`), `Button`, `Label` | Displays queued prescriptions in FIFO order and dispenses head item safely. |
| **MainForm** | `dgvSales` | **Added** | *(None)* | `DataGridView` (`ReadOnly`) | Displays completed POS and prescription sales ordered newest-first. |
| **MainForm** | `dgvMedicines`, `toolTipMain` | **Modified / Added** | `AutoGenerateColumns = true` | `AutoGenerateColumns = false` + `ToolTip` | Hides raw boolean model flags while keeping custom column formatting clean. |

---

## 3. Updated Control Specification Tables (`P11`)

### A. `MainForm` (Upgraded Workspace)
| Control | Type | Dock / Layout | Purpose | Key Events |
| :--- | :--- | :--- | :--- | :--- |
| `tabWorkspace` | `TabControl` | `Dock.Fill` | Switches between Inventory, Dispensing Queue, and Sales History | — |
| `splitInventory` | `SplitContainer` | `Dock.Fill` in `tabInventory` | Resizable top chart (`Panel1`) and bottom grid (`Panel2`) | Splitter moved |
| `dgvMedicines` | `DataGridView` | `Dock.Fill` in `Panel2` | Inventory list (`AutoGenerateColumns = false`) | `SelectionChanged`, `CellDoubleClick` |
| `lvQueue` | `ListView` | `Dock.Fill` in `tabQueue` | FIFO prescription queue (`Ref ID`, `Patient`, `Doctor`, `Date`, `Items`, `Notes`) | Updated on `RefreshData()` |
| `btnDispenseNext` | `Button` | Top of `tabQueue` | Dequeues head prescription, deducts stock, logs `Sale` | `Click` (`BtnDispenseNext_Click`) |
| `dgvSales` | `DataGridView` | `Dock.Fill` in `tabSales` | Read-only transaction ledger (`SaleId`, `SaleDate`, `PaymentMethod`, `TotalAmount`, `PrescriptionId`) | Updated on `RefreshData()` |
| `toolTipMain` | `ToolTip` | Component | Hover guidance on search box and dispense button | Auto on hover |

### B. `MedicineForm`
| Control | Type | Constraints / Range | Purpose |
| :--- | :--- | :--- | :--- |
| `txtName` | `TextBox` | Required, max 100 chars | Medicine product name |
| `nudPrice` | `NumericUpDown` | `0.01` – `100,000.00`, 2 decimals | Unit price ($) |
| `nudStock` | `NumericUpDown` | `0` – `100,000`, integer | Current physical stock |
| `nudMinStock` | `NumericUpDown` | `0` – `100,000`, integer | Minimum safety alert level |
| `errorProvider1` | `ErrorProvider` | `NeverBlink` | Displays field-level validation icon |

### C. `SaleForm` & `PrescriptionForm`
- `SaleForm` encloses catalog controls inside `grpCatalog` and cart/payment controls inside `grpCart`, uses `nudQuantity` (`1–10000`), and attaches `errorProvider1`.
- `PrescriptionForm` uses `nudQuantity` (`1–1000`), `rtbNotes` (`RichTextBox`, vertical scrollbars) for pharmacist notes, `errorProvider1`, and optionally enqueues saved prescriptions directly into `IPrescriptionDispenseQueue`.

---

## 4. Design Justification (`M3`)

1. **`NumericUpDown` vs. `TextBox`:** Eliminates malformed numeric strings (e.g., `"12.3.4"`, blank text, pasted letters) at the control boundary rather than relying solely on string parsing, reducing user error and simplifying `BtnSave_Click` / `BtnAddToCart_Click`.
2. **`ErrorProvider` + Inline Banner:** Showing only a single bottom `Label` forced users to scan the whole form to spot the invalid input. `ErrorProvider` immediately places an icon beside the offending control while focusing it.
3. **`TabControl` + `ListView` + `SplitContainer` in `MainForm`:**
   - `TabControl` exposes Task 1's **Queue** (`ListView`) and **Sales History** (`DataGridView`) inside the existing main window without cluttering the Inventory screen or spawning extra modal windows.
   - `ListView` (`View.Details`, `GridLines = true`) clearly presents sequential FIFO order with fixed columns and concise items summary, distinguishing queued counter items visually from editable inventory rows (`DataGridView`).
   - `SplitContainer` fixes Assignment 1's rigid 180px chart height so pharmacists on large or small monitors can expand either the GDI+ chart or the inventory grid dynamically.
4. **`dgvMedicines.AutoGenerateColumns = false`:** Prevents .NET's `DataSource` binder from appending unformatted `IsLowStock`, `IsExpiringSoon`, and `IsExpired` checkbox columns next to custom-designed columns, matching the clean presentation of `SaleForm` and `PrescriptionForm`.

---

## 5. Verification Evidence

- **Test Suite:** `dotnet test "PharmacyApp.Tests\PharmacyApp.Tests.csproj" --no-restore /p:UseSharedCompilation=false` → **47/47 Passed (100%)**.
- **Build Gate:** `dotnet build "PharmacyApp.Presentation\PharmacyApp.Presentation.csproj" --no-restore /p:UseSharedCompilation=false` → **0 Warnings, 0 Errors**.
