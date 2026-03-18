using Newtonsoft.Json;

namespace MarvelComicsHGF.Models
{
    public class ComicsList
    {
        [JsonProperty("items")]
        public List<Comic> Comics { get; set; }
    }
}
