using System;
using System.Collections.Generic;
using System.IO;
using System.ServiceModel;
using System.Web.Hosting;
using System.Web.Script.Serialization;

namespace Assignment3
{
    /// <summary>
    /// DealHistory is a SOAP (WSDL) WCF service that manages persistent storage
    /// of car deal evaluation history. Records are stored as JSON entries in a
    /// flat text file under App_Data (no database used, per assignment requirements).
    /// This is classified as a Challenging elective service because it maintains
    /// application state across requests using file I/O.
    /// </summary>
    public class DealHistory : IDealHistory
    {
        // Path to the JSON history file inside the web application's App_Data folder.
        // HostingEnvironment.MapPath resolves the virtual path to a physical disk path.
        private static readonly string FilePath =
            HostingEnvironment.MapPath("~/App_Data/DealHistory.json");

        // Lock object used to prevent race conditions when multiple requests
        // attempt to read or write the history file simultaneously.
        private static readonly object FileLock = new object();

        /// <summary>
        /// Saves a single car deal evaluation record to the history file.
        /// Each record is stored as a JSON object on its own line (JSON Lines format).
        /// </summary>
        /// <param name="url">The Craigslist listing URL that was analyzed.</param>
        /// <param name="result">The deal classification result returned by CarDealAnalyzer.</param>
        /// <returns>True if the record was written successfully; false if an error occurred.</returns>
        public bool SaveDeal(string url, string result)
        {
            // Reject empty input to avoid storing meaningless records.
            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(result))
                return false;

            try
            {
                // Ensure the App_Data directory exists before writing.
                string directory = Path.GetDirectoryName(FilePath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                // Build a structured record as a JSON object.
                // Escape the input strings to prevent broken JSON if they contain quotes.
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string escapedUrl = EscapeJson(url);
                string escapedResult = EscapeJson(result);

                string jsonRecord = string.Format(
                    "{{\"Timestamp\":\"{0}\",\"URL\":\"{1}\",\"Result\":\"{2}\"}}",
                    timestamp, escapedUrl, escapedResult);

                // Use a lock to ensure only one thread writes at a time.
                lock (FileLock)
                {
                    // AppendAllText creates the file if it does not exist,
                    // then appends the new record followed by a newline.
                    File.AppendAllText(FilePath, jsonRecord + Environment.NewLine);
                }

                return true;
            }
            catch (Exception)
            {
                // Return false on any I/O error (permission denied, disk full, etc.).
                return false;
            }
        }

        /// <summary>
        /// Retrieves all previously saved car deal evaluation records from the history file.
        /// Each element in the returned list corresponds to one saved record.
        /// </summary>
        /// <returns>
        /// A list of human-readable strings describing each past evaluation.
        /// Returns a single-element list with an informational message if no records exist.
        /// </returns>
        public List<string> GetDeals()
        {
            List<string> results = new List<string>();

            try
            {
                // Return a friendly message if no history file has been created yet.
                if (!File.Exists(FilePath))
                {
                    results.Add("No deal history found. Save a deal first.");
                    return results;
                }

                string[] lines;

                // Use a lock so we don't read while another thread is writing.
                lock (FileLock)
                {
                    lines = File.ReadAllLines(FilePath);
                }

                // Parse each JSON line back into a readable summary string.
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                int count = 0;

                foreach (string line in lines)
                {
                    // Skip blank lines that may appear at the end of the file.
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    try
                    {
                        // Deserialize the JSON object into a dictionary for easy field access.
                        var record = serializer.Deserialize<Dictionary<string, string>>(line);

                        string timestamp = record.ContainsKey("Timestamp") ? record["Timestamp"] : "Unknown";
                        string url = record.ContainsKey("URL") ? record["URL"] : "Unknown";
                        string result = record.ContainsKey("Result") ? record["Result"] : "Unknown";

                        // Format the record as a single readable line for display.
                        count++;
                        results.Add(string.Format("[{0}] #{1} | Time: {2} | URL: {3} | Result: {4}",
                            count, count, timestamp, url, result));
                    }
                    catch (Exception)
                    {
                        // If a line is malformed JSON, include it as-is so data is not silently lost.
                        results.Add("(Unreadable record): " + line);
                    }
                }

                // If the file existed but contained no valid records, say so.
                if (results.Count == 0)
                    results.Add("History file exists but contains no valid records.");
            }
            catch (Exception ex)
            {
                results.Add("Error reading deal history: " + ex.Message);
            }

            return results;
        }

        /// <summary>
        /// Escapes special characters in a string so it can be safely embedded
        /// inside a JSON string value without breaking the JSON structure.
        /// </summary>
        /// <param name="text">The raw input text to escape.</param>
        /// <returns>The escaped string safe for JSON embedding.</returns>
        private string EscapeJson(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            return text
                .Replace("\\", "\\\\")   // Backslash must be escaped first
                .Replace("\"", "\\\"")   // Double quotes
                .Replace("\r", "\\r")    // Carriage return
                .Replace("\n", "\\n")    // Newline
                .Replace("\t", "\\t");   // Tab
        }
    }
}
