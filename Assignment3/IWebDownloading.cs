using System.ServiceModel;

namespace Assignment3
{
    [ServiceContract]
    public interface IWebDownloading
    {
        // Defines the method to download web content as a string.
        [OperationContract]
        string GetWebContent(string url);
    }
}