using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PharmacyApp.Domain.DataStructures;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;
using PharmacyApp.Domain.Persistence;
using PharmacyApp.Domain.Repositories;

namespace PharmacyApp.Tests.Domain
{
    [TestClass]
    public class FilePersistenceTests
    {
        private string _tempDir = string.Empty;

        [TestInitialize]
        public void Setup()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "PharmacyAppTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_tempDir))
            {
                try { Directory.Delete(_tempDir, recursive: true); } catch { }
            }
        }

        [TestMethod]
        public void SaveAndLoad_ValidSnapshot_PreservesMedicinesSalesPrescriptionsAndQueue()
        {
            IDataStorageService storage = new JsonDataStorageService();
            var path = Path.Combine(_tempDir, "nested", "pharmacy_data.json");

            var snapshot = new PharmacyDataSnapshot
            {
                Medicines = new List<Medicine>
                {
                    new Medicine { MedicineId = "MED-001", Name = "Panadol Extra", Category = "Analgesic", Price = 18.50m, StockQuantity = 40, MinStockLevel = 10, ExpiryDate = new DateTime(2028, 5, 1), Unit = "Box" }
                },
                Sales = new List<Sale>
                {
                    new Sale
                    {
                        SaleId = "SAL-0001",
                        PaymentMethod = "Cash",
                        Items = new List<SaleItem> { new SaleItem { MedicineId = "MED-001", MedicineName = "Panadol Extra", Quantity = 2, UnitPrice = 18.50m } }
                    }
                },
                Prescriptions = new List<Prescription>
                {
                    new Prescription { PrescriptionId = "RX-0001", PatientName = "Ali", DoctorName = "Dr. Sara", Notes = "Twice daily" }
                },
                PendingQueue = new List<Prescription>
                {
                    new Prescription { PrescriptionId = "RX-0001", PatientName = "Ali", DoctorName = "Dr. Sara" }
                }
            };

            storage.Save(path, snapshot);
            Assert.IsTrue(File.Exists(path));

            var loaded = storage.Load(path);
            Assert.HasCount(1, loaded.Medicines);
            Assert.AreEqual("Panadol Extra", loaded.Medicines[0].Name);
            Assert.AreEqual(18.50m, loaded.Medicines[0].Price);
            Assert.HasCount(1, loaded.Sales);
            Assert.AreEqual(37.00m, loaded.Sales[0].TotalAmount);
            Assert.HasCount(1, loaded.Prescriptions);
            Assert.HasCount(1, loaded.PendingQueue);
            Assert.AreEqual("RX-0001", loaded.PendingQueue[0].PrescriptionId);
        }

        [TestMethod]
        public void Load_MissingFile_ThrowsFileNotFoundException()
        {
            IDataStorageService storage = new JsonDataStorageService();
            var missingPath = Path.Combine(_tempDir, "does_not_exist.json");

            bool threw = false;
            try
            {
                storage.Load(missingPath);
            }
            catch (FileNotFoundException)
            {
                threw = true;
            }
            Assert.IsTrue(threw);
        }

        [TestMethod]
        public void Load_CorruptJsonFile_CreatesBackupAndThrowsInvalidDataException()
        {
            IDataStorageService storage = new JsonDataStorageService();
            var corruptPath = Path.Combine(_tempDir, "pharmacy_data.json");
            File.WriteAllText(corruptPath, "{ invalid json !!!");

            bool threw = false;
            try
            {
                storage.Load(corruptPath);
            }
            catch (InvalidDataException)
            {
                threw = true;
            }

            Assert.IsTrue(threw);
            Assert.IsTrue(File.Exists(corruptPath + ".corrupt.bak"));
        }

        [TestMethod]
        public void Save_ToLockedFile_ThrowsAccessOrIOExceptionWithoutCorruptingOriginal()
        {
            IDataStorageService storage = new JsonDataStorageService();
            var path = Path.Combine(_tempDir, "pharmacy_data.json");
            storage.Save(path, new PharmacyDataSnapshot
            {
                Medicines = new List<Medicine> { new Medicine { MedicineId = "MED-001", Name = "Original" } }
            });

            // Hold an exclusive lock on the target file to simulate OS lock / access conflict
            using (var locker = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                bool threw = false;
                try
                {
                    storage.Save(path, new PharmacyDataSnapshot
                    {
                        Medicines = new List<Medicine> { new Medicine { MedicineId = "MED-999", Name = "Overwritten" } }
                    });
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    threw = true;
                }
                Assert.IsTrue(threw);
            }

            // Original data must remain completely intact and no temp file left behind
            var after = storage.Load(path);
            Assert.HasCount(1, after.Medicines);
            Assert.AreEqual("Original", after.Medicines[0].Name);
            Assert.IsFalse(File.Exists(path + ".tmp"));
        }

        [TestMethod]
        public void RestartSimulation_SaveFromRepositories_LoadIntoFreshRepositories_PreservesAllStateAndSequences()
        {
            var path = Path.Combine(_tempDir, "pharmacy_data.json");
            IDataStorageService storage = new JsonDataStorageService();

            // Session 1: Populate repositories & queue, then save and "close"
            var medRepo1 = new InMemoryMedicineRepository(seedSampleData: true);
            var saleRepo1 = new InMemorySaleRepository();
            var rxRepo1 = new InMemoryPrescriptionRepository();
            var queue1 = new PrescriptionDispenseQueue();

            medRepo1.Add(new Medicine { Name = "Custom Drug", Price = 50m, StockQuantity = 12 }); // MED-006
            saleRepo1.Add(new Sale { PaymentMethod = "Card", Items = { new SaleItem { MedicineId = "MED-006", Quantity = 1, UnitPrice = 50m } } }); // SAL-0001
            var rx = new Prescription { PatientName = "Omar", DoctorName = "Dr. Hoda" };
            rxRepo1.Add(rx); // RX-0001
            queue1.Enqueue(rx);

            storage.Save(path, new PharmacyDataSnapshot
            {
                Medicines = new List<Medicine>(medRepo1.GetAll()),
                Sales = new List<Sale>(saleRepo1.GetAll()),
                Prescriptions = new List<Prescription>(rxRepo1.GetAll()),
                PendingQueue = new List<Prescription>(queue1.GetPending())
            });

            // Session 2: Fresh empty repositories ("reopen application") & load from JSON
            var medRepo2 = new InMemoryMedicineRepository(seedSampleData: false);
            var saleRepo2 = new InMemorySaleRepository();
            var rxRepo2 = new InMemoryPrescriptionRepository();
            var queue2 = new PrescriptionDispenseQueue();

            var loaded = storage.Load(path);
            medRepo2.LoadAll(loaded.Medicines);
            saleRepo2.LoadAll(loaded.Sales);
            rxRepo2.LoadAll(loaded.Prescriptions);
            queue2.LoadAll(loaded.PendingQueue);

            // Assert all state survived & ID sequences advance past MED-006 / SAL-0001 / RX-0001
            Assert.AreEqual("Custom Drug", medRepo2.GetById("MED-006")?.Name);
            Assert.AreEqual(50m, saleRepo2.GetById("SAL-0001")?.TotalAmount);
            Assert.AreEqual("Omar", rxRepo2.GetById("RX-0001")?.PatientName);
            Assert.AreEqual("RX-0001", queue2.Peek()?.PrescriptionId);

            var addedAfterRestart = new Medicine { Name = "Next Drug", Price = 10m };
            medRepo2.Add(addedAfterRestart);
            Assert.AreEqual("MED-007", addedAfterRestart.MedicineId);

            var saleAfterRestart = new Sale { PaymentMethod = "Cash" };
            saleRepo2.Add(saleAfterRestart);
            Assert.AreEqual("SAL-0002", saleAfterRestart.SaleId);

            var rxAfterRestart = new Prescription { PatientName = "Nour", DoctorName = "Dr. Karim" };
            rxRepo2.Add(rxAfterRestart);
            Assert.AreEqual("RX-0002", rxAfterRestart.PrescriptionId);
        }
    }
}
