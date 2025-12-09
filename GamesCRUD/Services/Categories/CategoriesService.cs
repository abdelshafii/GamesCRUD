using GamesCRUD.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GamesCRUD.Services.Categories
{
    public class CategoriesService : ICategoriesService
    {
        private readonly dbContext _db;

        public CategoriesService(dbContext db)
        {
            _db = db;
        }

        public IEnumerable<SelectListItem> GetCategories()
        {
            return _db.Categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .OrderBy(c => c.Text).AsNoTracking().ToList() ;
        }
    }
}
