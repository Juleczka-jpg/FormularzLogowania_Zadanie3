namespace MauiApp15
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }
        /***********************************************************************
       nazwa funkcja: OnCheckBoxCheckedChanged
       opis funkcji: Funkcja wywoływana, gdy Chechbox zostanie zaznaczony. Po zaznaczeniu odblokowuje przycisk "RegisterButton".
       parametry: object sender – obiekt wywołujący zdarzenie, CheckedChangedEventArgs e – argumenty zdarzenia zawierające stan zaznaczenia kontrolki.
       zwracany typ i opis: void – funkcja nie zwraca wartości; wykonuje jedynie logikę sterującą dostępnością przycisku.
       autor:
       ************************************************************************/
        private void OnCheckBoxCheckedChanged(object? sender, CheckedChangedEventArgs e)
        {
            RegisterButton.IsEnabled = e.Value;
        }
        /***********************************************************************
        nazwa funkcja: OnRegisterClicked
        opis funkcji: Funkcja wywoływana po kliknięciu przycisku rejestracji. Wyświetla komunikat potwierdzający rejestrację użytkownika za pomocą okna dialogowego DisplayAlert.
        parametry: object sender – obiekt wywołujący zdarzenie, EventArgs e – argumenty zdarzenia kliknięcia.
        zwracany typ i opis: void – funkcja nie zwraca wartości; wyświetla alert "Zarejestrowano!".
        autor:
        ************************************************************************/
        private async void OnRegisterClicked(object? sender, EventArgs e)
        {
            await DisplayAlert("Zarejestrowano!", "Ok", "Ok");
        }
    }
}
