using System;
using System.Net;

namespace Assignment3
{
    public class WebDownloading : IWebDownloading
    {
        public string GetWebContent(string url)
        {
            try
            {
                // Use WebClient to download the HTML text from the provided URL.
                using (WebClient client = new WebClient())
                {
                    string htmlCode = client.DownloadString(url);
                    return htmlCode;
                }
            }
            catch (Exception ex)
            {
                // Return an error message if the URL is invalid or the download fails.
                return "Error downloading content: " + ex.Message;
            }
        }
    }
}