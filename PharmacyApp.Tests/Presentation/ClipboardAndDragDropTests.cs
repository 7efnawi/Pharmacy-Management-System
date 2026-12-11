using System;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PharmacyApp.Domain.Entities;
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
    }
}
