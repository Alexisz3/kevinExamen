using Microsoft.Maui.Controls;
using System;

namespace kevinExamen.Views;

public partial class Resumen : ContentPage
{
    public Resumen(string usuario, string nombre, string apellido, string edad, string fecha, string pais, string ciudad, double montoInicial, double pagoMensual)
    {
        InitializeComponent();

        lblUsuarioConectado.Text = $"Usuario conectado: {usuario}";
        lblNombre.Text = nombre;
        lblApellido.Text = apellido;
        lblEdad.Text = edad;
        lblFecha.Text = fecha;
        lblPais.Text = pais;
        lblCiudad.Text = ciudad;
        lblMontoInicial.Text = montoInicial.ToString("C");
        lblPagoMensual.Text = pagoMensual.ToString("C");

        double pagoTotal = montoInicial + (pagoMensual * 4);
        lblPagoTotal.Text = pagoTotal.ToString("C");
    }

    private async void OnCerrarClicked(object? sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
