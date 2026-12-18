using EquipmentRental.DL.Models;

namespace EquipmentRental.DL.Repositories;

public interface IDataRepository
{
    /// <summary>Full path of the storage file.</summary>
    string Location { get; }

    AppData Load();
    void Save(AppData data);
}
