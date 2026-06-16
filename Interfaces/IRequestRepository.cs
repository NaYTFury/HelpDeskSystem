using HelpDeskSystem.Models;

namespace HelpDeskSystem.Interfaces;

public interface IRequestRepository
{
    Task<IEnumerable<Request>> GetAllAsync();

    Task<Request?> GetByIdAsync(Guid id);

    Task<Request> CreateAsync(Request request);

    Task<bool> UpdateAsync(Request request);

    Task<bool> DeleteAsync(Guid id);
}
