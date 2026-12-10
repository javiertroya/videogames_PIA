using RA1.Contracts;

namespace RA1.Api.Mcp;

/// <summary>Prueba primero las reglas y, si ninguna casa, recurre al LLM.</summary>
public sealed class EnrutadorHibrido(EnrutadorReglas reglas, EnrutadorLlm llm) : IEnrutadorConsultas
{
    public async Task<ConsultaResponse?> ResolverAsync(string pregunta, CancellationToken ct = default) =>
        await reglas.ResolverAsync(pregunta, ct) ?? await llm.ResolverAsync(pregunta, ct);
}
