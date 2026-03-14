using System.Collections.Generic;
using System.ServiceModel;

namespace Assignment3
{
    /// <summary>
    /// Service contract for the DealHistory elective service.
    /// Provides operations to save and retrieve past car deal evaluations
    /// using file-based persistent storage (no database used).
    /// </summary>
    [ServiceContract]
    public interface IDealHistory
    {
        /// <summary>
        /// Saves a car deal evaluation record to persistent storage.
        /// </summary>
        /// <param name="url">The Craigslist listing URL that was analyzed.</param>
        /// <param name="result">The deal classification result (e.g., "Good Deal").</param>
        /// <returns>True if the record was saved successfully; false otherwise.</returns>
        [OperationContract]
        bool SaveDeal(string url, string result);

        /// <summary>
        /// Retrieves all previously saved deal evaluation records.
        /// </summary>
        /// <returns>A list of strings, each representing one saved deal record.</returns>
        [OperationContract]
        List<string> GetDeals();
    }
}
