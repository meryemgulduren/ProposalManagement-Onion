using System.Threading.Tasks;

namespace SO.Application.Abstractions.Services
{
    public interface ICurrencyExchangeService
    {
        /// <summary>
        /// TCMB'den güncel döviz kurlarını getirir
        /// </summary>
        Task<CurrencyRates> GetCurrentRatesAsync();
    }

    public class CurrencyRates
    {
        public decimal UsdToTry { get; set; }
        public decimal EurToTry { get; set; }
        public System.DateTime UpdatedAt { get; set; }
    }
}

