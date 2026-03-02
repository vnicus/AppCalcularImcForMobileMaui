using System.Drawing;

namespace AppCalcularImc
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            string msg = string.Empty;
            double peso = Convert.ToDouble(Txt_Peso.Text);
            double altura = Convert.ToDouble(Txt_Altura.Text);

            double imc = Math.Round(peso / (altura * altura), 2);

            if (imc < 18.5)
            {
                msg = "Abaixo do peso, seu imc: " + imc;
            }
            if (imc > 18.5 && imc < 24.99)
            {
                msg = "Seu peso esta Normal, seu imc: " + imc;
            }
            if (imc > 25 && imc < 29.99)
            {
                msg = "Acima do Peso, seu imc: " + imc;
            }
            if (imc > 30 && imc < 34.99)
            {
                msg = "Obsidade grau 1, seu imc: " + imc;
            }

            await DisplayAlertAsync("Resultado", msg, "OK");

        }
    }
}
