using System.ServiceModel;
using System.ServiceModel.Web;

namespace Assignment3
{
    [ServiceContract]
    public interface ICarDealAnalyzer
    {
        // Defines a RESTful GET method for analyzing car deals.
        // UriTemplate defines the URL structure for the REST API.
        [OperationContract]
        [WebGet(UriTemplate = "/Analyze?details={carDetails}")]
        string AnalyzeDeal(string carDetails);
    }
}