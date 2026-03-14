using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Assignment3
{
    /// <summary>
    /// Code-behind for TryIt.aspx.
    /// Each button handler directly instantiates the corresponding service class
    /// and calls its method, then displays the result in the page's output label.
    /// This approach tests the service logic (unit-test style) without requiring
    /// a separate HTTP round-trip, consistent with the assignment's TryIt concept.
    /// </summary>
    public partial class TryIt : Page
    {
        // ── Page lifecycle ───────────────────────────────────────────────────

        protected void Page_Load(object sender, EventArgs e)
        {
            // No initialization needed on load; all logic is event-driven.
        }

        // ── WebDownloading service handlers ──────────────────────────────────

        /// <summary>
        /// Handles the "Invoke GetWebContent" button click.
        /// Creates a WebDownloading service instance and calls GetWebContent
        /// with the URL entered by the user, then displays the result.
        /// </summary>
        protected void btnWebDownload_Click(object sender, EventArgs e)
        {
            string url = txtWebUrl.Text.Trim();

            // Validate that the user entered a URL before invoking.
            if (string.IsNullOrEmpty(url))
            {
                lblWebOutput.Text = "Error: Please enter a URL.";
                return;
            }

            // Instantiate the service directly (same project, no proxy needed for TryIt).
            WebDownloading svc = new WebDownloading();
            string result = svc.GetWebContent(url);

            // Truncate very long HTML responses for display (show first 2000 characters).
            const int MaxDisplayLength = 2000;
            if (result.Length > MaxDisplayLength)
                result = result.Substring(0, MaxDisplayLength) + "\n\n... [truncated – full length: " + result.Length + " chars]";

            // HTML-encode the output to prevent XSS and preserve formatting.
            lblWebOutput.Text = Server.HtmlEncode(result);
        }

        // ── CarDealAnalyzer service handlers ─────────────────────────────────

        /// <summary>
        /// Handles the "Invoke AnalyzeDeal" button click.
        /// Creates a CarDealAnalyzer service instance and calls AnalyzeDeal
        /// with the car details entered by the user, then displays the JSON result.
        /// </summary>
        protected void btnAnalyze_Click(object sender, EventArgs e)
        {
            string carDetails = txtCarDetails.Text.Trim();

            // Validate that the user entered car details.
            if (string.IsNullOrEmpty(carDetails))
            {
                lblAnalyzeOutput.Text = "Error: Please enter car details.";
                return;
            }

            // Instantiate the service and call the analysis method.
            CarDealAnalyzer svc = new CarDealAnalyzer();
            string result = svc.AnalyzeDeal(carDetails);

            // Display the raw JSON response.
            lblAnalyzeOutput.Text = Server.HtmlEncode(result);
        }

        // ── DealHistory service handlers ──────────────────────────────────────

        /// <summary>
        /// Handles the "Invoke SaveDeal" button click.
        /// Calls DealHistory.SaveDeal with the URL and result entered by the user.
        /// Displays true or false depending on whether the save succeeded.
        /// </summary>
        protected void btnSaveDeal_Click(object sender, EventArgs e)
        {
            string url = txtSaveUrl.Text.Trim();
            string result = txtSaveResult.Text.Trim();

            // Validate both fields are present.
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(result))
            {
                lblSaveOutput.Text = "Error: Please enter both a URL and a result before saving.";
                return;
            }

            // Instantiate and invoke the elective service.
            DealHistory svc = new DealHistory();
            bool success = svc.SaveDeal(url, result);

            // Display the boolean return value with a brief explanation.
            lblSaveOutput.Text = success
                ? "True — Deal record saved successfully."
                : "False — Save failed (check App_Data folder permissions).";
        }

        /// <summary>
        /// Handles the "Invoke GetDeals" button click.
        /// Calls DealHistory.GetDeals and binds the returned list to the Repeater
        /// for display. Shows a message if no records exist yet.
        /// </summary>
        protected void btnGetDeals_Click(object sender, EventArgs e)
        {
            // Instantiate and invoke the elective service.
            DealHistory svc = new DealHistory();
            List<string> deals = svc.GetDeals();

            // Bind the result list to the Repeater control for rendering.
            rptDeals.DataSource = deals;
            rptDeals.DataBind();

            // Clear the fallback label since the Repeater handles all output.
            lblGetDealsOutput.Text = string.Empty;
        }
    }
}
