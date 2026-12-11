using PharmacyApp.Domain.Entities;

namespace PharmacyApp.Domain.Interfaces
{
    /// <summary>
    /// Contract for saving and loading persistent pharmacy application state.
    /// </summary>
    public interface IDataStorageService
    {
        void Save(string filePath, PharmacyDataSnapshot snapshot);
        PharmacyDataSnapshot Load(string filePath);
    }
}
