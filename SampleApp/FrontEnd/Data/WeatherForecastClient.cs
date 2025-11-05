namespace FrontEnd.Data;

public class WeatherForecastClient
{
    private HttpClient _httpClient;
    private ILogger<WeatherForecastClient> _logger;

    public WeatherForecastClient(HttpClient httpClient, ILogger<WeatherForecastClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<WeatherForecast[]> GetForecastAsync(DateTime? startDate)
    {
        try
        {
            var url = $"api/WeatherForecast?startDate={startDate:yyyy-MM-dd}";
            _logger.LogInformation("Calling weather API: {Url}", url);
            
            var result = await _httpClient.GetFromJsonAsync<WeatherForecast[]>(url);
            return result ?? [];
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to get weather forecast from API");
            throw new InvalidOperationException("無法取得天氣預報資料。請確認後端服務已啟動。", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while getting weather forecast");
            throw;
        }
    }
}
