namespace readingtracker_project.Models
{
    // how many books I finished in one month, I use it for the bars on the stats page
    public class MonthStat
    {
        public string Name { get; set; } = "";
        public int Count { get; set; }
        // from 0 to 1 because I show it with a ProgressBar
        public double Progress { get; set; }
    }
}
