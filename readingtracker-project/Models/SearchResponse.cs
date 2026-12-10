using System.Text.Json.Serialization;

namespace readingtracker_project.Models
{
    // this is the whole answer from the search, the books are inside Docs
    public class SearchResponse
    {
        [JsonPropertyName("numFound")]
        public int NumFound { get; set; }

        [JsonPropertyName("docs")]
        public List<BookSearchResult> Docs { get; set; } = new();
    }
}
