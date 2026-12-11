using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PharmacyApp.Domain.DataStructures;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;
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

        [TestMethod]
        public void DispenseQueue_EnqueueAndDequeue_FollowsFifoOrder()
        {
            // Arrange
            IPrescriptionDispenseQueue queue = new PrescriptionDispenseQueue();
            var rx1 = new Prescription { PrescriptionId = "RX-0001", PatientName = "Ahmed" };
            var rx2 = new Prescription { PrescriptionId = "RX-0002", PatientName = "Mona" };

            // Act
            queue.Enqueue(rx1);
            queue.Enqueue(rx2);

            // Assert
            Assert.AreEqual(2, queue.Count);
            Assert.AreEqual("RX-0001", queue.Peek()?.PrescriptionId);
            Assert.AreEqual(2, queue.Count); // Peek must not remove

            var first = queue.Dequeue();
            var second = queue.Dequeue();

            Assert.AreEqual("RX-0001", first?.PrescriptionId);
            Assert.AreEqual("RX-0002", second?.PrescriptionId);
            Assert.AreEqual(0, queue.Count);
        }

        [TestMethod]
        public void DispenseQueue_WhenEmpty_PeekAndDequeueReturnNullSafely()
        {
            IPrescriptionDispenseQueue queue = new PrescriptionDispenseQueue();

            Assert.AreEqual(0, queue.Count);
            Assert.IsNull(queue.Peek());
            Assert.IsNull(queue.Dequeue());
            Assert.HasCount(0, queue.GetPending());
        }

        [TestMethod]
        public void DispenseQueue_PreventsDuplicatePrescriptionId_AndRejectsNull()
        {
            IPrescriptionDispenseQueue queue = new PrescriptionDispenseQueue();
            var rx1 = new Prescription { PrescriptionId = "RX-0001", PatientName = "Ali" };
            var duplicate = new Prescription { PrescriptionId = "rx-0001", PatientName = "Ali Copy" };

            queue.Enqueue(rx1);
            queue.Enqueue(duplicate);

            Assert.AreEqual(1, queue.Count);
            Assert.HasCount(1, queue.GetPending());

            bool threwOnNull = false;
            try
            {
                queue.Enqueue(null!);
            }
            catch (ArgumentNullException)
            {
                threwOnNull = true;
            }
            Assert.IsTrue(threwOnNull);

            queue.Clear();
            Assert.AreEqual(0, queue.Count);
        }

        [TestMethod]
        public void Medicine_Clone_CreatesIndependentSnapshotCopy()
        {
            var original = new Medicine
            {
                MedicineId = "MED-010",
                Name = "Panadol",
                Category = "Analgesic",
                Manufacturer = "GSK",
                Price = 20m,
                StockQuantity = 50,
                MinStockLevel = 10,
                ExpiryDate = new DateTime(2028, 1, 1),
                Unit = "Box"
            };

            var copy = original.Clone();
            original.Price = 99m;
            original.StockQuantity = 0;

            Assert.AreEqual("MED-010", copy.MedicineId);
            Assert.AreEqual("Panadol", copy.Name);
            Assert.AreEqual(20m, copy.Price);
            Assert.AreEqual(50, copy.StockQuantity);
            Assert.AreNotSame(original, copy);
        }

        [TestMethod]
        public void InventoryHistoryStack_PushAndPop_FollowsLifoOrder()
        {
            IInventoryHistoryStack stack = new InventoryHistoryStack();
            var action1 = new InventoryAction
            {
                ActionType = InventoryActionType.Add,
                AfterSnapshot = new Medicine { MedicineId = "MED-001", Name = "First" },
                Description = "Added MED-001"
            };
            var action2 = new InventoryAction
            {
                ActionType = InventoryActionType.Update,
                BeforeSnapshot = new Medicine { MedicineId = "MED-001", Price = 10m },
                AfterSnapshot = new Medicine { MedicineId = "MED-001", Price = 15m },
                Description = "Updated MED-001"
            };

            stack.Push(action1);
            stack.Push(action2);

            Assert.IsTrue(stack.CanUndo);
            Assert.AreEqual(2, stack.Count);
            Assert.AreEqual(InventoryActionType.Update, stack.Peek()?.ActionType);
            Assert.AreEqual(2, stack.Count);

            var popped1 = stack.Pop();
            var popped2 = stack.Pop();

            Assert.AreEqual(InventoryActionType.Update, popped1?.ActionType);
            Assert.AreEqual(InventoryActionType.Add, popped2?.ActionType);
            Assert.IsFalse(stack.CanUndo);
            Assert.AreEqual(0, stack.Count);
        }

        [TestMethod]
        public void InventoryHistoryStack_WhenEmpty_ReturnsNullAndRejectsNullPush()
        {
            IInventoryHistoryStack stack = new InventoryHistoryStack();

            Assert.IsFalse(stack.CanUndo);
            Assert.IsNull(stack.Peek());
            Assert.IsNull(stack.Pop());

            bool threwOnNull = false;
            try
            {
                stack.Push(null!);
            }
            catch (ArgumentNullException)
            {
                threwOnNull = true;
            }
            Assert.IsTrue(threwOnNull);

            stack.Push(new InventoryAction { ActionType = InventoryActionType.Delete });
            Assert.AreEqual(1, stack.Count);
            stack.Clear();
            Assert.AreEqual(0, stack.Count);
            Assert.IsFalse(stack.CanUndo);
        }

        [TestMethod]
        public void Repositories_DuplicateIdOnAddOrLoadAll_DoesNotDuplicateInBackingList()
        {
            var medRepo = new InMemoryMedicineRepository();
            medRepo.Add(new Medicine { MedicineId = "MED-001", Name = "Original" });
            medRepo.Add(new Medicine { MedicineId = "MED-001", Name = "Replaced" });

            Assert.HasCount(1, medRepo.GetAll().ToList());
            Assert.AreEqual("Replaced", medRepo.GetById("MED-001")?.Name);

            medRepo.LoadAll(new[]
            {
                new Medicine { MedicineId = "MED-010", Name = "First" },
                new Medicine { MedicineId = "MED-010", Name = "Latest" }
            });

            Assert.HasCount(1, medRepo.GetAll().ToList());
            Assert.AreEqual("Latest", medRepo.GetById("MED-010")?.Name);
        }
    }
}
