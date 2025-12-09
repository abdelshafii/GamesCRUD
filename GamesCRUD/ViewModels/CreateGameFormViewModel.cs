using GamesCRUD.Attriputes;
using GamesCRUD.Options;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GamesCRUD.ViewModels
{
    public class CreateGameFormViewModel : GameFormViewModel
    {
        public IFormFile Cover { get; set; } = default!;

    }
}
