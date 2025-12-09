using GamesCRUD.Data;
using GamesCRUD.Models;
using GamesCRUD.Options;
using GamesCRUD.Services.Upload;
using GamesCRUD.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;

namespace GamesCRUD.Services.Games
{
    public class GamesService : IGamesService
    {
        private readonly dbContext _db;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _imagePath;
        private readonly ConstOptions _options;
        private readonly UploadService _uploadService;

        public GamesService(dbContext db, IWebHostEnvironment webHostEnvironment, IOptions<ConstOptions> options, UploadService uploadService)
        {
            _db = db;
            _options = options.Value;
            _webHostEnvironment = webHostEnvironment;
            _imagePath = $"{_webHostEnvironment.WebRootPath}{_options.ImagePath}";
            _uploadService = uploadService;
        }

        public async Task AddGame(CreateGameFormViewModel model)
        {

            if (!Directory.Exists(_imagePath))
            {
                Directory.CreateDirectory(_imagePath);
            }

            _uploadService.ValidateFile(model.Cover);



            Game game = new()
            {
                Name = model.Name,
                CategoryId = model.CategoryId,
                Cover = await SaveCover(model.Cover),
                Description = model.Description,
                Devices = model.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList()
            };
            await _db.Games.AddAsync(game);
            await _db.SaveChangesAsync();
        }

        public IQueryable<Game> GetGames()
        {
            return _db.Games.Include(g => g.category).Include(g => g.Devices).ThenInclude(d => d.Device).AsNoTracking();
        }

        public Game? GetById(int id)
        {
            return _db.Games
                .Include(g => g.category)
                .Include(g => g.Devices)
                .ThenInclude(d => d.Device)
                .AsNoTracking()
                .SingleOrDefault(g => g.Id == id);
        }

        public async Task<Game?> EditGame(EditGameFormViewModel model)
        {
            var game = _db.Games
                .Include(g => g.Devices)
                .SingleOrDefault(g => g.Id == model.Id);

            if (game is null)
                return null;

            var hasNewCover = model.Cover is not null;

            var oldCover = game.Cover;
            game.Cover = oldCover;
            game.Name = model.Name;
            game.CategoryId = model.CategoryId;
            game.Description = model.Description;
            game.Devices = model.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList();

            if (hasNewCover)
            {
                game.Cover = await SaveCover(model.Cover!);
            }

            var effectedRows = _db.SaveChanges();

            if (effectedRows > 0)
            {
                if (hasNewCover)
                {
                    var cover = Path.Combine(_imagePath, oldCover);
                    File.Delete(cover);
                }
                return game;
            }
            else
            {
                var cover = Path.Combine(_imagePath, game.Cover);
                File.Delete(cover);
                return null;
            }
        }

        public bool Delete(int id)
        {
            var isDeleted = false;
            var game = _db.Games.Find(id);
            
            if (game is null)
                return isDeleted;

            _db.Remove(game);

            var effecteRows = _db.SaveChanges();
            if (effecteRows > 0)
            {
                isDeleted = true;
                var cover = Path.Combine(_imagePath, game.Cover);
                File.Delete(cover);
            }

            return isDeleted;
        }

        private async Task<string> SaveCover(IFormFile cover)
        {
            var coverName = $"{Guid.NewGuid()}{Path.GetExtension(cover.FileName)}";
            var path = Path.Combine(_imagePath, coverName);

            using var stream = File.Create(path);
            await cover.CopyToAsync(stream);

            return coverName;
        }


    }
}
