using System;
using System.Collections.Generic;

public class  NewsArticle  // مقال اخباري
{
    public string Title { get; }
    public string content { get; }

    public NewsArticle(string title, string content)
    {
        this.Title = title;
        this.content = content;
    }
}

public class NewsPulbisher  // ناشر الاخبار
{
    public event EventHandler<NewsArticle> NewsPublished;

    public void PublishNews(string title, string content)
    {
        NewsArticle article = new NewsArticle(title, content);
        Console.WriteLine($"Publishing news: {article.Title}\n");

        NewsPublished.Invoke(this, article);
    }
}

public class NewsSubscriber // مشترك الاخبار
{
    string Name;
    
    public NewsSubscriber(string name)
    {
        this.Name = name;
    }  

    public void subscribe(NewsPulbisher publisher)
    {
        publisher.NewsPublished += OnNewsPublished;
    }

    public void unsubscribe(NewsPulbisher publisher)
    {
        publisher.NewsPublished -= OnNewsPublished;
    }

    void OnNewsPublished(object sender, NewsArticle article)
    {

        Console.WriteLine($"{Name} Received a new news article:");
        Console.WriteLine($"Title: {article.Title}");
        Console.WriteLine($"Content: {article.content}");
    }
}
public class Program
{
    static void Main()
    {
        NewsPulbisher publisher = new NewsPulbisher();
        NewsSubscriber subscriber = new NewsSubscriber("1- Mohamed");

        subscriber.subscribe(publisher);

        publisher.PublishNews("Breaking News", "This is the content of the breaking news article.");
        NewsSubscriber subscriber2 = new NewsSubscriber("2- Ahmed");

        subscriber2.subscribe(publisher);

        publisher.PublishNews("Another News", "This is the content of another news article.");
        subscriber.unsubscribe(publisher);
        publisher.PublishNews("New News", "This is the content of another news article.");



    }
}
