using HabitManager.Models;
using HabitManager.Shared.Exceptions;
using HabitManager.Shared.Helpers;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Net.Sockets;

namespace HabitManager.Shared.Services
{
    public class HabitApiService : IHabitProvider  // adaptēts pēc "UzdevumuParvaldnieks" piemēra
    {
        private readonly HttpClient _http;

        public HabitApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task CreateHabitAsync(CreateHabitDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/habits", dto);

                if (!response.IsSuccessStatusCode)  // ja nebija izveidots
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        var detail = await HttpResponseErrorHelper.ReadErrorMessageAsync(response, includeStatusFallback: false);
                        throw new UnauthorizedApiException(detail);
                    }

                    var errorMsg = await HttpResponseErrorHelper.ReadErrorMessageAsync(response);
                    throw new InvalidOperationException(errorMsg);
                }
            }
            catch (HttpRequestException ex)  // ja problēmas ar tīklu
            {
                Debug.WriteLine($"CreateHabitAsync error: {ex.Message}");

                if (ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })  // MI ieteica šo, lai tīmekļa vietnē kļūdas teksts būtu korekts
                    throw new InvalidOperationException("Server unavailable. Please try later.");

                throw new InvalidOperationException("Network error. Please check your internet connection.");
            }
            catch (TaskCanceledException ex)  // ja serveris neatbild
            {
                Debug.WriteLine($"CreateHabitAsync error: {ex.Message}");
                throw new InvalidOperationException("Server unavailable. Please try later.");
            }
        }

        public async Task DeleteHabitAsync(Guid id)
        {
            try
            {
                var response = await _http.DeleteAsync($"api/habits/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        var detail = await HttpResponseErrorHelper.ReadErrorMessageAsync(response, includeStatusFallback: false);
                        throw new UnauthorizedApiException(detail);
                    }

                    var errorMsg = await HttpResponseErrorHelper.ReadErrorMessageAsync(response);
                    throw new InvalidOperationException(errorMsg);
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"DeleteHabitAsync error: {ex.Message}");

                if (ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
                    throw new InvalidOperationException("Server unavailable. Please try later.");

                throw new InvalidOperationException("Network error. Please check your internet connection.");
            }
            catch (TaskCanceledException ex)
            {
                Debug.WriteLine($"DeleteHabitAsync error: {ex.Message}");
                throw new InvalidOperationException("Server unavailable. Please try later.");
            }
        }

        public async Task<HabitDto> GetHabitAsync(Guid id)
        {
            try
            {
                var response = await _http.GetAsync($"api/habits/{id}");

                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadFromJsonAsync<HabitDto>();

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    var detail = await HttpResponseErrorHelper.ReadErrorMessageAsync(response, includeStatusFallback: false);
                    throw new UnauthorizedApiException(detail);
                }

                var errorMsg = await HttpResponseErrorHelper.ReadErrorMessageAsync(response);
                throw new InvalidOperationException(errorMsg);
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"GetHabitAsync error: {ex.Message}");

                if (ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
                    throw new InvalidOperationException("Server unavailable. Please try later.");

                throw new InvalidOperationException("Network error. Please check your internet connection.");
            }
            catch (TaskCanceledException ex)
            {
                Debug.WriteLine($"GetHabitAsync error: {ex.Message}");
                throw new InvalidOperationException("Server unavailable. Please try later.");
            }
        }

        public async Task<IReadOnlyList<CompletionRecordDto>> GetHabitCompletionHistoryAsync(Guid id)
        {
            try
            {
                var response = await _http.GetAsync($"api/habits/{id}/completion-history");

                if (response.IsSuccessStatusCode)  // ja saņēmām
                {
                    var history = await response.Content.ReadFromJsonAsync<List<CompletionRecordDto>>()
                              ?? new List<CompletionRecordDto>();

                    return history;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    var detail = await HttpResponseErrorHelper.ReadErrorMessageAsync(response, includeStatusFallback: false);
                    throw new UnauthorizedApiException(detail);
                }

                var errorMsg = await HttpResponseErrorHelper.ReadErrorMessageAsync(response);  // ja nesaņēmām
                throw new InvalidOperationException(errorMsg);
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"GetHabitCompletionHistoryAsync error: {ex.Message}");

                if (ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
                    throw new InvalidOperationException("Server unavailable. Please try later.");

                throw new InvalidOperationException("Network error. Please check your internet connection.");
            }
            catch (TaskCanceledException ex)
            {
                Debug.WriteLine($"GetHabitCompletionHistoryAsync error: {ex.Message}");
                throw new InvalidOperationException("Server unavailable. Please try later.");
            }
        }

        public async Task<IEnumerable<HabitDto>> GetUserHabitsAsync()
        {
            try
            {
                var response = await _http.GetAsync($"api/habits");

                if (response.IsSuccessStatusCode)
                {
                    var habits = await response.Content.ReadFromJsonAsync<List<HabitDto>>()
                             ?? new List<HabitDto>();

                    return habits;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    var detail = await HttpResponseErrorHelper.ReadErrorMessageAsync(response, includeStatusFallback: false);
                    throw new UnauthorizedApiException(detail);
                }

                var errorMsg = await HttpResponseErrorHelper.ReadErrorMessageAsync(response);
                throw new InvalidOperationException(errorMsg);
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"GetUserHabitsAsync error: {ex.Message}");

                if (ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
                    throw new InvalidOperationException("Server unavailable. Please try later.");

                throw new InvalidOperationException("Network error. Please check your internet connection.");
            }
            catch (TaskCanceledException ex)
            {
                Debug.WriteLine($"GetUserHabitsAsync error: {ex.Message}");
                throw new InvalidOperationException("Server unavailable. Please try later.");
            }
        }

        public async Task MarkAsCompleteAsync(MarkHabitAsCompleteDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync($"api/habits/{dto.HabitId}/complete", dto);

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        var detail = await HttpResponseErrorHelper.ReadErrorMessageAsync(response, includeStatusFallback: false);
                        throw new UnauthorizedApiException(detail);
                    }

                    var errorMsg = await HttpResponseErrorHelper.ReadErrorMessageAsync(response);
                    throw new InvalidOperationException(errorMsg);
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"MarkAsCompleteAsync error: {ex.Message}");

                if (ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
                    throw new InvalidOperationException("Server unavailable. Please try later.");

                throw new InvalidOperationException("Network error. Please check your internet connection.");
            }
            catch (TaskCanceledException ex)
            {
                Debug.WriteLine($"MarkAsCompleteAsync error: {ex.Message}");
                throw new InvalidOperationException("Server unavailable. Please try later.");
            }
        }

        public async Task ToggleHabitStatusAsync(Guid id)
        {
            try
            {
                var response = await _http.PutAsync($"api/habits/{id}/toggle-status", null);  // null, tāpēc ka nepadodam nekādus objektus

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        var detail = await HttpResponseErrorHelper.ReadErrorMessageAsync(response, includeStatusFallback: false);
                        throw new UnauthorizedApiException(detail);
                    }

                    var errorMsg = await HttpResponseErrorHelper.ReadErrorMessageAsync(response);
                    throw new InvalidOperationException(errorMsg);
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"ToggleHabitStatusAsync error: {ex.Message}");

                if (ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
                    throw new InvalidOperationException("Server unavailable. Please try later.");

                throw new InvalidOperationException("Network error. Please check your internet connection.");
            }
            catch (TaskCanceledException ex)
            {
                Debug.WriteLine($"ToggleHabitStatusAsync error: {ex.Message}");
                throw new InvalidOperationException("Server unavailable. Please try later.");
            }
        }

        public async Task UpdateHabitAsync(Guid id, UpdateHabitDto dto)
        {
            try
            {
                var response = await _http.PutAsJsonAsync($"api/habits/{id}", dto);

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        var detail = await HttpResponseErrorHelper.ReadErrorMessageAsync(response, includeStatusFallback: false);
                        throw new UnauthorizedApiException(detail);
                    }

                    var errorMsg = await HttpResponseErrorHelper.ReadErrorMessageAsync(response);
                    throw new InvalidOperationException(errorMsg);
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"UpdateHabitAsync error: {ex.Message}");

                if (ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
                    throw new InvalidOperationException("Server unavailable. Please try later.");

                throw new InvalidOperationException("Network error. Please check your internet connection.");
            }
            catch (TaskCanceledException ex)
            {
                Debug.WriteLine($"UpdateHabitAsync error: {ex.Message}");
                throw new InvalidOperationException("Server unavailable. Please try later.");
            }
        }
    }
}