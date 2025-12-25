using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MusicStore.Dto.Request;
using MusicStore.Entities;
using MusicStore.Persistence;
using MusicStore.Repositories.Abstractions;
using MusicStore.Repositories.Utils;

namespace MusicStore.Repositories.Implementations
{
    public class ConcertRepository : RepositoryBase<Concert>, IConcertRepository
    {
        private readonly IHttpContextAccessor httpContext;

        public ConcertRepository(ApplicationDbContext context, IHttpContextAccessor httpContext) : base(context)
        {
            this.httpContext = httpContext;
        }

        public async Task<ICollection<ConcertInfo>> GetAsync(string? title, PaginationDto pagination)
        {
            var queryable = context.Set<Concert>()
               .Where(x => x.Title.Contains(title ?? string.Empty))
               .IgnoreQueryFilters()
               .AsNoTracking()
               .Select(x => new ConcertInfo
               {
                   Id = x.Id,
                   Title = x.Title,
                   Description = x.Description,
                   Place = x.Place,
                   UnitPrice = x.UnitPrice,
                   Genre = x.Genre.Name,
                   GenreId = x.GenreId,
                   DateEvent = x.DateEvent.ToShortDateString(),
                   TimeEvent = x.DateEvent.ToShortTimeString(),
                   ImageUrl = x.ImageUrl,
                   TicketsQuantity = x.TicketsQuantity,
                   Finalized = x.Finalized,
                   Status = x.Status ? "Activo" : "Inactivo"
               })
               .AsQueryable();

            await httpContext.HttpContext.InsertarPaginacionHeader(queryable);
            var response = await queryable.OrderBy(x => x.Id).Paginate(pagination).ToListAsync();
            return response;
        }

        public async Task FinalizeAsync(int id)
        {
            var entity = await GetAsync(id);
            if (entity is not null)
            {
                entity.Finalized = true;
                await UpdateAsync();
            }
        }
    }
}
