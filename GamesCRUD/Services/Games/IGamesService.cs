using GamesCRUD.Models;
using GamesCRUD.ViewModels;

namespace GamesCRUD.Services.Games
{
    public interface IGamesService
    {
        Task AddGame(CreateGameFormViewModel model);

        Task<Game?> EditGame(EditGameFormViewModel model);

        IQueryable<Game> GetGames();

        Game? GetById(int id);

        bool Delete(int id);
    }
}
