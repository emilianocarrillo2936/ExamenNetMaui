namespace MauiApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnSaludarClicked(object sender, EventArgs e)
    {
        string nombre = NombreEntry.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(nombre))
            ResultadoLabel.Text = "Escribe tu nombre";
        else
            ResultadoLabel.Text = $"Hola, {nombre}";
    }
}