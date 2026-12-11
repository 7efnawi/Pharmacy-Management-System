using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Repositories;
using PharmacyApp.Presentation;
using PharmacyApp.Presentation.Forms;
using PharmacyApp.Presentation.Helpers;

namespace PharmacyApp.Tests.Presentation
{
    [TestClass]
    public class ClipboardAndDragDropTests
    {
        [TestMethod]
        public void BuildDataObject_ContainsStructuredMedicineAndReadableText()
        {
            var med = new Medicine
            {
                MedicineId = "MED-001",
                Name = "Panadol Extra",
                Category = "Analgesic",
                Manufacturer = "GSK",
                Price = 18.00m,
                StockQuantity = 120,
                MinStockLevel = 25,
                ExpiryDate = new DateTime(2028, 5, 1),
                Unit = "Box"
            };

            var dataObject = MedicineClipboardHelper.BuildDataObject(med);

            Assert.IsTrue(dataObject.GetDataPresent(MedicineClipboardHelper.MedicineFormat));
            Assert.IsTrue(dataObject.GetDataPresent(DataFormats.UnicodeText));

            Assert.IsTrue(dataObject.TryGetData(DataFormats.UnicodeText, out string? text));
            Assert.IsNotNull(text);
            StringAssert.Contains(text, "Panadol Extra");
            StringAssert.Contains(text, "18.00");
        }

        [TestMethod]
        public void TryExtractMedicine_ReturnsCloneWithClearedId_ForSafePaste()
        {
            var med = new Medicine
            {
                MedicineId = "MED-001",
                Name = "Augmentin 1g",
                Category = "Antibiotic",
                Manufacturer = "GSK",
                Price = 95.00m,
                StockQuantity = 15,
                MinStockLevel = 10,
                ExpiryDate = new DateTime(2027, 12, 1),
                Unit = "Box"
            };

            var dataObject = MedicineClipboardHelper.BuildDataObject(med);
            var extracted = MedicineClipboardHelper.TryExtractMedicine(dataObject);

            Assert.IsNotNull(extracted);
            Assert.AreEqual(string.Empty, extracted.MedicineId);
            Assert.AreEqual("Augmentin 1g", extracted.Name);
            Assert.AreEqual(95.00m, extracted.Price);
            Assert.AreEqual(15, extracted.StockQuantity);
        }

        [TestMethod]
        public void TryExtractMedicine_ReturnsNull_WhenDataMissingOrCorrupt()
        {
            Assert.IsNull(MedicineClipboardHelper.TryExtractMedicine(null));

            var textOnly = new DataObject();
            textOnly.SetData(DataFormats.UnicodeText, "plain text");
            Assert.IsNull(MedicineClipboardHelper.TryExtractMedicine(textOnly));

            var corrupt = new DataObject();
            corrupt.SetData(MedicineClipboardHelper.MedicineFormat, "{ broken json");
            Assert.IsNull(MedicineClipboardHelper.TryExtractMedicine(corrupt));
        }

        [TestMethod]
        public void SaleForm_TryAddMedicineToCart_SupportsCopySemanticsAndValidatesStock()
        {
            var medRepo = new InMemoryMedicineRepository();
            var saleRepo = new InMemorySaleRepository();
            var med = new Medicine
            {
                Name = "Panadol",
                Category = "Analgesic",
                Price = 15m,
                StockQuantity = 5,
                MinStockLevel = 2,
                ExpiryDate = DateTime.Today.AddMonths(12),
                Unit = "Box"
            };
            medRepo.Add(med);

            using var form = new SaleForm(medRepo, saleRepo);

            bool firstAdded = form.TryAddMedicineToCart(med, 2);
            bool secondAdded = form.TryAddMedicineToCart(med, 3);
            bool exceeded = form.TryAddMedicineToCart(med, 1); // total would be 6 > stock 5

            Assert.IsTrue(firstAdded);
            Assert.IsTrue(secondAdded);
            Assert.IsFalse(exceeded);
            // Copy semantics: catalog stock remains 5 until checkout
            Assert.AreEqual(5, medRepo.GetById(med.MedicineId)?.StockQuantity);
        }

        [TestMethod]
        public void MainForm_TryGetDroppedJsonFile_AcceptsJsonAndRejectsNonJson()
        {
            var tempJson = Path.Combine(Path.GetTempPath(), $"drop_{Guid.NewGuid():N}.json");
            var tempTxt = Path.Combine(Path.GetTempPath(), $"drop_{Guid.NewGuid():N}.txt");
            File.WriteAllText(tempJson, "{}");
            File.WriteAllText(tempTxt, "hello");

            try
            {
                var jsonDrop = new DataObject(DataFormats.FileDrop, new[] { tempJson });
                Assert.IsTrue(MainForm.TryGetDroppedJsonFile(jsonDrop, out var extractedJson));
                Assert.AreEqual(tempJson, extractedJson);

                var txtDrop = new DataObject(DataFormats.FileDrop, new[] { tempTxt });
                Assert.IsFalse(MainForm.TryGetDroppedJsonFile(txtDrop, out _));

                Assert.IsFalse(MainForm.TryGetDroppedJsonFile(null, out _));
            }
            finally
            {
                if (File.Exists(tempJson)) File.Delete(tempJson);
                if (File.Exists(tempTxt)) File.Delete(tempTxt);
            }
        }

        [TestMethod]
        public void MedicineForm_EditMedicineExpiringLaterToday_DoesNotThrowOutOfRange()
        {
            var repo = new InMemoryMedicineRepository();
            var expiringToday = new Medicine
            {
                MedicineId = "MED-001",
                Name = "TodayExp",
                Category = "Analgesic",
                Price = 10m,
                StockQuantity = 5,
                MinStockLevel = 2,
                ExpiryDate = DateTime.Today.AddHours(18), // > DateTime.Today, but < Today.AddDays(1) MinDate
                Unit = "Box"
            };
            repo.Add(expiringToday);

            using var form = new MedicineForm(repo, expiringToday);
            Assert.AreEqual("Edit Medicine", form.Text);
        }
    }
}
