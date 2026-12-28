using MinibusScheduleApp.Desktop.Services.Models;

namespace MinibusScheduleApp.Desktop.Services.Interfaces;

public interface IFleetService
{
    Task<IReadOnlyList<ReferenceRow>> ListAsync(ReferenceKind kind);
    Task SaveReferenceAsync(ReferenceKind kind, ReferenceRow input);
    Task<MinibusCard> GetMinibusAsync(int id);
    Task SaveMinibusAsync(MinibusCard input);
}
