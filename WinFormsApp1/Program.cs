using System;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            lblCoffee.Text = "Готується...";
            lblEggs.Text = "Готується...";
            lblBacon.Text = "Готується...";
            lblToast.Text = "Готується...";
            lblJuice.Text = "Готується...";

            var coffeeTask = PourCoffeeAsync();
            var eggsTask = FryEggsAsync();
            var baconTask = FryBaconAsync();
            var toastTask = MakeToastAsync();
            var juiceTask = PourJuiceAsync();

            await Task.WhenAll(coffeeTask, eggsTask, baconTask, toastTask, juiceTask);

            MessageBox.Show("Сніданок готовий!");
        }

        private async Task PourCoffeeAsync()
        {
            await Task.Delay(1000);
            lblCoffee.Text = "Кава готова!";
        }

        private async Task FryEggsAsync()
        {
            await Task.Delay(2000);
            lblEggs.Text = "Яйця готові!";
        }

        private async Task FryBaconAsync()
        {
            await Task.Delay(3000);
            lblBacon.Text = "Бекон готовий!";
        }

        private async Task MakeToastAsync()
        {
            await Task.Delay(1500);
            lblToast.Text = "Тости підсмажені...";
            await Task.Delay(1000);
            lblToast.Text = "Тости з варенням готові!";
        }

        private async Task PourJuiceAsync()
        {
            await Task.Delay(1000);
            lblJuice.Text = "Сік готовий!";
        }
    }
}