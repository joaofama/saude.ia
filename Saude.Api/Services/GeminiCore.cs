using System.Text.Json;

namespace Saude.Api.Services
{
    public static class GeminiCore
    {
        public static async Task<string> ProcessarPromptAsync(HttpClient httpClient, string apiKey, string prompt)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash-lite:generateContent?key={apiKey}";            
            var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };

            int maxTentativas = 3;
            int delayMilisegundos = 2000;

            for (int tentativa = 1; tentativa <= maxTentativas; tentativa++)
            {
                try
                {
                    // 1. Criamos o "Cronômetro" de exatos 20 segundos, dando tempo para textos longos!
                    using var timeoutToken = new CancellationTokenSource(TimeSpan.FromSeconds(20));                    

                    // 2. Passamos o token para a chamada HTTP. Se der 5s, o C# corta a conexão na força.
                    var response = await httpClient.PostAsJsonAsync(url, requestBody, timeoutToken.Token);
                    var jsonResult = await response.Content.ReadAsStringAsync(timeoutToken.Token);

                    if (response.IsSuccessStatusCode)
                    {
                        using var doc = JsonDocument.Parse(jsonResult);
                        var root = doc.RootElement;

                        if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
                            throw new Exception($"Google respondeu, mas bloqueou o texto. JSON: {jsonResult}");

                        return candidates[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? "";
                    }

                    // Verifica se foi erro de cota ou sobrecarga
                    if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable ||
                        response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        if (tentativa == maxTentativas)
                            throw new Exception($"Falha após {maxTentativas} tentativas. Status: {response.StatusCode}. Detalhe: {jsonResult}");

                        await Task.Delay(delayMilisegundos * tentativa);
                        continue;
                    }

                    throw new Exception($"Google API falhou com status {response.StatusCode}. Detalhe: {jsonResult}");
                }
                catch (TaskCanceledException)
                {
                    // 3. Esta exceção é capturada SE E SOMENTE SE o tempo passar de 5 segundos
                    if (tentativa == maxTentativas)
                    {
                        // Aqui você decide: lança a exceção final para quebrar a API...
                        throw new TimeoutException($"A requisição para o Google demorou mais de 5 segundos e foi cancelada (Tentativa {tentativa}/{maxTentativas}).");
                    }

                    // ... ou espera um pouco e tenta de novo.
                    await Task.Delay(delayMilisegundos * tentativa);
                }
            }

            return "";
        }
    }
}