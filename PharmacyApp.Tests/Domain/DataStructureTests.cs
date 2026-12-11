using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Repositories;

namespace PharmacyApp.Tests.Domain
{
    [TestClass]
    public class DataStructureTests
    {
        [TestMethod]
        public void MedicineRepository_AddThenDeleteThenAdd_ShouldGenerateUniqueNonCollidingId()
        {
            // Arrange
            var repo = new InMemoryMedicineRepository();
            var m1 = new Medicine { Name = "Drug A", Price = 10m, StockQuantity = 20 };
            var m2 = new Medicine { Name = "Drug B", Price = 15m, StockQuantity = 30 };
            repo.Add(m1); // MED-001
            repo.Add(m2); // MED-002

            // Act: delete the first item, then add a third item
            repo.Delete(m1.MedicineId);
            var m3 = new Medicine { Name = "Drug C", Price = 20m, StockQuantity = 40 };
            repo.Add(m3);

            // Assert: m3 must NOT collide with m2.MedicineId ("MED-002")
            Assert.AreNotEqual(m2.MedicineId, m3.MedicineId);
            Assert.HasCount(2, repo.GetAll().ToList());
            Assert.AreEqual("Drug B", repo.GetById(m2.MedicineId)?.Name);
            Assert.AreEqual("Drug C", repo.GetById(m3.MedicineId)?.Name);
        }

        [TestMethod]
        public void MedicineRepository_GetById_Update_Delete_SynchronizesListAndDictionary()
        {
            // Arrange
            var repo = new InMemoryMedicineRepository(seedSampleData: true);
            var newMed = new Medicine
            {
                Name = "Augmentin Duo",
                Category = "Antibiotic",
                Manufacturer = "GSK",
                Price = 55m,
                StockQuantity = 25,
                MinStockLevel = 5,
                ExpiryDate = DateTime.Today.AddMonths(12),
                Unit = "Box"
            };
            repo.Add(newMed);

            // Act & Assert: O(1) GetById (case-insensitive)
            var found = repo.GetById(newMed.MedicineId.ToLowerInvariant());
            Assert.IsNotNull(found);
            Assert.AreEqual("Augmentin Duo", found.Name);

            // Act & Assert: Update reflects in both GetById and GetAll
            newMed.Price = 60m;
            newMed.StockQuantity = 10;
            repo.Update(newMed);

            Assert.AreEqual(60m, repo.GetById(newMed.MedicineId)?.Price);
            Assert.AreEqual(10, repo.GetAll().First(m => m.MedicineId == newMed.MedicineId).StockQuantity);

            // Act & Assert: Delete removes from both Dictionary and List
            repo.Delete(newMed.MedicineId);
            Assert.IsNull(repo.GetById(newMed.MedicineId));
            Assert.IsFalse(repo.GetAll().Any(m => m.MedicineId == newMed.MedicineId));
        }

        [TestMethod]
        public void SaleAndPrescriptionRepositories_GetById_And_UniqueIds_AfterMultipleAdds()
        {
            // Arrange
            var saleRepo = new InMemorySaleRepository();
            var rxRepo = new InMemoryPrescriptionRepository();

            var s1 = new Sale { PaymentMethod = "Cash" };
            var s2 = new Sale { PaymentMethod = "Card" };
            saleRepo.Add(s1);
            saleRepo.Add(s2);

            var p1 = new Prescription { PatientName = "Ali", DoctorName = "Dr. Mona" };
            var p2 = new Prescription { PatientName = "Sara", DoctorName = "Dr. Adel" };
            rxRepo.Add(p1);
            rxRepo.Add(p2);

            // Assert
            Assert.AreNotEqual(s1.SaleId, s2.SaleId);
            Assert.AreEqual("Card", saleRepo.GetById(s2.SaleId.ToLowerInvariant())?.PaymentMethod);
            Assert.AreNotEqual(p1.PrescriptionId, p2.PrescriptionId);
            Assert.AreEqual("Sara", rxRepo.GetById(p2.PrescriptionId.ToLowerInvariant())?.PatientName);
        }
    }
}
