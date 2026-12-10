using System.ClientModel;
using System.ClientModel.Primitives;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenAI;
using RA1.Infrastructure.Opciones;

namespace RA1.Api.Mcp;

public static class McpServiceExtensions
{
    /// <summary>
    /// Registra el cliente MCP, el cliente del LLM y los enrutadores. El enrutador activo
    /// es el que indica Mcp:Enrutador en appsettings.json (Reglas, Llm o Hibrido).
    /// </summary>
    public static IServiceCollection AddConsultasMcp(this IServiceCollection services)
    {
        services.AddSingleton<ClienteMcp>();
        services.AddSingleton(CrearClienteLlm);

        services.AddSingleton<EnrutadorReglas>();
        services.AddSingleton<EnrutadorLlm>();
        services.AddSingleton<EnrutadorHibrido>();

        services.AddSingleton<IEnrutadorConsultas>(sp =>
            sp.GetRequiredService<IOptions<McpOptions>>().Value.Enrutador switch
            {
                "Reglas" => sp.GetRequiredService<EnrutadorReglas>(),
                "Llm" => sp.GetRequiredService<EnrutadorLlm>(),
                _ => sp.GetRequiredService<EnrutadorHibrido>()
            });

        return services;
    }

    private static IChatClient CrearClienteLlm(IServiceProvider sp)
    {
        var llm = sp.GetRequiredService<IOptions<LlmOptions>>().Value;

        // LM Studio usa el mismo protocolo que OpenAI: solo cambia la URL. La clave no se comprueba.
        var openAi = new OpenAIClient(new ApiKeyCredential("lm-studio"), new OpenAIClientOptions
        {
            Endpoint = new Uri(llm.BaseUrl),
            NetworkTimeout = TimeSpan.FromSeconds(llm.TimeoutSegundos),
            RetryPolicy = new ClientRetryPolicy(maxRetries: 0)
        });

        return openAi.GetChatClient(llm.Modelo).AsIChatClient()
            .AsBuilder()
            .UseFunctionInvocation(configure: c => c.MaximumIterationsPerRequest = 5)
            .Build();
    }
}
