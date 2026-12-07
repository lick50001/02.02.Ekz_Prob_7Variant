namespace Common
{
    public class NewsItem
    {
        string Title { get; set; } = "";
        DateTime Date { get; set; }
        string Link { get; set; } = "";

        public NewsItem(string title, DateTime date, string link)
        {
            Title = title;
            Date = date;
            Link = link;
        }
        public NewsItem() { }
    }
}
