using MusicStore.Dto.Request;
using MusicStore.Entities;

namespace MusicStore.Repositories.Abstractions
{
    public interface IConcertRepository : IRepositoryBase<Concert>
    {
        Task<ICollection<ConcertInfo>> GetAsync(string? title, PaginationDto pagination);
        Task FinalizeAsync(int id);
    }
}
