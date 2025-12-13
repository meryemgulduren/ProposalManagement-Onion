using SO.Application.Abstractions.Services;
using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SO.Infrastructure.Services
{
    public class CurrencyExchangeService : ICurrencyExchangeService
    {
        private readonly HttpClient _httpClient;
        private CurrencyRates? _cachedRates;
        private DateTime _cacheExpiration;

        public CurrencyExchangeService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CurrencyRates> GetCurrentRatesAsync()
        {
            // Cache için 1 saat geçerlilik
            if (_cachedRates != null && DateTime.Now < _cacheExpiration)
            {
                return _cachedRates;
            }

            try
            {
                // TCMB XML API'sini çağır
                var response = await _httpClient.GetStringAsync("https://www.tcmb.gov.tr/kurlar/today.xml");
                var xml = XDocument.Parse(response);

                var rates = new CurrencyRates
                {
                    UpdatedAt = DateTime.Now
                };

                // USD kurunu bul
                var usdElement = xml.Descendants("Currency")
                    .FirstOrDefault(c => c.Attribute("CurrencyCode")?.Value == "USD");
                if (usdElement != null)
                {
                    var forexSelling = usdElement.Element("ForexSelling")?.Value;
                    if (decimal.TryParse(forexSelling, NumberStyles.Any, CultureInfo.InvariantCulture, out var usdRate))
                    {
                        rates.UsdToTry = usdRate;
                    }
                }

                // EUR kurunu bul
                var eurElement = xml.Descendants("Currency")
                    .FirstOrDefault(c => c.Attribute("CurrencyCode")?.Value == "EUR");
                if (eurElement != null)
                {
                    var forexSelling = eurElement.Element("ForexSelling")?.Value;
                    if (decimal.TryParse(forexSelling, NumberStyles.Any, CultureInfo.InvariantCulture, out var eurRate))
                    {
                        rates.EurToTry = eurRate;
                    }
                }

                // Başarılı ise cache'e al
                if (rates.UsdToTry > 0 && rates.EurToTry > 0)
                {
                    _cachedRates = rates;
                    _cacheExpiration = DateTime.Now.AddHours(1);
                    return rates;
                }

                // Hata durumunda fallback kurlar
                return GetFallbackRates();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TCMB kur bilgisi alınamadı: {ex.Message}");
                // Hata durumunda fallback kurlar
                return GetFallbackRates();
            }
        }

        private CurrencyRates GetFallbackRates()
        {
            // API'ye erişilemediğinde kullanılacak varsayılan kurlar
            return new CurrencyRates
            {
                UsdToTry = 34.50m,
                EurToTry = 37.80m,
                UpdatedAt = DateTime.Now
            };
        }
    }
}

