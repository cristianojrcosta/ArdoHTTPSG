using Ardo.ArdoHTTP.Structures;
using OutSystems.ExternalLibraries.SDK;

namespace Ardo.ArdoHTTP
{
    /// <summary>
    /// Version 3.0
    /// HTTP client with forced secure-gateway redirection through http://<SECURE_GATEWAY>:8087.
    /// </summary>
    [OSInterface(
        Description = "Version 3.0\r\nPerforms HTTP requests through a fixed secure-gateway tunnel using http://<SECURE_GATEWAY>:8087.",
        IconResourceName = "ArdoHTTP.resources.logo.png",
        Name = "ArdoHTTPonStereoids")]
    public interface IArdoHTTPonStereoids
    {
        [OSAction(Description = "Gets a given header by name from a list of headers.", ReturnName = "Value")]
        string GetHeader(string Name, IEnumerable<HttpHeader> Headers);

        [OSAction(Description = "Perform an HTTP GET request.", ReturnName = "HTTPResponse")]
        void HTTPGet(
            string URL,
            out string Status,
            out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers,
            out string Response,
            IEnumerable<HttpHeader>? Headers = null);

        [OSAction(Description = "Perform an HTTP POST request.", ReturnName = "HTTPResponse")]
        void HTTPPost(
            string URL,
            string Data,
            string Content_Type,
            out string Status,
            out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers,
            out string Response,
            IEnumerable<HttpHeader>? Headers = null);

        [OSAction(Description = "Perform an HTTP PUT request.", ReturnName = "HTTPResponse")]
        void HTTPPut(
            string URL,
            string Data,
            string Content_Type,
            out string Status,
            out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers,
            out string Response,
            IEnumerable<HttpHeader>? Headers = null);

        [OSAction(Description = "Perform an HTTP DELETE request.", ReturnName = "HTTPResponse")]
        void HTTPDelete(
            string URL,
            out string Status,
            out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers,
            out string Response,
            IEnumerable<HttpHeader>? Headers = null);

        [OSAction(Description = "Perform an HTTP PATCH request.", ReturnName = "HTTPResponse")]
        void HTTPPatch(
            string URL,
            string Data,
            string Content_Type,
            out string Status,
            out int Status_Code,
            out IEnumerable<HttpHeader> Response_Headers,
            out string Response,
            IEnumerable<HttpHeader>? Headers = null);

        [OSAction(Description = "Implements RFC 6570 templating for URLs.", ReturnName = "URL")]
        string URLTemplate(string Template, IEnumerable<TemplateVar> Variables);
    }
}
