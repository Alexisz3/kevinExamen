using Microsoft.Maui.Controls;

namespace kevinExamen.Views;

public partial class Login : ContentPage
{
    // Crear una matriz (2x2) con los usuarios y contraseñas
    string[,] usuarios = new string[2, 2]
    {
        { "estudiante", "moviles" },
        { "suda", "2025" }
    };

    public Login()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        string user = txtUsuario.Text?.Trim() ?? "";
        string pass = txtPassword.Text?.Trim() ?? "";

        bool loginExitoso = false;

        // Validar con la matriz
        for (int i = 0; i < 2; i++)
        {
            if (usuarios[i, 0] == user && usuarios[i, 1] == pass)
            {
                loginExitoso = true;
                break;
            }
        }

        if (loginExitoso)
        {
            await Navigation.PushAsync(new Registro(user));
        }
        else
        {
            await DisplayAlertAsync("Error", "Dato incorrecto", "OK");
        }
    }
}
