namespace Common
{
    public class NewsItem
    {
        public string Title { get; set; } = "";
        public DateTime Date { get; set; }
        public string Link { get; set; } = "";

        public NewsItem(string title, DateTime date, string link)
        {
            Title = title;
            Date = date;
            Link = link;
        }
        public NewsItem() { }
    }
}
