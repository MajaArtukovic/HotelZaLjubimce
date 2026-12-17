
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using HotelLjubimci.PoslovnaLogika.Modeli;

namespace HotelLjubimci.PoslovnaLogika.Servisi
{
    public class PoslovnoPraviloServis
    {
        private readonly HttpClient _httpKlijent;

        public PoslovnoPraviloServis(HttpClient httpKlijent)
        {
            _httpKlijent = httpKlijent;
        }

        public async Task<PoslovnoPraviloParametri> UcitajParametreAsync()
        {
            try
            {
                HttpResponseMessage odgovor =
                    await _httpKlijent.GetAsync("api/PoslovnoPravilo");

                odgovor.EnsureSuccessStatusCode();

                PoslovnoPraviloParametri? parametri =
                    await odgovor.Content.ReadFromJsonAsync<PoslovnoPraviloParametri>();

                if (parametri == null)
                {
                    throw new Exception("Parametri poslovnog pravila nisu pronađeni.");
                }

                return parametri;
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Greška pri komunikaciji sa REST API servisom: " + ex.Message,
                    ex);
            }
        }
    }
}
