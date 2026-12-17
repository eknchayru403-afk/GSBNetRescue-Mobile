using System.Net;

namespace GSBNetRescue.Mobile.Services
{
    public class AgTeshisServisi
    {
        // İnternet bağlantısını HTTP isteği ile kontrol eder
        public async Task<bool> InternetVarMiAsync()
        {
            try
            {
                using HttpClient client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(4);

                HttpResponseMessage response = await client.GetAsync("http://clients3.google.com/generate_204");
                return response.StatusCode == HttpStatusCode.NoContent;
            }
            catch
            {
                return false;
            }
        }

        // GSB WiFi giriş ekranı yönlendirmesi var mı kontrol eder
        public async Task<bool> GsbGirisGerekliMiAsync()
        {
            try
            {
                using HttpClient client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(3);

                string sonuc = await client.GetStringAsync("http://www.msftconnecttest.com/connecttest.txt");
                return !sonuc.Contains("Microsoft Connect Test");
            }
            catch
            {
                return false;
            }
        }
    }
}