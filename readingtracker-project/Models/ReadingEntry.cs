namespace readingtracker_project.Models
{
    // one time I updated my page in a book, I keep these as my reading history
    public class ReadingEntry
    {
        public DateTime Date { get; set; }
        public int Pages { get; set; }
    }
}
