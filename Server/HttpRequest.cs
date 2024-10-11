using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Policy;
using System.Text;

namespace Project.Server
{
    public class HttpRequest
    {
        public string Method { get; set; }
        public string Path { get; set; }
        public string HttpVersion { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public string Body { get; set; }

        public HttpRequest(string rawRequest)
        {
            Headers = new Dictionary<string, string>();
            ParseRequest(rawRequest);
            Console.WriteLine($"Method: {Method}, Path: {Path}, Version: {HttpVersion}");

        }
        private void ParseRequest(string rawRequest)
        {
            var reader = new StringReader(rawRequest);
            var requestLine = reader.ReadLine();
            if (requestLine != null)
            {
                var tokens = requestLine.Split(' ');
                if (tokens.Length >= 3)
                {
                    Method = tokens[0];
                    Path = tokens[1];
                    HttpVersion = tokens[2];
                }
                string line;
                while (!string.IsNullOrWhiteSpace(line = reader.ReadLine()))
                {
                    var headerParts = line.Split(": ");
                    if (headerParts.Length == 2)
                    {
                        Headers[headerParts[0]] = headerParts[1];
                    }
                }
                Body = reader.ReadToEnd();
            }
        }
    }


}