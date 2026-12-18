namespace readingtracker_project.Models
{
    // one search that I saved in the cache file, with the time I downloaded it
    public class CachedSearch
    {
        public string Query { get; set; } = "";
        public DateTime SavedAt { get; set; }
        public int NumFound { get; set; }
        public List<BookSearchResult> Results { get; set; } = new();
    }
}
