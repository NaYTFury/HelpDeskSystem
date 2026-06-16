using HelpDeskSystem.Interfaces;
using HelpDeskSystem.Models;

namespace HelpDeskSystem.Services;

public class RequestService : IRequestService
{
    private readonly IRequestRepository _requestRepository;

    public RequestService(IRequestRepository requestRepository)
    {
        _requestRepository = requestRepository;
    }

    public Task<IEnumerable<Request>> GetAllAsync()
    {
        return _requestRepository.GetAllAsync();
    }

    public Task<Request?> GetByIdAsync(Guid id)
    {
        return _requestRepository.GetByIdAsync(id);
    }

    public Task<Request> CreateAsync(CreateRequestDto requestDto)
    {
        var request = new Request
        {
            Id = Guid.NewGuid(),
            Title = requestDto.Title.Trim(),
            Description = requestDto.Description.Trim(),
            AuthorName = requestDto.AuthorName.Trim(),
            CreatedAt = DateTime.UtcNow,
            Status = RequestStatus.New,
            Priority = requestDto.Priority.Trim()
        };

        return _requestRepository.CreateAsync(request);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateRequestDto requestDto)
    {
        var request = await _requestRepository.GetByIdAsync(id);

        if (request is null)
        {
            return false;
        }

        request.Title = requestDto.Title.Trim();
        request.Description = requestDto.Description.Trim();
        request.AuthorName = requestDto.AuthorName.Trim();
        request.Priority = requestDto.Priority.Trim();

        return await _requestRepository.UpdateAsync(request);
    }

    public async Task<bool> UpdateStatusAsync(Guid id, RequestStatus status)
    {
        var request = await _requestRepository.GetByIdAsync(id);

        if (request is null)
        {
            return false;
        }

        request.Status = status;
        return await _requestRepository.UpdateAsync(request);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        return _requestRepository.DeleteAsync(id);
    }
}
