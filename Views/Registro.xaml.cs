using Microsoft.Maui.Controls;
using System;

namespace kevinExamen.Views;

public partial class Registro : ContentPage
{
    string _usuario;
    double _pagoMensual = 0;
    const double COSTO_CURSO = 1500;

    public Registro(string usuario)
    {
        InitializeComponent();
        _usuario = usuario;
        lblUsuarioConectado.Text = $"Usuario conectado: {usuario}";
    }

    private async void OnCalcularClicked(object? sender, EventArgs e)
    {
        try
        {
            if (double.TryParse(txtMontoInicial.Text, out double montoInicial))
            {
                if (montoInicial < 0 || montoInicial > COSTO_CURSO)
                {
                    await DisplayAlertAsync("Error", "Monto inicial inválido", "OK");
                    return;
                }

                double resto = COSTO_CURSO - montoInicial;
                // El resto se lo dividen para 4 cuotas, pero a cada cuota se le suma el 4% por ciento del costo.
                _pagoMensual = (resto / 4) + (COSTO_CURSO * 0.04);
                txtPagoMensual.Text = _pagoMensual.ToString("F2");
            }
            else
            {
                await DisplayAlertAsync("Error", "Ingrese un monto inicial válido", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnVerResumenClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtApellido.Text) ||
            string.IsNullOrWhiteSpace(txtEdad.Text) ||
            pkPais.SelectedIndex == -1 ||
            pkCiudad.SelectedIndex == -1 ||
            string.IsNullOrWhiteSpace(txtMontoInicial.Text) ||
            _pagoMensual == 0)
        {
            await DisplayAlertAsync("Error", "Por favor complete todos los campos y calcule el pago mensual", "OK");
            return;
        }

        string nombre = txtNombre.Text ?? "";
        string apellido = txtApellido.Text ?? "";
        string edad = txtEdad.Text ?? "";
        string fecha = string.Format("{0:dd/MM/yyyy}", dpFecha.Date);
        string pais = pkPais.SelectedItem?.ToString() ?? "";
        string ciudad = pkCiudad.SelectedItem?.ToString() ?? "";
        double montoInicial = double.Parse(txtMontoInicial.Text);

        await Navigation.PushAsync(new Resumen(_usuario, nombre, apellido, edad, fecha, pais, ciudad, montoInicial, _pagoMensual));
    }
}
