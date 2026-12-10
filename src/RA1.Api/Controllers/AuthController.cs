using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RA1.Api.Seguridad;
using RA1.Contracts;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;

namespace RA1.Api.Controllers;

/// <summary>Inicio de sesión y registro. Son los únicos endpoints que entregan un token.</summary>
[ApiController]
[AllowAnonymous]
[Route("api/auth")]
public class AuthController(
    IUsuarioRepositorio usuarios,
    IPasswordHasher<Usuario> hasher,
    TokenService tokens) : ControllerBase
{
    private const int LongitudMinimaPassword = 8;

    /// <summary>Comprueba las credenciales y devuelve un token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest peticion, CancellationToken ct)
    {
        var usuario = await usuarios.ObtenerPorNombreAsync(peticion.NombreUsuario.Trim(), ct);

        // Mismo mensaje si falla el usuario o la contraseña: no se revela qué usuarios existen.
        if (usuario is null ||
            hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, peticion.Password) == PasswordVerificationResult.Failed)
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Usuario o contraseña incorrectos");
        }

        return Ok(tokens.Generar(usuario));
    }

    /// <summary>Crea un usuario con rol Usuario y devuelve su token, para que entre directamente.</summary>
    [HttpPost("registro")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TokenResponse>> Registro(RegistroRequest peticion, CancellationToken ct)
    {
        var nombre = peticion.NombreUsuario.Trim();

        if (nombre.Length is < 3 or > 50)
            ModelState.AddModelError(nameof(peticion.NombreUsuario), "El usuario debe tener entre 3 y 50 caracteres.");
        if (peticion.Password.Length < LongitudMinimaPassword)
            ModelState.AddModelError(nameof(peticion.Password), $"La contraseña debe tener al menos {LongitudMinimaPassword} caracteres.");
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        if (await usuarios.ExisteAsync(nombre, ct))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Ese nombre de usuario ya existe");

        var usuario = new Usuario { NombreUsuario = nombre, Rol = Roles.Usuario };
        usuario.PasswordHash = hasher.HashPassword(usuario, peticion.Password);
        usuario = await usuarios.CrearAsync(usuario, ct);

        return StatusCode(StatusCodes.Status201Created, tokens.Generar(usuario));
    }
}
