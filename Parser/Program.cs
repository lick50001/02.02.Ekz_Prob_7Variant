using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Parser
{
    public class Program
    {
        static string jsonlatest = "[]";
        static void Main()
        {
            CultureInfo ru = new CultureInfo("ru-RU");
            Trace.Listeners.Add(new TextWriterTraceListener("log.txt"));
            Trace.AutoFlush = true;

            Console.WriteLine("Введите период обновления");
            int second = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Введите дату новости(dd.MM.yyyy)");
            DateTime Date = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

            HttpClient client = new HttpClient();

            Task.Run(() =>
            {
                TcpListener server = new TcpListener(IPAddress.Any, 5000);
                server.Start();
                while (true)
                {
                    using TcpClient tcpClient = server.AcceptTcpClient();
                    using NetworkStream stream = tcpClient.GetStream();

                    byte[] data = Encoding.UTF8.GetBytes(jsonlatest);
                    stream.Write(data, 0, data.Length);
                }

            });
            while (true)
            {
                HttpResponseMessage response = client.GetAsync("https://permaviat.ru/news/").Result;
                string html = response.Content.ReadAsStringAsync().Result;

                Trace.WriteLine("Status " + response.StatusCode);
                Trace.WriteLine("html " + html);

                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);
                var cards = doc.DocumentNode.SelectNodes("//div[contains(@class, 'news')]");
                List<NewsItem> newList = new List<NewsItem>();
                foreach (var card in cards)
                {
                    var TitleNode = card.SelectSingleNode(".//div[contains(@class, 'header')]");
                    var DateDayNode = card.SelectSingleNode(".//div[contains(@class, 'day')]");
                    var DateMonthNode = card.SelectSingleNode(".//div[contains(@class, 'month')]");
                    var DateYearNode = card.SelectSingleNode(".//div[contains(@class, 'year')]");
                    var LinkNode = card.SelectSingleNode(".//a");

                    if (TitleNode == null || DateDayNode == null || DateMonthNode == null || DateYearNode == null || LinkNode == null)
                        continue;

                    string title = WebUtility.HtmlDecode(TitleNode.InnerText.Trim());
                    string day = DateDayNode.InnerText.Trim();
                    string month = DateMonthNode.InnerText.Trim();
                    string year = DateYearNode.InnerText.Trim();
                    string linktext = LinkNode.GetAttributeValue("href", "");

                    DateTime date = DateTime.Parse($"{day} {month} {year}", ru);
                    var link = "https://permaviat.ru" + linktext;

                    if (date.Day != Date.Day || date.Month != Date.Month || date.Year != Date.Year)
                        continue;

                    Console.WriteLine($"{title} | {date:dd.MM.yyyy} | {link} ");
                    newList.Add(new NewsItem(title, date, link));
                }
                jsonlatest = JsonSerializer.Serialize(newList);
                Thread.Sleep(second * 1000);
            }
        }
    }
}