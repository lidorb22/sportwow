using System.Text.Json;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public record AiPick(int Id, string Reason);
    public record AiResult(string Intent, string Message, List<AiPick> Products);

    public class GeminiService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public GeminiService(HttpClient http, IConfiguration config) { _http = http; _config = config; }

        private const string Rules = """
            You are the shopping assistant of the SportWow sports store.
            Use ONLY the CATALOG below. Never invent products, prices, stock or specifications.
            If a specification is missing, say that it is not available.
            intent: "recommend" (search or recommendation), "compare" (two products) or "answer".
            recommend: at most 3 products with stock > 0 that really match the category, budget and features.
            If nothing matches, return an empty products list.
            compare: return exactly the two product ids.
            Keep the message short and answer in the customer's language.
            You cannot change prices, stock, carts, orders or payments.
            """;

        public async Task<AiResult> AskAsync(string question, List<Product> catalog)
        {
            string? key = _config["Gemini:ApiKey"];
            if (string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("Gemini key is missing.");

            var items = catalog.Select(p => new
            {
                id = p.Id,
                name = p.Name,
                category = p.Category!.Name,
                price = Math.Round(p.CurrentPrice, 2),
                stock = p.Stock,
                description = p.Description,
                specs = p.Specifications
            });

            var text = new { type = "STRING" };
            var body = new
            {
                systemInstruction = new { parts = new[] { new { text = Rules + "\nCATALOG:\n" + JsonSerializer.Serialize(items) } } },
                contents = new[] { new { role = "user", parts = new[] { new { text = question } } } },
                generationConfig = new
                {
                    thinkingConfig = new { thinkingLevel = "low" },
                    responseMimeType = "application/json",
                    responseSchema = new
                    {
                        type = "OBJECT",
                        properties = new
                        {
                            intent = new { type = "STRING", @enum = new[] { "recommend", "compare", "answer" } },
                            message = text,
                            products = new
                            {
                                type = "ARRAY",
                                items = new
                                {
                                    type = "OBJECT",
                                    properties = new { id = new { type = "INTEGER" }, reason = text },
                                    required = new[] { "id", "reason" }
                                }
                            }
                        },
                        required = new[] { "intent", "message", "products" }
                    }
                }
            };

            HttpResponseMessage? response = null;
            var models = new[] { _config["Gemini:Model"], _config["Gemini:FallbackModel"] };

            foreach (var model in models.Where(m => !string.IsNullOrEmpty(m)))
            {
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";
                using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(body) };
                request.Headers.Add("x-goog-api-key", key);   // המפתח נשאר בשרת

                response = await _http.SendAsync(request);
                if ((int)response.StatusCode != 503) break;   // רק כשעמוס מנסים את הבא
            }

            if (response == null || !response.IsSuccessStatusCode)
            {
                string details = response == null ? "no model configured" : await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Gemini returned {(int?)response?.StatusCode}: {details}");
            }

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var parts = json.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts");
            string answer = string.Concat(parts.EnumerateArray()
                .Where(p => p.TryGetProperty("text", out _) && !p.TryGetProperty("thought", out _))
                .Select(p => p.GetProperty("text").GetString()));

            return JsonSerializer.Deserialize<AiResult>(answer, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        }
    }
}