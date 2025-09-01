using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace WeatherAPIApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddHttpClient();
            builder.Services.AddControllers();

            var app = builder.Build();

            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.MapControllers();

            app.Run();
        }
    }

    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "";

        public WeatherController(IConfiguration config, HttpClient httpClient)
        {
            _apiKey = config["WeatherAPI:Key"];
            _httpClient = httpClient;
        }

        [HttpGet]
        public async Task<IActionResult> GetWeather([FromQuery] string city)
        {
            if (string.IsNullOrEmpty(city))
                return BadRequest($"{city} не найден.");

            string url = $"https://api.weatherapi.com/v1/current.json?key={_apiKey}&q={city}&aqi=no";

            try
            {
                var responce = await _httpClient.GetAsync(url);

                if (!responce.IsSuccessStatusCode)
                    return StatusCode((int)responce.StatusCode, "Ошибка полученния данных.");

                var content = await responce.Content.ReadAsStringAsync();

                using var jsonDoc = JsonDocument.Parse(content);
                return Ok(jsonDoc.RootElement.Clone());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка сервера: {ex.Message}.");
            }
        }
    }
}
