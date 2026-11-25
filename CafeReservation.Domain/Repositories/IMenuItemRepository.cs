using CafeReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CafeReservation.Domain.Repositories
{
    public interface IMenuItemRepository
    {
        Task<bool> Exists(int menuItemId);
        Task<int> AddAsync(MenuItem menuItem);
        Task<IReadOnlyList<MenuItem>> GetByIdsAsync(List<int> ids,CancellationToken cancellationToken);
        Task<IEnumerable<MenuItem>> GetAllAsync();
        Task<MenuItem?> GetItemAsync(int menuItemId);

    }
}
