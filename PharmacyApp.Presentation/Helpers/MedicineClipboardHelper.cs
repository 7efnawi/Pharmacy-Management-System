using System;
using System.Globalization;
using System.Text.Json;
using System.Windows.Forms;
using PharmacyApp.Domain.Entities;

namespace PharmacyApp.Presentation.Helpers
{
    /// <summary>
    /// Handles dual-format Clipboard Copy, Cut, and Paste operations for Medicine records.
    /// Stores structured JSON under a custom format alongside human-readable Unicode text.
    /// </summary>
    public static class MedicineClipboardHelper
    {
        public const string MedicineFormat = "PharmacyApp.MedicineJson";

        public static DataObject BuildDataObject(Medicine medicine)
        {
            if (medicine is null) throw new ArgumentNullException(nameof(medicine));

            var data = new DataObject();
            var json = JsonSerializer.Serialize(medicine.Clone());
            var summary = string.Create(
                CultureInfo.InvariantCulture,
                $"{medicine.Name} | {medicine.Category} | ${medicine.Price:F2} | Stock: {medicine.StockQuantity} | Expiry: {medicine.ExpiryDate:yyyy-MM-dd}");

            data.SetData(MedicineFormat, json);
            data.SetData(DataFormats.UnicodeText, summary);
            return data;
        }

        public static Medicine? TryExtractMedicine(IDataObject? dataObject)
        {
            if (dataObject is null || !dataObject.GetDataPresent(MedicineFormat))
            {
                return null;
            }

            if (dataObject.GetData(MedicineFormat) is not string json || string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                var med = JsonSerializer.Deserialize<Medicine>(json);
                if (med is null) return null;

                // Clear ID so pasting registers a distinct SKU instead of colliding.
                med.MedicineId = string.Empty;
                return med;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        public static void Copy(Medicine medicine)
        {
            Clipboard.SetDataObject(BuildDataObject(medicine), copy: true);
        }

        public static Medicine? Read()
        {
            return TryExtractMedicine(Clipboard.GetDataObject());
        }
    }
}
