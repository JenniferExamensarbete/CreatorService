using CreatorService.Business.Interfaces;
using CreatorService.Business.Models;
using CreatorService.Data.Entities;
using CreatorService.Data.Repositories;

namespace CreatorService.Business.Services;

public class CreatorService(ICreatorRepository creatorRepository) : ICreatorService
{
    private readonly ICreatorRepository _creatorRepository = creatorRepository;

    public async Task<CreatorResult> CreateCreatorAsync(CreateCreatorRequest request)
    {
        var entity = new CreatorEntity
        {
            Name = request.Name,
            Age = request.Age,
            Location = request.Location,
            Interests = request.Interests,
            Notes = request.Notes,
            ImageUrl = request.ImageUrl
        };

        var result = await _creatorRepository.AddAsync(entity);

        return result.Success
            ? new CreatorResult { Success = true }
            : new CreatorResult { Success = false, Error = result.Error };
    }

    public async Task<CreatorResult<IEnumerable<Creator>>> GetCreatorsAsync()
    {
        var result = await _creatorRepository.GetAllAsync();

        if (!result.Success || result.Result == null)
        {
            return new CreatorResult<IEnumerable<Creator>>
            {
                Success = false,
                Error = result.Error
            };
        }

        var creators = result.Result
            .OrderBy(x => x.Name)
            .Select(MapToCreator);

        return new CreatorResult<IEnumerable<Creator>>
        {
            Success = true,
            Result = creators
        };
    }

    public async Task<CreatorResult<Creator?>> GetCreatorAsync(string id)
    {
        var result = await _creatorRepository.GetAsync(x => x.Id == id);

        if (!result.Success || result.Result == null)
        {
            return new CreatorResult<Creator?>
            {
                Success = false,
                Error = result.Error ?? "Creator not found."
            };
        }

        return new CreatorResult<Creator?>
        {
            Success = true,
            Result = MapToCreator(result.Result)
        };
    }

    public async Task<CreatorResult> UpdateCreatorAsync(string id, UpdateCreatorRequest request)
    {
        var result = await _creatorRepository.GetAsync(x => x.Id == id);

        if (!result.Success || result.Result == null)
        {
            return new CreatorResult
            {
                Success = false,
                Error = result.Error ?? "Creator not found."
            };
        }

        var entity = result.Result;

        entity.Name = request.Name ?? entity.Name;
        entity.Age = request.Age ?? entity.Age;
        entity.Location = request.Location ?? entity.Location;
        entity.Interests = request.Interests ?? entity.Interests;
        entity.Notes = request.Notes ?? entity.Notes;
        entity.ImageUrl = request.ImageUrl ?? entity.ImageUrl;
        entity.UpdatedAt = DateTime.UtcNow;

        var updateResult = await _creatorRepository.UpdateAsync(entity);

        return updateResult.Success
            ? new CreatorResult { Success = true }
            : new CreatorResult { Success = false, Error = updateResult.Error };
    }

    public async Task<CreatorResult> DeleteCreatorAsync(string id)
    {
        var result = await _creatorRepository.GetAsync(x => x.Id == id);

        if (!result.Success || result.Result == null)
        {
            return new CreatorResult
            {
                Success = false,
                Error = result.Error ?? "Creator not found."
            };
        }

        var deleteResult = await _creatorRepository.DeleteAsync(result.Result);

        return deleteResult.Success
            ? new CreatorResult { Success = true }
            : new CreatorResult { Success = false, Error = deleteResult.Error };
    }

    private static Creator MapToCreator(CreatorEntity entity)
    {
        return new Creator
        {
            Id = entity.Id,
            Name = entity.Name,
            Age = entity.Age,
            Location = entity.Location,
            Interests = entity.Interests,
            Notes = entity.Notes,
            ImageUrl = entity.ImageUrl,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}