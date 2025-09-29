using System.Drawing;


namespace rbgpalet
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            r.Value = 255;
            b.Value = 255;
            g.Value = 255;

        }

        /*
         nazwa funkcji: handleSlider
         opis funkcji : funkcja odpowiada za pobieranie wartość z suwaków i ustawianie tła duzego bloku
         parametry: object? sender, - obiekt wysylajacy zdarzenie
                        EventArgs e - dane zdarzenia
        zwracany typ i opis: brak
        autor: Miłosz Todys
         
         
         */

        private void handleSlider(object? sender, EventArgs e)
        {
            var red = (int)r.Value;
            rLabel.Text = red.ToString();
            var blue = (int)b.Value;
            bLabel.Text = blue.ToString();
            var green = (int)g.Value;
            gLabel.Text = green.ToString();


            colorBox.BackgroundColor = Microsoft.Maui.Graphics.Color.FromRgb(red, green, blue);
          
        }

        /*
        nazwa funkcji: handleClick
        opis funkcji : funkcja odpowiada za pobieranie wartości z suwaków i ustawienia tła małego bloku
        parametry: object? sender, - obiekt wysylajacy zdarzenie
                EventArgs e - dane zdarzenia
        zwracany typ i opis: brak
        autor: Miłosz Todys


 */



        private void handleClick(object? sender, EventArgs e)
        {
            var red = (int)r.Value;
            rLabel.Text = red.ToString();
            var blue = (int)b.Value;
            bLabel.Text = blue.ToString();
            var green = (int)g.Value;
            gLabel.Text = green.ToString();


            Colors.Text = $"{red},{green},{blue}";
            Colors.BackgroundColor = Microsoft.Maui.Graphics.Color.FromRgb(red, green, blue);

        }
    }
}
