using System.ClientModel;
using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using RA1.Contracts;
using RA1.Infrastructure.Opciones;

namespace RA1.Api.Mcp;

/// <summary>
/// Enrutador basado en un LLM local (LM Studio). El modelo recibe las herramientas del servidor
/// MCP, elige cuál usar y con qué argumentos, y redacta la respuesta en español.
/// </summary>
public sealed partial class EnrutadorLlm(
    IChatClient chat,
    ClienteMcp cliente,
    IOptions<LlmOptions> opciones,
    ILogger<EnrutadorLlm> logger) : IEnrutadorConsultas
{
    public const string Ruta = "LLM";

    private const string Instrucciones = """
        Eres el asistente de una base de datos de ventas de videojuegos de PS4.
        Usa siempre las herramientas para obtener los datos y no inventes ninguno.
        Si la pregunta tiene varias partes, llama a varias herramientas, una detrás de otra,
        hasta tener todos los datos. Por ejemplo, para saber el juego más vendido de un género
        usa top_juegos con ese género.
        Nunca digas que haría falta otra consulta o más datos: haz tú esa consulta antes de responder.
        No nombres ningún juego que no aparezca en el resultado de una herramienta.
        Las ventas están en millones de unidades.
        Solo si ninguna herramienta sirve, di que no puedes responder.
        Responde en español, de forma breve y sin formato Markdown.
        """;

    public async Task<ConsultaResponse?> ResolverAsync(string pregunta, CancellationToken ct = default)
    {
        using var limite = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limite.CancelAfter(TimeSpan.FromSeconds(opciones.Value.TimeoutSegundos));

        var herramientas = await cliente.ListarHerramientasAsync(ct);

        try
        {
            var respuesta = await chat.GetResponseAsync(
                [new ChatMessage(ChatRole.System, Instrucciones), new ChatMessage(ChatRole.User, pregunta)],
                new ChatOptions { Tools = [.. herramientas], Temperature = 0 },
                limite.Token);

            // Solo el último mensaje: los anteriores son comentarios entre llamada y llamada a herramientas.
            var ultimo = respuesta.Messages.LastOrDefault(
                m => m.Role == ChatRole.Assistant && !string.IsNullOrWhiteSpace(m.Text))?.Text ?? "";

            // Sin razonamiento ni negritas de Markdown, que los clientes mostrarían como asteriscos.
            var texto = Razonamiento().Replace(ultimo, "").Replace("**", "").Trim();
            return new ConsultaResponse(
                texto.Length > 0 ? texto : "El modelo no ha podido responder a esa pregunta.", Ruta);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning("El LLM ha superado los {Segundos} segundos.", opciones.Value.TimeoutSegundos);
            return new ConsultaResponse("El modelo de lenguaje ha tardado demasiado en responder.", Ruta);
        }
        catch (Exception ex) when (ex is HttpRequestException or ClientResultException)
        {
            logger.LogWarning(ex, "No se puede usar el LLM en {Url}.", opciones.Value.BaseUrl);
            return new ConsultaResponse(
                "El modelo de lenguaje no está disponible. Comprueba que el servidor de LM Studio está encendido.", Ruta);
        }
    }

    // Algunos modelos incluyen su razonamiento entre etiquetas <think>: no se muestra al usuario.
    [GeneratedRegex(@"<think>.*?</think>", RegexOptions.Singleline)]
    private static partial Regex Razonamiento();
}
