<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TryIt.aspx.cs" Inherits="Assignment3.TryIt" ResponseEncoding="utf-8" ContentType="text/html" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Assignment 3 - TryIt Page | Craigslist Car Deal Analyzer</title>
    <style>
        /* ── General layout ─────────────────────────────────────────── */
        body {
            font-family: Arial, sans-serif;
            background: #f4f6f8;
            margin: 0;
            padding: 20px;
            color: #333;
        }
        h1 { color: #2c3e50; border-bottom: 2px solid #2c3e50; padding-bottom: 8px; }
        h2 { color: #2980b9; margin-top: 0; }

        /* ── Service card ─────────────────────────────────────────────── */
        .service-box {
            background: #fff;
            border: 1px solid #dce1e7;
            border-radius: 6px;
            padding: 22px 26px;
            margin-bottom: 30px;
            box-shadow: 0 1px 4px rgba(0,0,0,0.08);
        }
        .service-meta {
            background: #eaf2fb;
            border-left: 4px solid #2980b9;
            padding: 8px 14px;
            margin-bottom: 14px;
            font-size: 0.9em;
            border-radius: 0 4px 4px 0;
        }
        .service-meta code { background: #d6e9f8; padding: 1px 5px; border-radius: 3px; }

        /* ── Form elements ─────────────────────────────────────────────── */
        label { display: block; font-weight: bold; margin-bottom: 4px; margin-top: 10px; }
        input[type="text"], textarea {
            width: 96%;
            padding: 7px 10px;
            border: 1px solid #bdc3c7;
            border-radius: 4px;
            font-size: 0.95em;
        }
        textarea { height: 60px; resize: vertical; }
        input[type="submit"] {
            margin-top: 12px;
            background: #2980b9;
            color: #fff;
            border: none;
            padding: 9px 22px;
            border-radius: 4px;
            cursor: pointer;
            font-size: 0.95em;
        }
        input[type="submit"]:hover { background: #1f6391; }

        /* ── Output display ─────────────────────────────────────────────── */
        .output-label { font-weight: bold; margin-top: 14px; display: block; }
        .output-box {
            margin-top: 6px;
            background: #f0f4f8;
            border: 1px solid #bdc3c7;
            border-radius: 4px;
            padding: 10px 14px;
            min-height: 36px;
            font-family: Consolas, monospace;
            font-size: 0.88em;
            white-space: pre-wrap;
            word-break: break-all;
        }

        /* ── History list ─────────────────────────────────────────────── */
        .history-item {
            padding: 5px 0;
            border-bottom: 1px dotted #ccc;
            font-size: 0.87em;
        }
        .history-item:last-child { border-bottom: none; }
    </style>
</head>
<body>
<form id="form1" runat="server">

    <h1>Craigslist Car Deal Analyzer - TryIt Page</h1>
    <p>
        Developed by: <strong>Jooho Kim</strong> &nbsp;|&nbsp;
        CSE 445 Assignment 3 &nbsp;|&nbsp;
        Use the panels below to test each individual service.
    </p>

    <!-- ══════════════════════════════════════════════════════════════
         SERVICE 1: WebDownloading  (SOAP / WSDL – Required)
         ══════════════════════════════════════════════════════════════ -->
    <div class="service-box">
        <h2>Service 1: WebDownloading <small style="font-size:0.6em;color:#888;">(SOAP / WSDL)</small></h2>

        <!-- (A) Description -->
        <p>
            Downloads the raw HTML content of any web page (e.g., a Craigslist car listing)
            and returns it as a plain string for further processing.
        </p>

        <!-- (B) Service URL -->
        <div class="service-meta">
            <strong>Service URL:</strong>
            <code>http://localhost:[port]/WebDownloading.svc</code>
        </div>

        <!-- (C) Method signature -->
        <div class="service-meta">
            <strong>Operation:</strong>
            <code>string GetWebContent(string url)</code>
            &nbsp;- Input: <code>string url</code> &nbsp;|&nbsp; Returns: <code>string</code> (raw HTML)
        </div>

        <!-- (D) Input text box -->
        <label for="txtWebUrl">Enter a URL to download:</label>
        <asp:TextBox ID="txtWebUrl" runat="server" TextMode="SingleLine"
            placeholder="https://craigslist.org/..." Width="96%" />

        <!-- (E) Invoke button -->
        <asp:Button ID="btnWebDownload" runat="server" Text="Invoke GetWebContent"
            OnClick="btnWebDownload_Click" />

        <!-- (F) Output display -->
        <span class="output-label">Response (extracted text — auto-filled into Service 2 below):</span>
        <div class="output-box">
            <asp:Label ID="lblWebOutput" runat="server" Text="(output will appear here)" />
        </div>
    </div>


    <!-- ══════════════════════════════════════════════════════════════
         SERVICE 2: CarDealAnalyzer  (RESTful - Required)
         ══════════════════════════════════════════════════════════════ -->
    <div class="service-box">
        <h2>Service 2: CarDealAnalyzer <small style="font-size:0.6em;color:#888;">(RESTful)</small></h2>

        <!-- (A) Description -->
        <p>
            Analyzes car listing details using the OpenAI ChatGPT API (gpt-3.5-turbo) and
            evaluates whether the listing is a good deal based on Kelley Blue Book (KBB) methodology.
            Returns a JSON object with a deal classification and estimated fair price range.
        </p>

        <!-- (B) Service URL -->
        <div class="service-meta">
            <strong>Service URL:</strong>
            <code>http://localhost:[port]/CarDealAnalyzer.svc/Analyze?details={carDetails}</code>
        </div>

        <!-- (C) Method signature -->
        <div class="service-meta">
            <strong>Operation:</strong>
            <code>string AnalyzeDeal(string carDetails)</code>
            &nbsp;- Input: <code>string carDetails</code> &nbsp;|&nbsp;
            Returns: <code>string</code> (JSON with DealClassification, EstimatedFairPrice, Reasoning)
        </div>

        <!-- (D) Input text box — auto-filled by Service 1, but can be edited manually -->
        <label for="txtCarDetails">Car listing details (auto-filled from Service 1, or enter manually):</label>
        <asp:TextBox ID="txtCarDetails" runat="server" TextMode="MultiLine"
            placeholder="Click 'Invoke GetWebContent' in Service 1 first, or enter details manually here."
            Width="96%" Rows="3" />

        <!-- (E) Invoke button -->
        <asp:Button ID="btnAnalyze" runat="server" Text="Invoke AnalyzeDeal"
            OnClick="btnAnalyze_Click" />

        <!-- (F) Output display -->
        <span class="output-label">Response (JSON — result auto-filled into Service 3 below):</span>
        <div class="output-box">
            <asp:Label ID="lblAnalyzeOutput" runat="server" Text="(output will appear here)" />
        </div>
    </div>


    <!-- ══════════════════════════════════════════════════════════════
         SERVICE 3: DealHistory  (SOAP / WSDL - Elective)
         ══════════════════════════════════════════════════════════════ -->
    <div class="service-box">
        <h2>Service 3: DealHistory <small style="font-size:0.6em;color:#888;">(SOAP / WSDL - Elective)</small></h2>

        <!-- (A) Description -->
        <p>
            Manages persistent storage of past car deal evaluations using a JSON flat-file
            under App_Data (no database). Supports saving a new result and retrieving all
            past records. This is a stateful, challenging-level elective service.
        </p>

        <!-- (B) Service URL -->
        <div class="service-meta">
            <strong>Service URL:</strong>
            <code>http://localhost:[port]/DealHistory.svc</code>
        </div>

        <!-- ── SaveDeal operation ── -->
        <hr style="border:none;border-top:1px dashed #ccc;margin:16px 0;" />

        <!-- (C) SaveDeal method signature -->
        <div class="service-meta">
            <strong>Operation (Save):</strong>
            <code>bool SaveDeal(string url, string result)</code>
            &nbsp;- Inputs: <code>string url</code>, <code>string result</code>
            &nbsp;|&nbsp; Returns: <code>bool</code>
        </div>

        <!-- (D) SaveDeal inputs — auto-filled from Service 1 URL and Service 2 result -->
        <label for="txtSaveUrl">Listing URL (auto-filled from Service 1):</label>
        <asp:TextBox ID="txtSaveUrl" runat="server" TextMode="SingleLine"
            placeholder="Auto-filled after Service 1 and 2 are invoked." Width="96%" />

        <label for="txtSaveResult">Deal Result (auto-filled from Service 2):</label>
        <asp:TextBox ID="txtSaveResult" runat="server" TextMode="SingleLine"
            placeholder="Auto-filled after Service 2 is invoked." Width="96%" />

        <!-- (E) SaveDeal invoke button -->
        <asp:Button ID="btnSaveDeal" runat="server" Text="Invoke SaveDeal"
            OnClick="btnSaveDeal_Click" />

        <!-- (F) SaveDeal output -->
        <span class="output-label">Response (bool):</span>
        <div class="output-box">
            <asp:Label ID="lblSaveOutput" runat="server" Text="(output will appear here)" />
        </div>

        <!-- ── GetDeals operation ── -->
        <hr style="border:none;border-top:1px dashed #ccc;margin:20px 0 16px 0;" />

        <!-- (C) GetDeals method signature -->
        <div class="service-meta">
            <strong>Operation (Retrieve):</strong>
            <code>List&lt;string&gt; GetDeals()</code>
            &nbsp;- Input: <em>none</em> &nbsp;|&nbsp;
            Returns: <code>List&lt;string&gt;</code> (all saved records)
        </div>

        <!-- (E) GetDeals invoke button (no inputs needed) -->
        <asp:Button ID="btnGetDeals" runat="server" Text="Invoke GetDeals"
            OnClick="btnGetDeals_Click" style="margin-top:8px;" />

        <!-- (F) GetDeals output -->
        <span class="output-label">Response (List of records):</span>
        <div class="output-box" style="min-height:60px;">
            <asp:Repeater ID="rptDeals" runat="server">
                <ItemTemplate>
                    <div class="history-item"><%# Container.DataItem %></div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:Label ID="lblGetDealsOutput" runat="server" Text="" />
        </div>
    </div>

</form>
</body>
</html>
