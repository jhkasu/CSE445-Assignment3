using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace Assignment3
{
    /// <summary>
    /// CarDealAnalyzer is a RESTful WCF service that evaluates Craigslist car listings
    /// using the OpenAI ChatGPT API. Given extracted car details (price, year, mileage),
    /// the service constructs a prompt and sends it to gpt-3.5-turbo via HTTP POST.
    /// The response is parsed and returned as a JSON string containing a deal classification
    /// (Excellent Deal / Good Deal / Fair Deal / Bad Deal / Overpriced) and an estimated
    /// fair price range based on KBB methodology.
    /// </summary>
    public class CarDealAnalyzer : ICarDealAnalyzer
    {
        // OpenAI Chat Completions API endpoint.
        private const string OpenAiEndpoint = "https://api.openai.com/v1/chat/completions";

        // The GPT model to use. gpt-3.5-turbo is cost-effective for this kind of analysis.
        private const string Model = "gpt-3.5-turbo";

        /// <summary>
        /// Analyzes car listing details using the ChatGPT API and returns a deal evaluation.
        /// The API key is read from the OpenAIApiKey entry in Web.config AppSettings.
        /// If the API key is missing or empty, the service falls back to a rule-based evaluation.
        /// </summary>
        /// <param name="carDetails">
        /// A string describing the car listing (e.g., extracted text with price, year, mileage).
        /// </param>
        /// <returns>
        /// A JSON string with DealClassification, EstimatedFairPrice, and Reasoning fields.
        /// </returns>
        public string AnalyzeDeal(string carDetails)
        {
            // Reject empty input immediately.
            if (string.IsNullOrWhiteSpace(carDetails))
                return BuildErrorJson("No car details provided.");

            // Read the OpenAI API key from Web.config AppSettings.
            string apiKey = ConfigurationManager.AppSettings["OpenAIApiKey"];

            // If no API key is configured, use the rule-based fallback instead.
            if (string.IsNullOrWhiteSpace(apiKey))
                return FallbackAnalysis(carDetails);

            try
            {
                // Build the prompt that instructs ChatGPT to act as a KBB pricing expert.
                string prompt =
                    "You are a car pricing expert using Kelley Blue Book (KBB) methodology. " +
                    "Analyze the following Craigslist car listing details and evaluate the deal. " +
                    "Classify the deal as exactly one of: Excellent Deal, Good Deal, Fair Deal, Bad Deal, or Overpriced. " +
                    "Also estimate a fair market price range for the vehicle. " +
                    "Respond ONLY in valid JSON with these three fields: " +
                    "DealClassification (string), EstimatedFairPrice (string), Reasoning (string). " +
                    "Car listing details: " + carDetails;

                // Serialize the ChatGPT request body using JavaScriptSerializer.
                // The messages array contains a single user message with the prompt.
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string requestBody = serializer.Serialize(new Dictionary<string, object>
                {
                    { "model", Model },
                    { "temperature", 0.3 },   // Low temperature for consistent, factual answers
                    { "messages", new[] {
                        new Dictionary<string, string>
                        {
                            { "role", "user" },
                            { "content", prompt }
                        }
                    }}
                });

                // Create the HTTP POST request to the OpenAI endpoint.
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(OpenAiEndpoint);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Timeout = 30000; // 30-second timeout to prevent hanging requests

                // Attach the Bearer token for OpenAI authentication.
                request.Headers.Add("Authorization", "Bearer " + apiKey);

                // Write the JSON body to the request stream.
                byte[] bodyBytes = Encoding.UTF8.GetBytes(requestBody);
                request.ContentLength = bodyBytes.Length;
                using (Stream stream = request.GetRequestStream())
                    stream.Write(bodyBytes, 0, bodyBytes.Length);

                // Read the full response from OpenAI.
                string responseText;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                    responseText = reader.ReadToEnd();

                // Parse the OpenAI response to extract the assistant's message content.
                // Response structure: { "choices": [ { "message": { "content": "..." } } ] }
                var responseObj = serializer.Deserialize<Dictionary<string, object>>(responseText);
                var choices = responseObj["choices"] as ArrayList;
                var firstChoice = choices[0] as Dictionary<string, object>;
                var message = firstChoice["message"] as Dictionary<string, object>;
                string content = message["content"].ToString().Trim();

                // The content should already be valid JSON (as instructed in the prompt).
                return content;
            }
            catch (WebException webEx)
            {
                // Capture HTTP error details from the OpenAI response body if available.
                if (webEx.Response != null)
                {
                    using (StreamReader reader = new StreamReader(webEx.Response.GetResponseStream()))
                    {
                        string errorBody = reader.ReadToEnd();
                        return BuildErrorJson("OpenAI API error: " + errorBody);
                    }
                }
                return BuildErrorJson("Network error calling OpenAI: " + webEx.Message);
            }
            catch (Exception ex)
            {
                return BuildErrorJson("Unexpected error: " + ex.Message);
            }
        }

        /// <summary>
        /// Rule-based fallback used when no OpenAI API key is configured.
        /// Evaluates the deal based on keyword patterns in the input text.
        /// </summary>
        /// <param name="carDetails">The car listing details string.</param>
        /// <returns>A JSON string with a synthetic deal classification.</returns>
        private string FallbackAnalysis(string carDetails)
        {
            string lower = carDetails.ToLower();
            string classification;
            string priceRange;
            string reasoning;

            // Negative signals indicating a very bad deal.
            if (lower.Contains("salvage") || lower.Contains("flood") || lower.Contains("frame damage"))
            {
                classification = "Bad Deal";
                priceRange = "Below $5,000";
                reasoning = "Listing mentions salvage title, flood damage, or frame damage.";
            }
            // Signals of high mileage or accident history.
            else if (lower.Contains("high mileage") || lower.Contains("accident") || lower.Contains("damage"))
            {
                classification = "Bad Deal";
                priceRange = "Below $10,000";
                reasoning = "Listing mentions high mileage or accident/damage history.";
            }
            // Signals of a well-maintained, low-mileage vehicle.
            else if (lower.Contains("low mileage") || lower.Contains("one owner") || lower.Contains("excellent condition"))
            {
                classification = "Excellent Deal";
                priceRange = "$18,000 - $22,000";
                reasoning = "Listing indicates low mileage and excellent condition.";
            }
            // Default: no strong signals detected, assume average market value.
            else
            {
                classification = "Good Deal";
                priceRange = "$13,000 - $17,000";
                reasoning = "No significant red flags detected. Estimated based on average market conditions.";
            }

            // Serialize and return the result as a proper JSON string.
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            return serializer.Serialize(new Dictionary<string, string>
            {
                { "DealClassification", classification },
                { "EstimatedFairPrice", priceRange },
                { "Reasoning", reasoning + " (Fallback mode: no OpenAI API key configured.)" }
            });
        }

        /// <summary>
        /// Builds a simple JSON error response string.
        /// </summary>
        /// <param name="message">The error message to include.</param>
        /// <returns>A JSON string with a single "error" field.</returns>
        private string BuildErrorJson(string message)
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            return serializer.Serialize(new Dictionary<string, string> { { "error", message } });
        }
    }
}