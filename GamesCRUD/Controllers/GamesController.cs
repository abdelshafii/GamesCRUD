using GamesCRUD.Data;
using GamesCRUD.Services.Categories;
using GamesCRUD.Services.Devices;
using GamesCRUD.Services.Games;
using GamesCRUD.Services.Upload;
using GamesCRUD.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GamesCRUD.Controllers
{
    public class GamesController : Controller
    {
        private readonly ICategoriesService _categoryService;
        private readonly IDevicesService _devicesService;
        private readonly IGamesService _gamesService;

        public GamesController(ICategoriesService categoryServices, IDevicesService devicesServices, IGamesService gamesServices)
        {
            _categoryService = categoryServices;
            _devicesService = devicesServices;
            _gamesService = gamesServices;
        }

        public IActionResult Index()
        {
            var games = _gamesService.GetGames();
            return View(games.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            CreateGameFormViewModel model = new()
            {
                Categories = _categoryService.GetCategories(),
                Devices = _devicesService.GetDevices()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateGameFormViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    viewModel.Categories = _categoryService.GetCategories();
                    viewModel.Devices = _devicesService.GetDevices();
                    return View(viewModel);
                }

                await _gamesService.AddGame(viewModel);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Cover", ex.Message);
                viewModel.Categories = _categoryService.GetCategories();
                viewModel.Devices = _devicesService.GetDevices();

                return View(viewModel);
            }
        }

        public IActionResult Details(int id)
        {
            var game = _gamesService.GetById(id);

            if (game is null)
            {
                return NotFound();
            }

            return View(game);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var game = _gamesService.GetById(id);

            if (game is null)
            {
                return NotFound();
            }


            //I can use auto mapper here
            EditGameFormViewModel viewModel = new()
            {
                Id = id,
                Categories = _categoryService.GetCategories(),
                Devices = _devicesService.GetDevices(),
                Name = game.Name,
                Description = game.Description,
                CategoryId = game.CategoryId,
                SelectedDevices = game.Devices.Select(d => d.DeviceId).ToList(),
                CurrentCover = game.Cover,
            };




            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditGameFormViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    viewModel.Categories = _categoryService.GetCategories();
                    viewModel.Devices = _devicesService.GetDevices();
                    return View(viewModel);
                }

                var game = await _gamesService.EditGame(viewModel);

                if (game is null)
                    return BadRequest();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Cover", ex.Message);
                viewModel.Categories = _categoryService.GetCategories();
                viewModel.Devices = _devicesService.GetDevices();

                return View(viewModel);
            }
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var isDeleted = _gamesService.Delete(id);

            return isDeleted ? Ok() : BadRequest();
        }

    }
}
