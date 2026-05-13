using CreatorService.Data.Contexts;
using CreatorService.Data.Entities;

namespace CreatorService.Data.Repositories;

public class CreatorRepository(CreatorDbContext context)
    : BaseRepository<CreatorEntity>(context), ICreatorRepository
{
}