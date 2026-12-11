using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PharmacyApp.Domain.DataStructures;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Persistence;
using PharmacyApp.Domain.Repositories;
using PharmacyApp.Presentation.Constants;
using PharmacyApp.Presentation.Forms;
using PharmacyApp.Presentation.Helpers;

namespace PharmacyApp.Tests.Integration
{
    [TestClass]
    public class Assignment2ScenarioTests
    {
        [TestMethod]
        public void ScenarioA2_1_FullLifecycle_DataStructuresUndoAndJsonRestartPersistence()
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "A2Scenario_" + Guid.NewGuid().ToString("N"));
            var jsonPath = Path.Combine(tempDir, "pharmacy_data.json");

            try
            {
                var medRepo = new InMemoryMedicineRepository(seedSampleData: false);
                var saleRepo = new InMemorySaleRepository();
                var rxRepo = new InMemoryPrescriptionRepository();
                var queue = new PrescriptionDispenseQueue();
                var history = new InventoryHistoryStack();
                var storage = new JsonDataStorageService();

                // 1. Add medicine & record Undo snapshot
                var med = new Medicine
                {
                    Name = "Panadol Advance",
                    Category = "Analgesic",
                    Manufacturer = "GSK",
                    Price = 20m,
                    StockQuantity = 30,
                    MinStockLevel = 5,
                    ExpiryDate = DateTime.Today.AddMonths(12),
                    Unit = "Box"
                };
                medRepo.Add(med);

                // 2. Edit price & undo back via LIFO Stack
                var beforeEdit = med.Clone();
                med.Price = 99m;
                medRepo.Update(med);
                history.Push(new InventoryAction
                {
                    ActionType = InventoryActionType.Update,
                    BeforeSnapshot = beforeEdit,
                    AfterSnapshot = med.Clone()
                });

                var undone = history.Pop()!;
                medRepo.Update(undone.BeforeSnapshot!);
                Assert.AreEqual(20m, medRepo.GetById(med.MedicineId)?.Price);

                // 3. Archive & enqueue prescription, then dispense head FIFO & deduct stock
                var rx = new Prescription
                {
                    PatientName = "Yousef",
                    DoctorName = "Dr. Sara",
                    Items = new List<SaleItem> { new SaleItem { MedicineId = med.MedicineId, MedicineName = med.Name, Quantity = 4, UnitPrice = med.Price } }
                };
                rxRepo.Add(rx);
                queue.Enqueue(rx);

                var next = queue.Dequeue()!;
                var tracked = medRepo.GetById(next.Items[0].MedicineId)!;
                tracked.StockQuantity -= next.Items[0].Quantity;
                medRepo.Update(tracked);
                saleRepo.Add(new Sale { PaymentMethod = "Prescription", PrescriptionId = next.PrescriptionId, Items = new List<SaleItem>(next.Items) });

                // 4. Persist snapshot & simulate full application restart
                storage.Save(jsonPath, new PharmacyDataSnapshot
                {
                    Medicines = medRepo.GetAll().ToList(),
                    Sales = saleRepo.GetAll().ToList(),
                    Prescriptions = rxRepo.GetAll().ToList(),
                    PendingQueue = queue.GetPending().ToList()
                });

                var medRepoRestarted = new InMemoryMedicineRepository(seedSampleData: false);
                var saleRepoRestarted = new InMemorySaleRepository();
                var reloaded = storage.Load(jsonPath);
                medRepoRestarted.LoadAll(reloaded.Medicines);
                saleRepoRestarted.LoadAll(reloaded.Sales);

                Assert.AreEqual(26, medRepoRestarted.GetById(med.MedicineId)?.StockQuantity);
                Assert.AreEqual(80m, saleRepoRestarted.GetById("SAL-0001")?.TotalAmount);
            }
            finally
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
            }
        }

        [TestMethod]
        public void ScenarioA2_2_ClipboardCloneAndCutUndoWorkflow()
        {
            var medRepo = new InMemoryMedicineRepository(seedSampleData: false);
            var history = new InventoryHistoryStack();

            var original = new Medicine
            {
                Name = "Augmentin 1g",
                Category = "Antibiotic",
                Price = 95m,
                StockQuantity = 15,
                MinStockLevel = 5,
                ExpiryDate = DateTime.Today.AddMonths(10),
                Unit = "Box"
            };
            medRepo.Add(original);

            // Simulate Cut + Undo restore + Paste as new SKU
            var clipboardData = MedicineClipboardHelper.BuildDataObject(original);
            history.Push(new InventoryAction
            {
                ActionType = InventoryActionType.Delete,
                BeforeSnapshot = original.Clone()
            });
            medRepo.Delete(original.MedicineId);
            Assert.IsNull(medRepo.GetById(original.MedicineId));

            // Undo restores MED-001
            var popped = history.Pop()!;
            medRepo.Add(popped.BeforeSnapshot!);
            Assert.IsNotNull(medRepo.GetById("MED-001"));

            // Paste inserts fresh MED-002
            var pasted = MedicineClipboardHelper.TryExtractMedicine(clipboardData)!;
            medRepo.Add(pasted);
            Assert.AreEqual("MED-002", pasted.MedicineId);
            Assert.HasCount(2, medRepo.GetAll().ToList());
        }

        [TestMethod]
        public void ScenarioA2_3_SaleFormDragDropCopySemantics_PreservesCatalogUntilCheckout()
        {
            var medRepo = new InMemoryMedicineRepository(seedSampleData: true);
            var saleRepo = new InMemorySaleRepository();
            var panadol = medRepo.GetById("MED-001")!;

            using var saleForm = new SaleForm(medRepo, saleRepo);
            Assert.IsTrue(saleForm.TryAddMedicineToCart(panadol, 3));
            Assert.AreEqual(120, medRepo.GetById("MED-001")?.StockQuantity); // Catalog unaffected until checkout
        }

        [TestMethod]
        public void ScenarioA2_4_CorruptJsonLoad_PreservesBackupAndThrowsSafely()
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "A2Corrupt_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            var jsonPath = Path.Combine(tempDir, "pharmacy_data.json");

            try
            {
                File.WriteAllText(jsonPath, "{ not valid json");
                var storage = new JsonDataStorageService();

                bool threw = false;
                try { storage.Load(jsonPath); }
                catch (InvalidDataException) { threw = true; }

                Assert.IsTrue(threw);
                Assert.IsTrue(File.Exists(jsonPath + ".corrupt.bak"));
            }
            finally
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
            }
        }

        [TestMethod]
        public void ScenarioA2_5_AppCommandsRegistry_ContainsAll20UniqueAssignment2Commands()
        {
            var commands = AppCommands.GetAllCommands();
            Assert.HasCount(20, commands);
            Assert.IsTrue(commands.Any(c => c.CommandId == AppCommands.CmdSaveData));
            Assert.IsTrue(commands.Any(c => c.CommandId == AppCommands.CmdLoadData));
            Assert.IsTrue(commands.Any(c => c.CommandId == AppCommands.CmdUndo));
            Assert.IsTrue(commands.Any(c => c.CommandId == AppCommands.CmdCopy));
            Assert.IsTrue(commands.Any(c => c.CommandId == AppCommands.CmdCut));
            Assert.IsTrue(commands.Any(c => c.CommandId == AppCommands.CmdPaste));
            Assert.IsTrue(commands.Any(c => c.CommandId == AppCommands.CmdDispenseNext));
        }
    }
}
