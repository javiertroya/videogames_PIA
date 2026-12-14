# videogames_PIA · Proyecto final RA1

Aplicación .NET 10 sobre el dataset de Kaggle [Video Games Sales](https://www.kaggle.com/datasets/sidtwr/videogames-sales-dataset) (fichero `PS4_GamesSales.csv`: 1.034 juegos de PS4, 2013–2018): API REST con JWT, dos persistencias intercambiables (DataSet en memoria y EF Core + MySQL), consultas en lenguaje natural con MCP (reglas → LLM local) y tres clientes (consola, WPF y .NET MAUI).

## Estructura

| Proyecto | Tipo | Responsabilidad |
| --- | --- | --- |
| `RA1.Domain` | Class library | Entidades e interfaces de repositorio |
| `RA1.Contracts` | Class library | DTOs compartidos por la API y los clientes |
| `RA1.Infrastructure` | Class library | Repositorios DataSet y EF Core, importador CSV, clases Options |
| `RA1.Api` | ASP.NET Core Web API | Controladores, JWT, cliente MCP y enrutadores |
| `RA1.McpServer` | Consola | Servidor MCP por stdio con las herramientas de consulta |
| `RA1.ClientCore` | Class library | `ApiClient` común a los tres clientes |
| `RA1.ConsoleApp` | Consola | Cliente de consola |
| `RA1.Wpf` | WPF | Cliente de escritorio MDI (AvalonDock) |
| `RA1.Maui` | .NET MAUI | Cliente multiplataforma (Android y Windows) |

## Puesta en marcha (desarrollo)

1. **MySQL:** `docker compose up -d` (MySQL 8.4 en el puerto 3306; usuario `ra1`, contraseña `ra1_dev`).
2. **LLM local:** en LM Studio, cargar un modelo de 7–9B con *tool calling* y arrancar el servidor (`lms server start`, puerto 1234).
3. **Dataset:** ya está en el repositorio, `data/PS4_GamesSales.csv` (codificación Mac Roman, página de códigos 10000, y fin de línea `\r`).
4. **Clave JWT** (no va en GitHub), desde la carpeta `src/RA1.Api`:
   `dotnet user-secrets init` y después `dotnet user-secrets set "Jwt:Clave" "<una clave de 32+ caracteres>"`
5. Ejecutar `RA1.Api` y comprobar `GET http://localhost:5078/api/salud` (está en `RA1.Api.http`).

## Configuración (`src/RA1.Api/appsettings.json`)

| Sección | Para qué |
| --- | --- |
| `ConnectionStrings:MySql` | Cadena de conexión de EF Core |
| `Persistencia:Modo` | `Memoria` (DataSet) o `MySql` (EF Core): persistencia inicial |
| `Importacion` | Ruta del CSV, tamaño de lote y codificación (10000, Mac Roman) |
| `Jwt` | Emisor, audiencia, clave (en user-secrets) y minutos de validez |
| `Mcp:Enrutador` | `Reglas`, `Llm` o `Hibrido` (reglas primero y LLM si ninguna casa) |
| `Llm` | URL del servidor de LM Studio y modelo |

## Paquetes NuGet por fase

Se instalan al llegar a cada fase (Visual Studio → *Administrar paquetes NuGet*, o `dotnet add package`):

| Fase | Proyecto | Paquetes |
| --- | --- | --- |
| 1 | RA1.Infrastructure | `Pomelo.EntityFrameworkCore.MySql` 9.0.0 y `Microsoft.EntityFrameworkCore` 9.0.x (todos los de EF Core en 9.0.x) |
| 1 | RA1.Api | `Microsoft.EntityFrameworkCore.Design` 9.0.x |
| 2 | RA1.Infrastructure | `CsvHelper` |
| 3 | RA1.Api | `Microsoft.AspNetCore.Authentication.JwtBearer` 10.x |
| 4 | RA1.McpServer / RA1.Api | `ModelContextProtocol`, `Microsoft.Extensions.AI.OpenAI` |
| 6 | RA1.Wpf | `CommunityToolkit.Mvvm`, `Dirkster.AvalonDock` |
| 7 | RA1.Maui | `CommunityToolkit.Mvvm` |

> Pomelo 9.0.0 solo admite EF Core 9.0.x. Si se mezcla con algún paquete EF Core 10 aparecen los errores NU1107/NU1608.

## Entrega

- Código: este repositorio.
- Vídeo de código: [ver en YouTube](https://www.youtube.com/watch?v=054SxAtlLKw). Transcripción: [`docs/fco_javier_troya_ramon_codigo.txt`](docs/fco_javier_troya_ramon_codigo.txt).
- Vídeo de funcionamiento y su transcripción (`fco_javier_troya_ramon_funcionamiento.txt`): pendientes.
