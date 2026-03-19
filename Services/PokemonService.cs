using CSPokeBola.DTOs;
using CSPokeBola.Models;
using Microsoft.Extensions.Caching.Memory; 

namespace CSPokeBola.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache; 
        private readonly string _pokemonCacheKey = "Pokedex_50"; 

        public PokemonService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;
        }

        public async Task<List<Pokemon>> GetPokemonsAsync()
        {
            if (!_cache.TryGetValue(_pokemonCacheKey, out List<Pokemon> pokemonList))
            {
                // Si NO están en memoria
                var tasks = Enumerable.Range(1, 50).Select(id => GetPokemonAsync(id));
                var results = await Task.WhenAll(tasks);
                pokemonList = results.Where(p => p != null && p.Id != 0).ToList();

                // Guardamos en la memoria por 60 minutos
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(60));

                _cache.Set(_pokemonCacheKey, pokemonList, cacheOptions);
            }

            return pokemonList;
        }

        public async Task<Pokemon> GetPokemonAsync(int id)
        {
            try
            {
                // cache individual
                string individualKey = $"Pokemon_{id}";
                if (!_cache.TryGetValue(individualKey, out Pokemon pokemon))
                {
                    var response = await _httpClient.GetFromJsonAsync<PokeApiResponse>($"https://pokeapi.co/api/v2/pokemon/{id}");
                    if (response == null) return new Pokemon();

                    pokemon = new Pokemon
                    {
                        Id = response.Id,
                        Name = response.Name,
                        Image = response.Sprites.FrontDefault,
                        Type = string.Join(", ", response.Types.Select(t => t.Type.Name))
                    };
                    _cache.Set(individualKey, pokemon, TimeSpan.FromMinutes(60));
                }
                return pokemon;
            }
            catch
            {
                return new Pokemon();
            }
        }
    }
}