using System.Globalization;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RA1.ClientCore;
using RA1.Contracts;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddEnvironmentVariables()
    .Build();

var services = new ServiceCollection();
services.AddClientCore(opciones =>
{
    // 5078 es la API arrancada desde Visual Studio. Con Docker: variable Api__BaseUrl=http://localhost:5080
    opciones.BaseUrl = config["Api:BaseUrl"] ?? "http://localhost:5078";
    opciones.UsarClienteSimulado = bool.TryParse(config["Api:UsarClienteSimulado"], out var sim) && sim;
});

var sp = services.BuildServiceProvider();
var api = sp.GetRequiredService<IApiClient>();
var almacenToken = sp.GetRequiredService<AlmacenToken>();

string? usuarioActual = null;
string? rolActual = null;

bool salir = false;
while (!salir)
{
    var autenticado = !string.IsNullOrWhiteSpace(almacenToken.Token);
    Console.WriteLine("\n======================================================");
    Console.WriteLine("   GESTOR DE VIDEOJUEGOS PS4 - CLIENTE DE CONSOLA");
    Console.WriteLine($"   Estado: {(autenticado ? $"Conectado ({usuarioActual} - {rolActual})" : "No autenticado")}");
    Console.WriteLine("======================================================");
    Console.WriteLine(" 1. Iniciar sesión (Login)");
    Console.WriteLine(" 2. Registrar nuevo usuario");
    Console.WriteLine(" 3. Importar catálogo desde CSV (Memoria / MySQL)");
    Console.WriteLine(" 4. Migrar datos de Memoria XML a MySQL");
    Console.WriteLine(" 5. Listar videojuegos (paginado y filtro)");
    Console.WriteLine(" 6. Ver detalle de videojuego por ID");
    Console.WriteLine(" 7. Alta de nuevo videojuego");
    Console.WriteLine(" 8. Editar videojuego existente");
    Console.WriteLine(" 9. Eliminar videojuego");
    Console.WriteLine(" 10. Consultar configuración del servidor");
    Console.WriteLine(" 11. Chat en lenguaje natural (MCP + LLM)");
    Console.WriteLine(" 0. Salir");
    Console.Write("\nSeleccione una opción: ");

    var opcion = Console.ReadLine()?.Trim();
    Console.WriteLine();

    try
    {
        switch (opcion)
        {
            case "1":
                (usuarioActual, rolActual) = await IniciarSesionAsync(api);
                break;
            case "2":
                (usuarioActual, rolActual) = await RegistrarUsuarioAsync(api);
                break;
            case "3":
                await ImportarCsvAsync(api);
                break;
            case "4":
                await MigrarDatosAsync(api);
                break;
            case "5":
                await ListarVideojuegosAsync(api);
                break;
            case "6":
                await VerDetalleAsync(api);
                break;
            case "7":
                await CrearVideojuegoAsync(api);
                break;
            case "8":
                await EditarVideojuegoAsync(api);
                break;
            case "9":
                await EliminarVideojuegoAsync(api);
                break;
            case "10":
                await VerConfiguracionAsync(api);
                break;
            case "11":
                await ChatMcpAsync(api);
                break;
            case "0":
                salir = true;
                break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
    catch (ApiException ex)
    {
        Console.WriteLine($"[Error API {(int)ex.EstadoCodigo}] {ex.Message}");
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"[Error de conexión] No se pudo contactar con la API: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Error] {ex.Message}");
    }
}

static async Task<(string Usuario, string Rol)> IniciarSesionAsync(IApiClient api)
{
    Console.Write("Usuario: ");
    var usuario = Console.ReadLine()?.Trim() ?? string.Empty;
    Console.Write("Contraseña: ");
    var password = LeerPasswordOculta();

    var resp = await api.LoginAsync(new LoginRequest(usuario, password));
    Console.WriteLine($"\nSesión iniciada correctamente como '{resp.NombreUsuario}' (Rol: {resp.Rol}). Expira: {resp.Expira:g}");
    return (resp.NombreUsuario, resp.Rol);
}

static async Task<(string Usuario, string Rol)> RegistrarUsuarioAsync(IApiClient api)
{
    Console.Write("Nuevo usuario: ");
    var usuario = Console.ReadLine()?.Trim() ?? string.Empty;
    Console.Write("Contraseña: ");
    var password = LeerPasswordOculta();

    var resp = await api.RegistroAsync(new RegistroRequest(usuario, password));
    Console.WriteLine($"\nUsuario '{resp.NombreUsuario}' registrado y autenticado (Rol: {resp.Rol}).");
    return (resp.NombreUsuario, resp.Rol);
}

static string LeerPasswordOculta()
{
    var sb = new StringBuilder();
    ConsoleKeyInfo key;
    while ((key = Console.ReadKey(intercept: true)).Key != ConsoleKey.Enter)
    {
        if (key.Key == ConsoleKey.Backspace && sb.Length > 0)
        {
            sb.Length--;
            Console.Write("\b \b");
        }
        else if (!char.IsControl(key.KeyChar))
        {
            sb.Append(key.KeyChar);
            Console.Write('*');
        }
    }
    Console.WriteLine();
    return sb.ToString();
}

static async Task ImportarCsvAsync(IApiClient api)
{
    Console.Write("Destino (1 = Memoria XML, 2 = MySQL): ");
    var sel = Console.ReadLine()?.Trim();
    var destino = sel == "1" ? DestinoImportacion.Memoria : DestinoImportacion.MySql;

    Console.WriteLine($"Importando catálogo hacia {destino}...");
    var res = await api.ImportarAsync(destino);
    Console.WriteLine($"Completado en {res.Duracion.TotalSeconds:F2}s -> Insertadas: {res.Insertadas} | Descartadas/Duplicadas: {res.Descartadas}");
}

static async Task MigrarDatosAsync(IApiClient api)
{
    Console.WriteLine("Migrando registros desde Memoria XML hacia MySQL...");
    var res = await api.MigrarAsync();
    Console.WriteLine($"Migración completada en {res.Duracion.TotalSeconds:F2}s -> Insertadas: {res.Insertadas} | Descartadas/Duplicadas: {res.Descartadas}");
}

static async Task ListarVideojuegosAsync(IApiClient api)
{
    Console.Write("Filtro de texto (Enter para mostrar todos): ");
    var texto = Console.ReadLine();
    Console.Write("Página (1): ");
    int.TryParse(Console.ReadLine(), out var pagina);
    if (pagina <= 0) pagina = 1;

    var res = await api.ListarAsync(pagina, 15, string.IsNullOrWhiteSpace(texto) ? null : texto.Trim());
    Console.WriteLine($"\nPágina {res.Pagina} de {res.TotalPaginas} (Total videojuegos: {res.Total}):");
    Console.WriteLine($"{"ID",-5} | {"NOMBRE",-38} | {"AÑO",-4} | {"GÉNERO",-14} | {"GLOBAL (M)",10}");
    Console.WriteLine(new string('-', 82));

    foreach (var v in res.Elementos)
    {
        var nombreCorto = v.Nombre.Length > 38 ? v.Nombre[..35] + "..." : v.Nombre;
        Console.WriteLine($"{v.Id,-5} | {nombreCorto,-38} | {v.Anio?.ToString() ?? "-",-4} | {v.Genero ?? "-",-14} | {v.VentasGlobales,10:F2}");
    }
}

static async Task VerDetalleAsync(IApiClient api)
{
    Console.Write("ID del videojuego: ");
    if (!int.TryParse(Console.ReadLine(), out var id)) return;

    var v = await api.ObtenerAsync(id);
    Console.WriteLine($"\n[{v.Id}] {v.Nombre} ({v.Anio?.ToString() ?? "S/A"})");
    Console.WriteLine($"Género: {v.Genero ?? "-"} | Editora: {v.Editora ?? "-"}");
    Console.WriteLine($"Ventas (M): NA={v.VentasNA:F2} | EU={v.VentasEU:F2} | JP={v.VentasJP:F2} | Otras={v.VentasOtras:F2} | Global={v.VentasGlobales:F2}");
}

static async Task CrearVideojuegoAsync(IApiClient api)
{
    Console.Write("Nombre: ");
    var nombre = Console.ReadLine()?.Trim() ?? string.Empty;
    Console.Write("Año (opcional): ");
    int? anio = int.TryParse(Console.ReadLine(), out var a) ? a : null;
    Console.Write("Género: ");
    var genero = Console.ReadLine()?.Trim();
    Console.Write("Editora: ");
    var editora = Console.ReadLine()?.Trim();

    var na = LeerDecimal("Ventas NA (M): ");
    var eu = LeerDecimal("Ventas EU (M): ");
    var jp = LeerDecimal("Ventas JP (M): ");
    var otras = LeerDecimal("Ventas Otras (M): ");
    var global = na + eu + jp + otras;

    var dto = new VideojuegoDto(0, nombre, anio, string.IsNullOrWhiteSpace(genero) ? null : genero, string.IsNullOrWhiteSpace(editora) ? null : editora, na, eu, jp, otras, global);
    var creado = await api.CrearAsync(dto);
    Console.WriteLine($"Videojuego creado con ID: {creado.Id} (Ventas Globales: {creado.VentasGlobales:F2}M)");
}

static async Task EditarVideojuegoAsync(IApiClient api)
{
    Console.Write("ID del videojuego a editar: ");
    if (!int.TryParse(Console.ReadLine(), out var id)) return;

    var actual = await api.ObtenerAsync(id);

    Console.Write($"Nombre [{actual.Nombre}]: ");
    var nombre = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(nombre)) nombre = actual.Nombre;

    Console.Write($"Año [{actual.Anio}]: ");
    var anioStr = Console.ReadLine();
    int? anio = string.IsNullOrWhiteSpace(anioStr) ? actual.Anio : (int.TryParse(anioStr, out var a) ? a : actual.Anio);

    Console.Write($"Género [{actual.Genero}]: ");
    var genero = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(genero)) genero = actual.Genero;

    Console.Write($"Editora [{actual.Editora}]: ");
    var editora = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(editora)) editora = actual.Editora;

    var na = LeerDecimalOpcional($"Ventas NA [{actual.VentasNA}]: ", actual.VentasNA);
    var eu = LeerDecimalOpcional($"Ventas EU [{actual.VentasEU}]: ", actual.VentasEU);
    var jp = LeerDecimalOpcional($"Ventas JP [{actual.VentasJP}]: ", actual.VentasJP);
    var otras = LeerDecimalOpcional($"Ventas Otras [{actual.VentasOtras}]: ", actual.VentasOtras);
    var global = na + eu + jp + otras;

    var actualizado = new VideojuegoDto(id, nombre.Trim(), anio, genero?.Trim(), editora?.Trim(), na, eu, jp, otras, global);
    await api.ActualizarAsync(id, actualizado);
    Console.WriteLine("Videojuego actualizado correctamente.");
}

static async Task EliminarVideojuegoAsync(IApiClient api)
{
    Console.Write("ID del videojuego a eliminar: ");
    if (!int.TryParse(Console.ReadLine(), out var id)) return;

    await api.EliminarAsync(id);
    Console.WriteLine("Videojuego eliminado.");
}

static async Task VerConfiguracionAsync(IApiClient api)
{
    var cfg = await api.ObtenerConfiguracionAsync();
    Console.WriteLine($"Modo de persistencia activo: {cfg.ModoPersistencia}");
    Console.WriteLine($"Enrutador MCP/IA activo: {cfg.Enrutador}");
}

static async Task ChatMcpAsync(IApiClient api)
{
    Console.WriteLine("Escribe tu pregunta sobre videojuegos (escribe 'salir' para volver al menú):");
    while (true)
    {
        Console.Write("\nTú > ");
        var pregunta = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(pregunta)) continue;
        if (pregunta.Equals("salir", StringComparison.OrdinalIgnoreCase)) break;

        var resp = await api.ConsultarAsync(pregunta);
        Console.WriteLine($"IA ({resp.Ruta}) > {resp.Respuesta}");
    }
}

static decimal LeerDecimal(string etiqueta)
{
    Console.Write(etiqueta);
    var texto = Console.ReadLine()?.Replace(',', '.');
    return decimal.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : 0m;
}

static decimal LeerDecimalOpcional(string etiqueta, decimal valorActual)
{
    Console.Write(etiqueta);
    var texto = Console.ReadLine()?.Replace(',', '.');
    if (string.IsNullOrWhiteSpace(texto)) return valorActual;
    return decimal.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : valorActual;
}
