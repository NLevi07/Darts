using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http.Json;

namespace DartsWPF
{
    public class Darts
    {
        public int id { get; set; }
        public string name { get; set; }
        public string birth_date { get; set; }
        public int world_ch_won { get; set; }
        public string profile_url { get; set; }
        public string image_url { get; set; }
        public Darts(int id, string name, string birth_date, int world_ch_won, string profile_url, string image_url)
        {
            this.id = id;
            this.name = name;
            this.birth_date = birth_date;
            this.world_ch_won = world_ch_won;
            this.profile_url = profile_url;
            this.image_url = image_url;
        }
    }
    public partial class MainWindow : Window
    {
        HttpClient client = new HttpClient();
        List<Darts> darts = new List<Darts>();

        private readonly string url = "http://darts.sulla.hu/darts";
        public MainWindow()
        {
            InitializeComponent();
        }
        private async void load()
        {
            try
            {
                darts = await client.GetFromJsonAsync<List<Darts>>(url);
                dgrid.ItemsSource = darts;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void betoltes(object sender, RoutedEventArgs e)
        {
            try
            {
                load();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void valtoz(object sender, SelectionChangedEventArgs e)
        {
            if (dgrid.SelectedItem is Darts kivalasztott)
            {
                kep.Source = new BitmapImage(new Uri(kivalasztott.image_url));
                vbgyoz.Text = kivalasztott.world_ch_won.ToString();
            }
            else
            {
                kep.Source = null;
            }
        }
        private void hozzaadas_sajatmagam(object sender, RoutedEventArgs e)
        {
            Darts player = new Darts(-1, "Nagy Levente", "2007-10-06", 67, "https://www.ovisjel.com/Jelek/jel2675.png", "https://www.ovisjel.com/Jelek/jel2675.png");
            client.PostAsJsonAsync(url, player);
            load();
        }
        private async void torles(object sender, RoutedEventArgs e)
        {
            Darts player = dgrid.SelectedItem as Darts;
            var t = await client.DeleteAsync(url + $"/{player.id}");
            load();
        }

        private void vb_modositasa(object sender, RoutedEventArgs e)
        {
            Darts player = dgrid.SelectedItem as Darts;
            if (player != null)
            {
                player.world_ch_won = int.Parse(vbgyoz.Text);
                var t = client.PutAsJsonAsync(url + $"/{player.id}", player);
                load();
            }
        }
    }
}