using System.Collections.Generic;
using System.Text;

namespace Project.Server
{
    public class HttpResponse
    {
        public int StatusCode { get; set; }
        public string StatusMsg { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public string Body { get; set; }

        public HttpResponse(int statusCode, string body)
        {
            StatusCode = statusCode;
            StatusMsg = GetStatusMessage(statusCode);
            Headers = new Dictionary<string, string>();
            Body = body;
        }
        private string GetStatusMessage(int statusCode)
        {
            return statusCode switch
            {
                200 => "OK",
                400 => "Bad Request",
                404 => "Not Found",
                500 => "Internal Server Error",
                _ => "Unkown Status"
            };
        }
        public override string ToString()
        {
            var response = new StringBuilder();
            response.AppendLine($"HTTP/1.1 {StatusCode} {StatusMsg}");
            foreach (var header in Headers){
                response.AppendLine($"{header.Key}: {header.Value}");
            }
            response.AppendLine();
            response.AppendLine(Body);
            return response.ToString();

        }
    }
}