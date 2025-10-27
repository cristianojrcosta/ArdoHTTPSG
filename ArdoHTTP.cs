using Ardo.ArdoHTTP.Structures;
using OutSystems.ExternalLibraries.SDK;
using System.Collections.Generic;
using System.Text;
using Tavis.UriTemplates;

namespace Ardo.ArdoHTTP
{
    public class ArdoHTTPonStereoids : IArdoHTTPonStereoids
    {
        private static readonly HttpClient client = new HttpClient();

        public string GetHeader(string Name, IEnumerable<HttpHeader> Headers)
        {
            foreach (var header in Headers)
            {
                if (header.Name == Name)
                    return header.Value;
            }
            return string.Empty;
        }

        public void HTTPGet(string URL, out string Status, out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers, out string Response,
            IEnumerable<HttpHeader>? Headers)
        {
            processRequest(HttpMethod.Get, URL, Headers, string.Empty, string.Empty, out Status, out Status_Code, out Response_Headers, out Response);
        }

        public void HTTPPost(string URL, string Data, string Content_Type,
            out string Status, out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers, out string Response,
            IEnumerable<HttpHeader>? Headers)
        {
            processRequest(HttpMethod.Post, URL, Headers, Data, Content_Type, out Status, out Status_Code, out Response_Headers, out Response);
        }

        public void HTTPPut(string URL, string Data, string Content_Type,
            out string Status, out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers, out string Response,
            IEnumerable<HttpHeader>? Headers)
        {
            processRequest(HttpMethod.Put, URL, Headers, Data, Content_Type, out Status, out Status_Code, out Response_Headers, out Response);
        }

        public void HTTPDelete(string URL, out string Status, out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers, out string Response,
            IEnumerable<HttpHeader>? Headers)
        {
            processRequest(HttpMethod.Delete, URL, Headers, string.Empty, string.Empty, out Status, out Status_Code, out Response_Headers, out Response);
        }

        public void HTTPPatch(string URL, string Data, string Content_Type,
            out string Status, out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers, out string Response,
            IEnumerable<HttpHeader>? Headers)
        {
            processRequest(HttpMethod.Patch, URL, Headers, Data, Content_Type, out Status, out Status_Code, out Response_Headers, out Response);
        }

        public string URLTemplate(string Template, IEnumerable<TemplateVar> Variables)
        {
            UriTemplate template = new(Template);
            foreach (TemplateVar myVar in Variables)
                template.SetParameter(myVar.Name, myVar.Value);

            return template.Resolve();
        }

        // --- Core Simplified Logic ---
        private void processRequest(
            HttpMethod method,
            string URL,
            IEnumerable<HttpHeader>? Headers,
            string data,
            string contentType,
            out string Status,
            out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers,
            out string ResponseContent)
        {
            string resolvedUrl = URL;

            // --- Always force http + 8087 if secure-gateway is in URL ---
            if (URL.Contains("secure-gateway", StringComparison.OrdinalIgnoreCase))
            {
                string? gateway = Environment.GetEnvironmentVariable("SECURE_GATEWAY") ?? string.Empty;

                // Clean up env var (strip schemes and trailing slashes)
                gateway = gateway.Replace("https://", "", StringComparison.OrdinalIgnoreCase)
                                 .Replace("http://", "", StringComparison.OrdinalIgnoreCase)
                                 .TrimEnd('/');

                if (!string.IsNullOrEmpty(gateway))
                    resolvedUrl = $"http://{gateway}:8087/{URL.TrimStart('/')}";
            }

            // --- Build the HTTP request ---
            HttpRequestMessage request = new()
            {
                RequestUri = new Uri(resolvedUrl),
                Method = method
            };

            if (method == HttpMethod.Post || method == HttpMethod.Put || method == HttpMethod.Patch)
            {
                request.Content = new StringContent(data ?? string.Empty, Encoding.UTF8, contentType ?? "text/plain");
            }

            if (Headers != null)
            {
                foreach (var header in Headers)
                {
                    switch (header.Name)
                    {
                        case "Content-Type":
                        case "Connection":
                        case "Transfer-Encoding":
                        case "Host":
                        case "Date":
                        case "Content-Length":
                        case "Timeout":
                        case "NoPreAuth":
                        case "NoAutoCompression":
                            break;
                        default:
                            request.Headers.Add(header.Name, header.Value);
                            break;
                    }
                }
            }

            using HttpResponseMessage response = client.Send(request);
            using var reader = new StreamReader(response.Content.ReadAsStream());

            ResponseContent = reader.ReadToEnd();
            Status_Code = (int)response.StatusCode;
            Status = response.ReasonPhrase ?? "Unknown";

            var allHeaders = response.Headers.Concat(response.Content.Headers);
            Response_Headers = allHeaders
                .Select(h => new HttpHeader(h.Key, h.Value.First()))
                .ToList();
        }
    }
}
