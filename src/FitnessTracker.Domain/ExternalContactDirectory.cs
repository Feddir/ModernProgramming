using System.Net.Http.Json;

namespace FitnessTracker.Domain
{
    public class ExternalContactDirectory(HttpClient httpClient)
    {
        public async Task<ExternalUser?> GetUserAsync(int id, CancellationToken token)
        {
            try
            {
                return await httpClient.GetFromJsonAsync<ExternalUser>($"users/{id}", token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Запит для id={id} скасовано або вийшов час очікування.");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка завантаження користувача id={id}: {ex.Message}");
                return null;
            }
        }
    }
}