# Assignment 2 — Task 1 Report: Data Structures in Windows Applications

**Unit:** Windows Programming I (`ICT-D-415`) — NCT Software Engineering Year 4  
**Project:** Pharmacy Management System (`PharmacyApp`) — Extended from Assignment 1  
**Criteria Covered:** `P9` (Pass) & `M2` — Part 1 (Merit)  
**Date:** 2026-12-11  

---

## 1. Summary of Modifications & Additions (Assignment 1 → Assignment 2 Task 1)

| Component / File | Change Type | Description of Extension |
| :--- | :---: | :--- |
| `PharmacyApp.Domain/Repositories/InMemoryMedicineRepository.cs` | **Modified** | Added `Dictionary<string, Medicine>` secondary index for $O(1)$ ID lookup/update/delete alongside `List<Medicine>`, plus monotonic collision-safe ID generation. |
| `PharmacyApp.Domain/Repositories/InMemorySaleRepository.cs` | **Modified** | Added `Dictionary<string, Sale>` secondary index and collision-safe `SAL-XXXX` ID generator. |
| `PharmacyApp.Domain/Repositories/InMemoryPrescriptionRepository.cs` | **Modified** | Added `Dictionary<string, Prescription>` secondary index and collision-safe `RX-XXXX` ID generator. |
| `PharmacyApp.Domain/Entities/Medicine.cs` | **Modified** | Added `Medicine.Clone()` to produce independent snapshots for Undo history and Clipboard transfer. |
| `PharmacyApp.Domain/Entities/InventoryAction.cs` | **Added** | Added `InventoryActionType` (`Add`, `Update`, `Delete`) and `InventoryAction` snapshot record. |
| `PharmacyApp.Domain/Interfaces/IPrescriptionDispenseQueue.cs` | **Added** | Defined FIFO dispensing queue contract (`Enqueue`, `Peek`, `Dequeue`, `GetPending`, `Clear`, `Count`). |
| `PharmacyApp.Domain/DataStructures/PrescriptionDispenseQueue.cs` | **Added** | Thread-safe `Queue<Prescription>` implementation with `HashSet<string>` duplicate-ID guard. |
| `PharmacyApp.Domain/Interfaces/IInventoryHistoryStack.cs` | **Added** | Defined LIFO undo history stack contract (`Push`, `Peek`, `Pop`, `Clear`, `CanUndo`, `Count`). |
| `PharmacyApp.Domain/DataStructures/InventoryHistoryStack.cs` | **Added** | Thread-safe `Stack<InventoryAction>` implementation supporting safe rollback. |
| `PharmacyApp.Tests/Domain/DataStructureTests.cs` | **Added** | Added 9 TDD unit tests verifying all four data structures (`42/42` total suite passing). |

---

## 2. Information Managed & Data Structure Selection (`P9`)

| Application Information | Selected Data Structure | Role & Purpose in PharmacyApp | Supported Operations |
| :--- | :--- | :--- | :--- |
| **Inventory Catalog, Sales & Prescriptions (Ordered Collections)** | `List<T>` (`System.Collections.Generic.List<T>`) | Preserves insertion order for `DataGridView` data binding, LINQ substring search, low-stock/expiry filtering, and GDI+ chart series generation. | **Add**, **Display**, **Search/Filter**, **Process** (totals & alerts) |
| **Primary-Key Fast Lookup Index** | `Dictionary<string, T>` (case-insensitive) | Maps `MedicineId`, `SaleId`, and `PrescriptionId` directly to entity instances for constant-time lookup and duplicate-ID prevention. | **Search by ID** ($O(1)$), **Update** ($O(1)$), **Delete** |
| **Counter Prescription Dispensing Queue** | `Queue<Prescription>` (`PrescriptionDispenseQueue`) | Models patients waiting at the pharmacy counter in strict **First-In, First-Out (FIFO)** order, paired with a `HashSet<string>` to prevent duplicate queueing. | **Add** (`Enqueue`), **Display** (`GetPending`, `Peek`), **Process** (`Dequeue`) |
| **Inventory Undo History** | `Stack<InventoryAction>` (`InventoryHistoryStack`) | Records recent `Add`, `Update`, and `Delete` mutations in **Last-In, First-Out (LIFO)** order using `Medicine.Clone()` snapshots so mistakes can be undone immediately (`Ctrl+Z`). | **Add** (`Push`), **Inspect** (`Peek`), **Process/Rollback** (`Pop`) |

---

## 3. Architecture & Data Flow Diagram

```mermaid
flowchart LR
    UI["Presentation / Actions"] -->|Add / Update / Delete| Repo["InMemoryMedicineRepository"]
    Repo -->|Ordered Display & Search| List["List&lt;Medicine&gt;"]
    Repo -->|O(1) Key Lookup| Dict["Dictionary&lt;string, Medicine&gt;"]
    UI -->|Record Mutation Snapshot| Stack["InventoryHistoryStack (Stack&lt;InventoryAction&gt;)"]
    Stack -->|Pop LIFO on Undo| Repo
    Rx["New Prescription"] -->|Enqueue FIFO| Queue["PrescriptionDispenseQueue (Queue&lt;Prescription&gt;)"]
    Queue -->|Dequeue Next Counter Patient| Dispense["Dispense & Deduct Stock"]
```

---

## 4. Operational Demonstration (`P9`)

### A. Dual-Structure Repository (`List<T>` + `Dictionary<string, T>`)
- **Adding (`Add`):** Generates a collision-safe ID (e.g., `MED-006`) verified against `_byId.ContainsKey(...)` in $O(1)$ average time, then appends to `_medicines` and indexes in `_byId`. Even if `MED-001` was deleted earlier, subsequent IDs never collide with `MED-002`.
- **Searching (`GetById` vs. `Search`):** Direct ID lookups resolve in $O(1)$ via `_byId.TryGetValue(id, out var entity)` (case-insensitive via `StringComparer.OrdinalIgnoreCase`), while partial text searches iterate `_medicines` with LINQ to match name, category, or ID.
- **Updating & Deleting (`Update`, `Delete`):** Locate the record in $O(1)$ via `_byId` instead of `FirstOrDefault`, mutating or removing from both `_byId` and `_medicines` atomically under `lock (_lock)`.

### B. FIFO Queue (`PrescriptionDispenseQueue`)
- Prescriptions enter via `Enqueue(rx)` and wait in arrival order.
- Pharmacists inspect the next patient via `Peek()` or view all queued prescriptions via `GetPending()`, and process the oldest pending prescription via `Dequeue()`. Empty queues safely return `null` instead of throwing `InvalidOperationException`.

### C. LIFO Stack (`InventoryHistoryStack`) & Snapshot Isolation (`Medicine.Clone`)
- Before mutating or deleting a medicine, `Medicine.Clone()` isolates `BeforeSnapshot` and `AfterSnapshot` so later edits never corrupt historical stack frames.
- `Push(action)` records the latest operation on top; `Pop()` returns the most recent action for rollback, returning `null` safely when empty (`CanUndo == false`).

---

## 5. Complexity & Design Justification (`M2` — Part 1)

| Operation | Assignment 1 (`List<T>` Only) | Assignment 2 (Upgraded Structures) | Justification Against Pharmacy Requirements |
| :--- | :---: | :---: | :--- |
| **Lookup by ID (`GetById`, `Update`)** | $O(n)$ linear scan | **$O(1)$** average via `Dictionary<string, T>` | POS checkout and prescription dispensing verify stock by `MedicineId` repeatedly during cart updates; $O(1)$ hash lookup scales smoothly as SKU count grows without freezing the WinForms UI thread. |
| **Grid Binding & Substring Search** | $O(n)$ | **$O(n)$** via `List<T>` | `DataGridView` and `StockChartControl` require ordered enumeration (`IList` / `ToList()`) and partial-string matching (`Contains`), which hash tables cannot do directly—justifying the hybrid `List` + `Dictionary` pattern. |
| **Dispensing Order (`Queue`)** | Not supported | **$O(1)$** `Enqueue` / `Dequeue` | Pharmacy counter ethics require fair **FIFO** processing; using a `List` with `RemoveAt(0)` would cost $O(n)$ shifts, whereas `Queue<T>` executes in $O(1)$ using a circular buffer. |
| **Undo Rollback (`Stack`)** | Not supported | **$O(1)$** `Push` / `Pop` | Reversing the most recent accidental edit or cut (`Ctrl+Z`) is inherently **LIFO**; `Stack<T>` models this directly in $O(1)$ time without index bookkeeping. |
| **Thread Safety & Defensive Contracts** | `lock` in repos | `lock (_lock)` across all structures | Shared synchronization guards prevent race conditions if background tasks or UI events read snapshots concurrently, while `null`-safe `Peek`/`Dequeue`/`Pop` eliminate crash paths. |

---

## 6. Verification Evidence

- **Test Suite:** `PharmacyApp.Tests/Domain/DataStructureTests.cs` (9 dedicated tests covering ID non-collision after deletion, `List`+`Dictionary` synchronization, FIFO `Queue<Prescription>`, LIFO `Stack<InventoryAction>`, `Medicine.Clone()`, and empty/null boundary guards).
- **Command Run:** `dotnet test "PharmacyApp.Tests\PharmacyApp.Tests.csproj" --no-restore /p:UseSharedCompilation=false` → **42/42 Passed (100%)**.
- **Build Gate:** `dotnet build "PharmacyApp.Presentation\PharmacyApp.Presentation.csproj" --no-restore /p:UseSharedCompilation=false` → **0 Warnings, 0 Errors**.
