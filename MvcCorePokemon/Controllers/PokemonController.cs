using Microsoft.AspNetCore.Mvc;
using PokemonNugetRGM.Models;
using PokemonNugetRGM.Repositories;

namespace MvcCorePokemon.Controllers
{
    public class PokemonController : Controller
    {
        private RepositoryPokemon repo;

        public PokemonController()
        {
            repo = new RepositoryPokemon();
        }

        public IActionResult Index()
        {
            List<PokemonCard> pokemons = this.repo.GetPokemonCards();

            return View(pokemons);
        }

        public IActionResult BuscarPorPt(int? pt)
        {
            List<PokemonCard> pokemons = new List<PokemonCard>();
            if (!pt.HasValue)
            {
                pokemons = this.repo.GetPokemonCards();
            }
            else
            {
                pokemons = this.repo.GetPokemonCardsByPt(pt.Value);
            }
            return View(pokemons);
        }

        public IActionResult Details(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return RedirectToAction(nameof(Index));
            }

            PokemonCard? pokemon = this.repo.GetPokemonCard(name);

            if (pokemon == null)
            {
                return NotFound();
            }

            return View(pokemon);
        }
    }
}