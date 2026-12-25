using System;
using System.Data;
using System.IO;
using System.Net;
using System.Threading;

class Program
{

    static void Main()
    {

        Console.WriteLine("Starting threads...");

        Thread t1 = new Thread(() => DownloadAndPrint("https://www.cnn.com"));
        t1.Start();
        Console.WriteLine("Thread 1 started...");

        Thread t2 = new Thread(() => DownloadAndPrint("https://www.amazon.com"));
        t2.Start();
        Console.WriteLine("Thread 2 started...");

        Thread t3 = new Thread(() => DownloadAndPrint("https://www.programmingadvices.com/"));
        t3.Start();

        //https://www.programmingadvices.com/  https://www.programmingadvices.com/

        Console.WriteLine("Enter URL To Download Page\n");
        string URL = Console.ReadLine();
        Console.WriteLine("Thread 3 started...\n");
        Thread t4 = new Thread(() => DownloadAndSaveiInFile(URL, $"C:/Programing/Programming Courses Info/{GetNameFromURL(URL)}.html"));
        t4.Start();
        Console.WriteLine("Thread 4 started...\n");


        t1.Join();
        t2.Join();
        t3.Join();
        t4.Join();

        Timer timer;

        Console.WriteLine("\nDone all threads finished execution.");

    }

    static string  GetNameFromURL(string url)
    {
        char[] InvalidChars = Path.GetInvalidFileNameChars();
        foreach(char c in InvalidChars)
        {
            url = url.Replace(c.ToString(), "");
        }

        url = url.Replace("https", "");
        url = url.Replace("http", "");
        url = url.Replace("www.", "");
        url = url.Replace(".com", "");
        
        return url;
    }
    static void DownloadAndSaveiInFile(string url, string outputPath, bool overwrite = true)
    {
        
        try
        {
            using (var client = new WebClient())
            {
                // Ensure proper encoding for Arabic or special characters
                client.Encoding = System.Text.Encoding.UTF8;

                client.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36");

                string content = client.DownloadString(url);

                // Ensure the target directory exists before writing the file
                string directory = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                //Optional: Skip saving if the file already exists
                if (!overwrite && File.Exists(outputPath))
                {
                    Console.WriteLine($"File already exists, skipping: {outputPath}");
                    return;
                }

                // Save the HTML content (creates the file or overwrites it if it exists)
                File.WriteAllText(outputPath, content, System.Text.Encoding.UTF8);

                Console.WriteLine($"Saved to: {outputPath} (Size: {content.Length} characters)");
            }
        }
        catch (WebException ex)
        {
            Console.WriteLine($"Failed to download URL {url}: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error while saving file: {ex.Message}");
        }
    }

    static void DownloadAndPrint(string url)
    {
        string content;

        using (WebClient client = new WebClient())
        {
            // Simulate some work by adding a delay
            Thread.Sleep(100);
            client.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36");
            // Download the content of the web page
            content = client.DownloadString(url);
        }

        Console.WriteLine($"{url}: {content.Length} characters downloaded");


    }
}
