using RA1.Contracts;

namespace RA1.Api.Mcp;

/// <summary>Estrategia para responder una pregunta en lenguaje natural.</summary>
public interface IEnrutadorConsultas
{
    /// <summary>Devuelve la respuesta, o null si esta estrategia no sabe resolver la pregunta.</summary>
    Task<ConsultaResponse?> ResolverAsync(string pregunta, CancellationToken ct = default);
}
