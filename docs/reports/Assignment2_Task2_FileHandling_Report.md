# Assignment 2 — Task 2 Report: File Handling and Persistent Data

**Unit:** Windows Programming I (`ICT-D-415`) — NCT Software Engineering Year 4  
**Project:** Pharmacy Management System (`PharmacyApp`) — Extended from Assignment 1  
**Criteria Covered:** `P10` (Pass) & `M2` — Part 2 (Merit)  
**Date:** 2026-12-11  

---

## 1. Summary of Modifications & Additions (Assignment 1 → Assignment 2 Task 2)

| Component / File | Change Type | Description of Extension |
| :--- | :---: | :--- |
| `PharmacyApp.Domain/Entities/PharmacyDataSnapshot.cs` | **Added** | Serializable snapshot DTO holding `Medicines`, `Sales`, `Prescriptions`, `PendingQueue`, and `SavedAtUtc`. |
| `PharmacyApp.Domain/Interfaces/IDataStorageService.cs` | **Added** | Storage abstraction defining `Save(string filePath, PharmacyDataSnapshot)` and `Load(string filePath)`. |
| `PharmacyApp.Domain/Persistence/JsonDataStorageService.cs` | **Added** | UTF-8 JSON persistence using `FileStream` (`Open`/`Read`/`Write`/`Flush`/`Close`), atomic `.tmp` swap, and `.corrupt.bak` recovery. |
| `PharmacyApp.Domain/Repositories/IdSequenceHelper.cs` | **Added** | Shared sequence helper ensuring new IDs advance past loaded `MED-`/`SAL-`/`RX-` suffixes after restart. |
| `PharmacyApp.Domain/Repositories/*.cs` & `Interfaces/*.cs` | **Modified** | Added `LoadAll(...)` hydration methods across Medicine, Sale, Prescription repositories and `PrescriptionDispenseQueue`. |
| `PharmacyApp.Presentation/MainForm.cs` & `MainForm.Designer.cs` | **Modified** | Wired auto-load on `MainForm_Load`, auto-save on `MainForm_FormClosing`, and safe user alerts on file I/O or JSON errors. |
| `PharmacyApp.Tests/Domain/FilePersistenceTests.cs` | **Added** | Added 5 TDD tests verifying persistence across simulated restarts and error handling (`47/47` total passing). |

---

## 2. File Format Specification & Justification (`P10` & `M2` Part 2)

### Selected Format: UTF-8 JSON (`System.Text.Json`) — `Data\pharmacy_data.json`

| Criterion | JSON (`pharmacy_data.json`) | Plain CSV (Kept for Export Only) | Custom Binary Serialization |
| :--- | :--- | :--- | :--- |
| **Nested Object Support** | **Native** — cleanly stores `Sale.Items` and `Prescription.Items` in one snapshot file. | **Poor** — requires flattening or multi-file foreign-key joins on load. | Supported, but fragile when class fields change. |
| **Human Readability & Viva Inspection** | **High** — `WriteIndented = true` allows instant inspection in Notepad/VS Code. | Medium (flat tables only). | None (opaque bytes). |
| **Dependencies & Security** | **Zero external packages** — uses built-in .NET `System.Text.Json` (safe from `BinaryFormatter` vulnerabilities). | Built-in string formatting. | Deprecated/unsafe (`BinaryFormatter` removed in modern .NET). |

**Dual-Purpose Alignment (`M2`):** JSON serves as the **system persistence format** (saving/restoring the full relational object graph), while `CsvExporter` from Assignment 1 remains dedicated to **spreadsheet reporting**.

---

## 3. File Operations Lifecycle Design (`P10`)

Every file operation follows the strict 5-stage resource lifecycle (`Open → Read/Write → Save/Flush → Close`) using deterministic `using` disposal:

```mermaid
flowchart TD
    StartSave["Save(filePath, snapshot)"] --> MkDir["Ensure Parent Directory Exists"]
    MkDir --> OpenW["Open Temp FileStream (FileMode.Create, FileAccess.Write, FileShare.None)"]
    OpenW --> Write["Serialize PharmacyDataSnapshot as UTF-8 JSON"]
    Write --> Flush["stream.Flush()"]
    Flush --> CloseW["Dispose/Close Temp Stream cleanly"]
    CloseW --> AtomicMove["File.Move(tempPath, filePath, overwrite: true)"]
    AtomicMove -->|Failure| CleanupTmp["Delete .tmp in finally & Preserve Original"]

    StartLoad["Load(filePath)"] --> Exists{"File.Exists?"}
    Exists -->|No| ThrowFNF["Throw FileNotFoundException"]
    Exists -->|Yes| OpenR["Open FileStream (FileMode.Open, FileAccess.Read, FileShare.Read)"]
    OpenR --> Read["Deserialize PharmacyDataSnapshot"]
    Read --> CloseR["Dispose/Close Read Stream cleanly"]
    CloseR -->|JsonException / null| Backup["Copy to .corrupt.bak & Throw InvalidDataException"]
```

### Why Atomic Temp-File Swap?
Writing directly over `pharmacy_data.json` risks leaving a truncated half-written JSON file if power fails or an exception occurs mid-write. Writing and flushing to `pharmacy_data.json.tmp` first, closing it, and atomically replacing the target ensures the previous valid file stays intact on any failure.

---

## 4. Persistence Across Application Restart (`P10`)

1. **Startup (`MainForm_Load`):** Checks `File.Exists(_dataFilePath)` (`Data\pharmacy_data.json`). If found, loads the `PharmacyDataSnapshot` and hydrates `_medicineRepository`, `_saleRepository`, `_prescriptionRepository`, and `_dispenseQueue` via `LoadAll(...)`. `IdSequenceHelper.NextSequenceAfter(...)` advances `_nextSequence` beyond the highest loaded ID (e.g., loading `MED-006` ensures the next added medicine receives `MED-007`).
2. **Shutdown (`MainForm_FormClosing`):** Serializes all current medicines, sales, prescriptions, and queued items to disk before the window closes.
3. **Automated Restart Simulation (`FilePersistenceTests.cs`):** Populates Session 1 repositories, saves to JSON, instantiates completely fresh empty Session 2 repositories, loads from JSON, and asserts all records, queue items, and ID sequences survived identically.

---

## 5. Possible File-Handling Errors & Application Responses (`P10`)

| Error Scenario | Exception Caught | Storage Service Action | Application (`MainForm`) Response |
| :--- | :--- | :--- | :--- |
| **First Run / Missing File** | `FileNotFoundException` | `Load()` throws if explicitly requested on missing path. | On startup, detects `!File.Exists`, safely starts with seeded sample catalog (`MED-001`..`MED-005`), and creates the file on save. |
| **Corrupted / Manually Broken JSON** | `JsonException` → `InvalidDataException` | Copies broken file to `*.corrupt.bak` for manual recovery and throws `InvalidDataException`. | Displays clear `"Data Load Warning"` `MessageBox` and falls back to safe sample defaults without crashing. |
| **File Locked by Another Process / Permission Denied** | `IOException` / `UnauthorizedAccessException` | Cleans up `.tmp` file in `finally`; leaves existing saved file untouched. | On close, shows `"Data Save Error"` dialog asking whether to exit without saving (`Yes`) or cancel close (`No`, setting `e.Cancel = true`) so unsaved work is not lost silently. |
| **Missing Parent Directory** | — | `Save()` calls `Directory.CreateDirectory(...)` automatically. | Transparently creates the `Data\` folder before opening the write stream. |

---

## 6. Verification Evidence

- **Test Suite:** `PharmacyApp.Tests/Domain/FilePersistenceTests.cs` (5 tests covering valid round-trip save/load, missing file, corrupt JSON backup recovery, locked target preservation, and full repository restart simulation).
- **Command Run:** `dotnet test "PharmacyApp.Tests\PharmacyApp.Tests.csproj" --no-restore /p:UseSharedCompilation=false` → **47/47 Passed (100%)**.
- **Build Gate:** `dotnet build "PharmacyApp.Presentation\PharmacyApp.Presentation.csproj" --no-restore /p:UseSharedCompilation=false` → **0 Warnings, 0 Errors**.
