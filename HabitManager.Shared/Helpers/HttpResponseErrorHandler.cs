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

    public static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
    {
        string raw = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(raw))  // ja serveris atgrieza tukšumu
            return $"Request failed with status code {(int)response.StatusCode}.";

        try  // ja serveris atgrieza JSON
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var problem = JsonSerializer.Deserialize<ProblemDetailsResponse>(raw, options);

            if (!string.IsNullOrWhiteSpace(problem?.Detail)) // ja ir detail
                return problem.Detail;

            if (!string.IsNullOrWhiteSpace(problem?.Title))  // ja nav detail, bet ir title
                return problem.Title;
        }
        catch (JsonException)  // ja serveris atgrieza ne JSON un ne tukšumu
        {
            // ejam pie rezerves varianta — atgriežam sākotnējo tekstu no servera
        }
        return raw.Trim('"');
    }
}