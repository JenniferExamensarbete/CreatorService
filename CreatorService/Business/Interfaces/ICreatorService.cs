using CreatorService.Business.Models;

namespace CreatorService.Business.Interfaces;

public interface ICreatorService
{
    Task<CreatorResult> CreateCreatorAsync(CreateCreatorRequest request);
    Task<CreatorResult<Creator?>> GetCreatorAsync(string id);
    Task<CreatorResult<IEnumerable<Creator>>> GetCreatorsAsync();
    Task<CreatorResult> UpdateCreatorAsync(string id, UpdateCreatorRequest request);
    Task<CreatorResult> DeleteCreatorAsync(string id);
}