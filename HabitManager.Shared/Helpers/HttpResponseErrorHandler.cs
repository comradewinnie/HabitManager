using System.Text.Json;

namespace HabitManager.Shared.Helpers;

public static class HttpResponseErrorHelper  // saģenerēja MI
{
    private sealed class ProblemDetailsResponse
    {
        public string? Detail { get; set; }
        public string? Title { get; set; }
        public int? Status { get; set; }
    }

    public static async Task<string?> ReadErrorMessageAsync(HttpResponseMessage response, bool includeStatusFallback = true)
    {
        string raw = await response.Content.ReadAsStringAsync();
        string? message = null;

        if (!string.IsNullOrWhiteSpace(raw))  // ja serveris atgrieza ne tukšumu
        {
            try  // ja serveris atgrieza JSON
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var problem = JsonSerializer.Deserialize<ProblemDetailsResponse>(raw, options);

                if (!string.IsNullOrWhiteSpace(problem?.Detail)) // ja ir detail
                    message = problem.Detail;
                else if (!string.IsNullOrWhiteSpace(problem?.Title))  // ja nav detail, bet ir title
                    message = problem.Title;
            }
            catch (JsonException)  // ja serveris atgrieza ne JSON
            {
                // ejam pie varianta lejā — saglabājam sākotnējo tekstu no servera
            }
            message ??= raw.Trim('"');
        }

        if (!string.IsNullOrWhiteSpace(message))  // ja augšā sanāca dabūt kādu tekstu
            return message;

        return includeStatusFallback  // ja serveris atgrieza tukšumu
            ? $"Request failed with status code {(int)response.StatusCode}."  // rezerves variants ar statusa kodu
            : null;  // nerādīsim kļūdu vispār
    }
}