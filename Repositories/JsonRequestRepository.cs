using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDeskSystem.Interfaces;
using HelpDeskSystem.Models;

namespace HelpDeskSystem.Repositories;

public class JsonRequestRepository : IRequestRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public JsonRequestRepository(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "Data", "requests.json");
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };
        _jsonOptions.Converters.Add(new JsonStringEnumConverter());

        EnsureStorageExists();
    }

    public async Task<IEnumerable<Request>> GetAllAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            return await ReadRequestsAsync();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Request?> GetByIdAsync(Guid id)
    {
        await _semaphore.WaitAsync();
        try
        {
            var requests = await ReadRequestsAsync();
            return requests.FirstOrDefault(request => request.Id == id);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Request> CreateAsync(Request request)
    {
        await _semaphore.WaitAsync();
        try
        {
            var requests = await ReadRequestsAsync();
            requests.Add(request);
            await WriteRequestsAsync(requests);
            return request;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<bool> UpdateAsync(Request request)
    {
        await _semaphore.WaitAsync();
        try
        {
            var requests = await ReadRequestsAsync();
            var index = requests.FindIndex(existingRequest => existingRequest.Id == request.Id);

            if (index == -1)
            {
                return false;
            }

            requests[index] = request;
            await WriteRequestsAsync(requests);
            return true;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await _semaphore.WaitAsync();
        try
        {
            var requests = await ReadRequestsAsync();
            var request = requests.FirstOrDefault(existingRequest => existingRequest.Id == id);

            if (request is null)
            {
                return false;
            }

            requests.Remove(request);
            await WriteRequestsAsync(requests);
            return true;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private void EnsureStorageExists()
    {
        var directoryPath = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    private async Task<List<Request>> ReadRequestsAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Request>();
        }

        await using var stream = File.OpenRead(_filePath);
        var requests = await JsonSerializer.DeserializeAsync<List<Request>>(stream, _jsonOptions);
        return requests ?? new List<Request>();
    }

    private async Task WriteRequestsAsync(List<Request> requests)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, requests, _jsonOptions);
    }
}
