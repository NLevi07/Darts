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

        private void betoltes(object sender, RoutedEventArgs e)
        {
            try
            {
                var jatekosok = client.GetFromJsonAsync<List<Darts>>(url).Result;
                darts = jatekosok;
                dgrid.ItemsSource = darts;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void valtoz(object sender, SelectionChangedEventArgs e)
        {
            kep.Source = new BitmapImage(new Uri(darts[dgrid.SelectedIndex].image_url));
        }
    }
}