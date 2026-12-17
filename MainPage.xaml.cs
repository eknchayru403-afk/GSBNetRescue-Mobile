using GSBNetRescue.Mobile.Services;

namespace GSBNetRescue.Mobile
{
    public partial class MainPage : ContentPage
    {
        private readonly AgTeshisServisi _teshisServisi = new();

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await DurumuKontrolEtAsync();
        }

        private async void OnKontrolClicked(object sender, EventArgs e)
        {
            await DurumuKontrolEtAsync();
        }

        private async void OnGirisAcClicked(object sender, EventArgs e)
        {
            // Android'de GSB giriş sayfasını varsayılan tarayıcıda doğrudan açar
            await Launcher.Default.OpenAsync("http://wifi.gsb.gov.tr");
        }

        private async Task DurumuKontrolEtAsync()
        {
            indYukleniyor.IsVisible = true;
            indYukleniyor.IsRunning = true;

            bool internetVar = await _teshisServisi.InternetVarMiAsync();

            if (internetVar)
            {
                frmDurum.BackgroundColor = Color.FromArgb("#D1FAE5");
                lblDurum.Text = "🟢 İnternet Bağlantısı Aktif";
                lblDurum.TextColor = Color.FromArgb("#065F46");
                lblAltBilgi.Text = "Her şey yolunda! İnternete sorunsuz erişebiliyorsun.";
                lblAltBilgi.TextColor = Color.FromArgb("#065F46");
            }
            else
            {
                bool gsbGiris = await _teshisServisi.GsbGirisGerekliMiAsync();
                if (gsbGiris)
                {
                    frmDurum.BackgroundColor = Color.FromArgb("#FEF3C7");
                    lblDurum.Text = "🟡 GSB WiFi Girişi Gerekli";
                    lblDurum.TextColor = Color.FromArgb("#92400E");
                    lblAltBilgi.Text = "Oturumun düşmüş. Aşağıdaki yeşil butona basıp giriş yapabilirsin.";
                    lblAltBilgi.TextColor = Color.FromArgb("#92400E");
                }
                else
                {
                    frmDurum.BackgroundColor = Color.FromArgb("#FEE2E2");
                    lblDurum.Text = "🔴 İnternet Bağlantısı Yok";
                    lblDurum.TextColor = Color.FromArgb("#991B1B");
                    lblAltBilgi.Text = "Sunuculara ulaşılamıyor. Wi-Fi bağlantını kontrol et.";
                    lblAltBilgi.TextColor = Color.FromArgb("#991B1B");
                }
            }

            indYukleniyor.IsRunning = false;
            indYukleniyor.IsVisible = false;
        }
    }
}