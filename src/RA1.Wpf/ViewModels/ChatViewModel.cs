
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RA1.ClientCore;
using RA1.Contracts;
using System.Collections.ObjectModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RA1.Wpf.ViewModels;

public partial class ChatViewModel : ObservableObject
{
    private readonly IApiClient _apiClient;

    public ObservableCollection<string> Mensajes { get; } = new();

    [ObservableProperty]
    private string pregunta = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string error = string.Empty;

    public ChatViewModel(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [RelayCommand]
    private async Task EnviarAsync()
    {
        if (string.IsNullOrWhiteSpace(Pregunta))
            return;

        try
        {
            IsBusy = true;
            Error = string.Empty;

            string texto = Pregunta.Trim();
            Mensajes.Add("Tú: " + texto);
            Pregunta = string.Empty;

            ConsultaResponse respuesta =
                await _apiClient.ConsultarAsync(texto);

            // La ruta indica qué enrutador respondió: Reglas o LLM.
            Mensajes.Add($"Asistente [{respuesta.Ruta}]: {respuesta.Respuesta}");
        }
        catch (Exception ex)
        {
            Error = "No se pudo enviar la consulta: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
