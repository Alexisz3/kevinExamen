using Microsoft.Maui.Controls;

namespace kevinExamen.Views;

public partial class Login : ContentPage
{
    // Crear una matriz (3x2) con los usuarios y contraseñas
    string[,] usuarios = new string[3, 2]
    {
        { "USUARIO", "CONTRASEÑA" },
        { "estudiante", "12345" },
        { "suda", "2025" }
    };

    public Login()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string user = txtUsuario.Text?.Trim();
        string pass = txtPassword.Text?.Trim();

        bool loginExitoso = false;

        // Validar con la matriz
        for (int i = 1; i < 3; i++)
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
            await DisplayAlert("Error", "Dato incorrecto", "OK");
        }
    }
}
