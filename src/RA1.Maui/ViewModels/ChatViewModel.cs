
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RA1.ClientCore;
using System.Collections.ObjectModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RA1.Maui.ViewModels;

public partial class ChatViewModel : ObservableObject
{
    private readonly IApiClient _apiClient;

    public ObservableCollection<string> Mensajes { get; } = new();

    [ObservableProperty]
    private string pregunta = string.Empty;

    [ObservableProperty]
    private string error = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public ChatViewModel(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [RelayCommand]
    private async Task EnviarAsync()
    {
        if (string.IsNullOrWhiteSpace(Pregunta))
            return;

        string consulta = Pregunta.Trim();

        try
        {
            IsBusy = true;
            Error = string.Empty;

            Mensajes.Add("Tú: " + consulta);
            Pregunta = string.Empty;

            var respuesta = await _apiClient.ConsultarAsync(consulta);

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
