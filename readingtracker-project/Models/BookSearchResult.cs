using System.Text.Json.Serialization;

namespace readingtracker_project.Models
{
    // this is one book from the search results
    // I made it with json2csharp and then changed the names so they look nicer
    public class BookSearchResult
    {
        [JsonPropertyName("key")]
        public string Key { get; set; } = "";

        [JsonPropertyName("title")]
        public string Title { get; set; } = "";

        // some books dont have an author, so I let this be empty
        [JsonPropertyName("author_name")]
        public List<string>? AuthorNames { get; set; }

        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }

        [JsonPropertyName("cover_i")]
        public int? CoverId { get; set; }

        [JsonPropertyName("edition_count")]
        public int? EditionCount { get; set; }

        // I made this so it says Unknown author when there is no author
        [JsonIgnore]
        public string AuthorText
        {
            get
            {
                if (AuthorNames == null || AuthorNames.Count == 0)
                    return "Unknown author";

                return string.Join(", ", AuthorNames);
            }
        }

        // same thing for the year
        [JsonIgnore]
        public string YearText
        {
            get
            {
                if (FirstPublishYear == null)
                    return "Year unknown";

                return $"First published {FirstPublishYear}";
            }
        }
    }
}
