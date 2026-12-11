using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;
using PharmacyApp.Domain.Persistence;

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
    }
}
