using Microsoft.AspNetCore.Mvc.Rendering;

namespace GamesCRUD.Services.Categories
{
    public interface ICategoriesService
    {
        IEnumerable<SelectListItem> GetCategories();
    }
}
