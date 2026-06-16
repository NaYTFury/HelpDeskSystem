using HelpDeskSystem.Models;

namespace HelpDeskSystem.Interfaces;

public interface IRequestService
{
    Task<IEnumerable<Request>> GetAllAsync();

    Task<Request?> GetByIdAsync(Guid id);

    Task<Request> CreateAsync(CreateRequestDto requestDto);

    Task<bool> UpdateAsync(Guid id, UpdateRequestDto requestDto);

    Task<bool> UpdateStatusAsync(Guid id, RequestStatus status);

    Task<bool> DeleteAsync(Guid id);
}
