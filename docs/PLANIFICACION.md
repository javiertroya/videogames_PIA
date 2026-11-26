# Planificación Proyecto Final RA1

Actualizado: 26/11/2026 (dataset PS4, flujo Git y tareas con prompts)

## Resumen y decisiones cerradas

Una solución .NET 10 con 9 proyectos: API REST con JWT, dos repositorios intercambiables (DataSet y EF Core + MySQL), un servidor MCP por stdio con enrutado reglas → LLM local, y tres clientes (consola, WPF MDI, MAUI) que solo hablan con la API.

| Decisión | Elección | Motivo |
| --- | --- | --- |
| Plataforma | .NET 10 (LTS) en Visual Studio | .NET 8 deja de tener soporte en noviembre de 2026; .NET 10 es LTS hasta 2028 |
| Proveedor MySQL | Pomelo.EntityFrameworkCore.MySql 9.0.0 con todos los paquetes EF Core fijados en 9.0.x | Pomelo no tiene build para EF Core 10; mezclar versiones da NU1107/NU1608. Alternativa: el fork Microting.EntityFrameworkCore.MySql 10.x |
| Base de datos | MySQL 8.4 en contenedor Docker desde el día 1 | Sirve igual para desarrollo y para el docker-compose opcional |
| MCP | SDK oficial ModelContextProtocol (2.x), transporte stdio | Es el que indica el diagrama del enunciado (MCP client → stdio → MCP server) |
| LLM | Servidor local de LM Studio en http://localhost:1234/v1, API compatible con OpenAI | Se consume desde C# con Microsoft.Extensions.AI + cliente OpenAI cambiando solo la URL |
| Modelo LLM | Uno de 7–9B cuantizado Q4 con soporte de tool calling (familia Qwen3 o Llama 3.1 8B) | La RX 580 tiene 8 GB de VRAM; modelos mayores irán muy lentos |
| MVVM | CommunityToolkit.Mvvm en WPF y MAUI | Menos código repetido en comandos y propiedades |
| CSV | CsvHelper | Lectura asíncrona y mapeo por cabeceras |
| Temática | Ventas de videojuegos de PS4 (fichero PS4_GamesSales.csv del "Video Games Sales Dataset" de sidtwr en Kaggle, 1.034 juegos, 2013–2018) | Variables categóricas (género, editora) y numéricas (ventas por región); fichero pequeño que cabe entero en el DataSet |

Para el enrutador LLM, la API necesita el servidor local de LM Studio (`lms server start`) con el modelo cargado.

## Decisiones tomadas

| Tema | Decisión |
| --- | --- |
| Temática | Ventas de videojuegos de PS4 |
| Dataset | [Video Games Sales Dataset de sidtwr (Kaggle)](https://www.kaggle.com/datasets/sidtwr/videogames-sales-dataset), fichero `PS4_GamesSales.csv`: 1.034 juegos de PS4 (2013–2018) con variables categóricas (género, editora) y numéricas (ventas por región). Ya está en el repositorio en `data/` |
| Calendario | Sin fecha de entrega: se avanza a ritmo propio, fase a fase |
| Datos en memoria | Modo desconectado clásico: DataSet guardado y cargado con `WriteXml`/`ReadXml`; el servidor MCP relee el XML antes de cada consulta |
| MDI en WPF | AvalonDock (Dirkster.AvalonDock) |
| MAUI | Se hace: suma +1 sobre la nota final |

**Repositorio:** [github.com/javiertroya/videogames_PIA](https://github.com/javiertroya/videogames_PIA) (es el enlace que se entrega al profesor).

- [ ] Pendiente con el profesor: duración del vídeo de código (10 o 12 min) y formato de la transcripción (.txt o .pdf). Mientras tanto: 10 min y entregar ambos formatos.

## Arquitectura

```mermaid
flowchart LR
    subgraph Clientes
        C1["Consola<br/>menú de texto"]
        C2["WPF<br/>MDI · master/detail"]
        C3[".NET MAUI<br/>Shell · lazy load"]
    end

    subgraph API["RA1.Api (ASP.NET Core)"]
        AUTH["AuthController<br/>login · registro · emite JWT"]
        CRUD["Videojuegos · Importacion<br/>CRUD paginado · importar CSV"]
        MCPC["McpController + cliente MCP<br/>Enrutador: Reglas → LLM"]
    end

    LM["LM Studio<br/>localhost:1234/v1"]
    MS["RA1.McpServer<br/>5 tools sobre LINQ · stdio"]

    subgraph PERS["Persistencia: IVideojuegoRepositorio (Open/Closed)"]
        DS["Repositorio DataSet<br/>Modo Memoria · memoria.xml"]
        EF["Repositorio EF Core<br/>Modo MySql → MySQL 8.4"]
    end

    CFG["appsettings.json<br/>persistencia · enrutador · JWT · LLM"]

    C1 -- "HTTP + JWT" --> API
    C2 -- "HTTP + JWT" --> API
    C3 -- "HTTP + JWT" --> API
    MCPC -- HTTP --> LM
    MCPC -- stdio --> MS
    API -- "DI según Persistencia:Modo" --> PERS
    MS -- "misma interfaz" --> PERS
    CFG -.-> API
```

Los clientes solo llaman a la API con el token. El servidor MCP usa la misma interfaz de repositorio que la API, y `appsettings.json` decide al arrancar el modo de persistencia y el enrutador.

## Estructura de la solución en Visual Studio

Una solución `RA1.sln` con un proyecto por responsabilidad; los tres clientes comparten `RA1.ClientCore` para no repetir la llamada a la API.

| Proyecto | Tipo / TFM | Contiene | Referencia a |
| --- | --- | --- | --- |
| RA1.Domain | Class library, net10.0 | Entidades (`Videojuego`, `Usuario`), interfaces `IVideojuegoRepositorio`, `IUsuarioRepositorio` | — |
| RA1.Contracts | Class library, net10.0 | DTOs: `VideojuegoDto`, `LoginRequest`, `TokenResponse`, `PaginaDto<T>`, `ConsultaRequest/Response`, `ImportacionResultado` | — |
| RA1.Infrastructure | Class library, net10.0 | `AppDbContext` + migraciones, repositorios DataSet y EF, importador CSV, clases de opciones | Domain |
| RA1.Api | ASP.NET Core Web API, net10.0 | Controladores, JWT, cliente MCP, enrutadores, `Program.cs` con DI | Domain, Contracts, Infrastructure |
| RA1.McpServer | Consola, net10.0 | Servidor MCP stdio y sus herramientas (tools) | Domain, Infrastructure |
| RA1.ClientCore | Class library, net10.0 | `ApiClient` (HttpClient tipado), almacén del token, manejador que añade `Authorization: Bearer` | Contracts |
| RA1.ConsoleApp | Consola, net10.0 | Menú de texto | ClientCore |
| RA1.Wpf | WPF, net10.0-windows | Ventana MDI, Login, Configuración, Master, Detail, Chat | ClientCore |
| RA1.Maui | .NET MAUI, Android + Windows | Shell, Login, Master, Detail, Chat | ClientCore |

Extras en la raíz del repositorio: `Dockerfile`, `docker-compose.yml`, `data/PS4_GamesSales.csv`, `README.md` y un `RA1.Api.http` con las peticiones de prueba.

## Modelo de datos y dataset

Dos entidades: `Videojuego` (una fila de `PS4_GamesSales.csv`) y `Usuario` (login). Todos los juegos son de PS4, así que no hay columna de plataforma; las variables categóricas son el género y la editora.

| Campo de `Videojuego` | Tipo C# | Columna CSV | Tipo de variable |
| --- | --- | --- | --- |
| Id | int | — | Clave (autoincremental en MySQL) |
| Nombre | string (200) | Game | Texto, requerido |
| Anio | int? | Year | Numérica; "N/A" o vacío → null (209 de 1.034 filas) |
| Genero | string (30)? | Genre | **Categórica** (Action, Shooter, Sports…) |
| Editora | string (100)? | Publisher | **Categórica**; vacía en algunas filas |
| VentasNA | decimal(8,2) | North America | Numérica, millones de unidades |
| VentasEU | decimal(8,2) | Europe | Numérica, millones de unidades |
| VentasJP | decimal(8,2) | Japan | Numérica, millones de unidades |
| VentasOtras | decimal(8,2) | Rest of World | Numérica, millones de unidades |
| VentasGlobales | decimal(8,2) | Global | Numérica, millones de unidades |

`Usuario`: Id, NombreUsuario (único), PasswordHash, Rol (`Admin` / `Usuario`), FechaAlta, con `PasswordHasher<Usuario>`; se siembra un `admin` al arrancar.

**Importación.** El CSV está en `data/PS4_GamesSales.csv` y su ruta va en `Importacion:RutaCsv`. CsvHelper lo lee de forma asíncrona con un `ClassMap` que traduce cabeceras. A MySQL se inserta en lotes de 1.000 con `SaveChangesAsync`; con 1.034 filas es casi instantáneo. El fichero tiene tres particularidades:

- **Codificación Mac Roman** (página de códigos 10000), no UTF-8: hay que registrar `CodePagesEncodingProvider` y leer con `Encoding.GetEncoding(10000)`, o "Sébastien Loeb" sale mal. Va en `Importacion:CodigoPaginaCsv`.
- **Fin de línea `\r`** (formato de Mac antiguo). CsvHelper lo admite; se ha comprobado que .NET lee las 1.034 filas.
- **Datos sucios:** año "N/A", editoras vacías y un espacio duro (U+00A0) al final de algunos nombres y editoras. Se convierten a null y se aplica `Trim` incluyendo ese carácter.

- [x] CSV descargado y subido a `data/PS4_GamesSales.csv`
- [ ] Anotar las preguntas de demo que el dataset responde bien (top por región, ventas por género, editora con más ventas, juegos de un año)

## Backend: API REST y JWT

Cuatro controladores y once endpoints; todo salvo login y registro exige `[Authorize]`, y la importación exige rol `Admin`.

| Método | Ruta | Controlador | Auth | Qué hace |
| --- | --- | --- | --- | --- |
| POST | /api/auth/login | Auth | No | Valida usuario y devuelve `{ token, expira }` |
| POST | /api/auth/registro | Auth | No | Crea usuario (botón "Registrarse" del login) |
| GET | /api/videojuegos?pagina=&tamano=&texto= | Videojuegos | Sí | Lista paginada y filtrada (Master) |
| GET | /api/videojuegos/{id} | Videojuegos | Sí | Detalle |
| POST | /api/videojuegos | Videojuegos | Sí | Alta (Detail) |
| PUT | /api/videojuegos/{id} | Videojuegos | Sí | Edición (Detail) |
| DELETE | /api/videojuegos/{id} | Videojuegos | Sí | Borrado (Master) |
| POST | /api/importacion?destino=Memoria\|MySql | Importacion | Admin | Importa el CSV de Kaggle al destino |
| POST | /api/importacion/migrar | Importacion | Admin | Copia lo que hay en memoria a MySQL |
| GET | /api/configuracion | Importacion | Sí | Devuelve modo de persistencia y enrutador activos (para mostrarlos en la GUI) |
| POST | /api/mcp/consulta | Mcp | Sí | Recibe `{ pregunta }`, devuelve `{ respuesta, ruta: "Reglas"\|"LLM" }` |

**JWT.** Paquete `Microsoft.AspNetCore.Authentication.JwtBearer`. Un `TokenService` firma con HMAC-SHA256 e incluye los claims `sub`, `name`, `role` y `exp`. Emisor, audiencia, clave y minutos de validez salen de la sección `Jwt` de appsettings (patrón Options). La clave real va en *user secrets* en desarrollo y en variable de entorno en Docker, no en GitHub.

**Detalles que se notan al corregir:** respuestas 201/204/404/401 correctas, validación de DTOs con DataAnnotations, un middleware de errores que devuelve `ProblemDetails`, y Swagger/Scalar con el botón de autorización Bearer para la demo.

## Persistencia, LINQ, Open/Closed y patrón Options

La API y el servidor MCP dependen solo de `IVideojuegoRepositorio`; añadir una tercera persistencia es crear una clase nueva y registrarla, sin tocar controladores ni herramientas MCP. Eso es lo que hay que enseñar en el vídeo como Open/Closed.

```csharp
public interface IVideojuegoRepositorio
{
    Task<PaginaResultado<Videojuego>> ListarAsync(int pagina, int tamano, string? texto, CancellationToken ct = default);
    Task<Videojuego?> ObtenerAsync(int id, CancellationToken ct = default);
    Task<Videojuego> CrearAsync(Videojuego v, CancellationToken ct = default);
    Task<bool> ActualizarAsync(Videojuego v, CancellationToken ct = default);
    Task<bool> EliminarAsync(int id, CancellationToken ct = default);
    Task<int> InsertarLoteAsync(IEnumerable<Videojuego> lote, CancellationToken ct = default);
    IQueryable<Videojuego> Consultar(); // base LINQ para las herramientas MCP
}
```

| Implementación | Cómo guarda | LINQ |
| --- | --- | --- |
| `DataSetVideojuegoRepositorio` | `DataSet` con `DataTable` "Videojuegos" y "Usuarios"; se persiste en `data/memoria.xml` con `WriteXml`/`ReadXml` (modo desconectado) | LINQ to DataSet: `tabla.AsEnumerable().Where(r => r.Field<string>("Genero") == g)` y proyección a `Videojuego` |
| `EfVideojuegoRepositorio` | `AppDbContext` Code First sobre MySQL; migraciones `Inicial` y las que surjan | LINQ to Entities con `ToListAsync`, `CountAsync`, `AsNoTracking` en lecturas |

**Selección por configuración.** Ambas se registran como servicios con clave (`AddKeyedScoped<IVideojuegoRepositorio, EfVideojuegoRepositorio>("MySql")` y `("Memoria")`). Un registro adicional sin clave resuelve la activa leyendo `IOptions<PersistenciaOptions>.Modo`. El importador pide la del destino elegido por clave. El DataSet se registra como singleton con un `SemaphoreSlim` para escrituras.

**appsettings.json previsto:**

```json
{
  "ConnectionStrings": { "MySql": "Server=localhost;Port=3306;Database=ra1;User=ra1;Password=***" },
  "Persistencia": { "Modo": "MySql", "RutaXmlMemoria": "data/memoria.xml" },
  "Importacion": { "RutaCsv": "data/PS4_GamesSales.csv", "TamanoLote": 1000, "CodigoPaginaCsv": 10000 },
  "Jwt": { "Emisor": "RA1.Api", "Audiencia": "RA1.Clientes", "Clave": "(user-secrets)", "MinutosValidez": 60 },
  "Mcp": { "Enrutador": "Hibrido", "RutaServidor": "../RA1.McpServer/bin/Debug/net10.0/RA1.McpServer.exe" },
  "Llm": { "BaseUrl": "http://localhost:1234/v1", "Modelo": "qwen3-8b", "TimeoutSegundos": 60 }
}
```

Cada sección tiene su clase (`PersistenciaOptions`, `JwtOptions`, `McpOptions`, `LlmOptions`…) registrada con `AddOptions<T>().Bind(...).ValidateDataAnnotations().ValidateOnStart()`, así un valor mal puesto falla al arrancar y no en mitad de la demo. Los clientes guardan la URL de la API en su propio appsettings.

## MCP: servidor, cliente y enrutadores

El cliente MCP vive dentro de la API (detrás de `/api/mcp/consulta`) y lanza `RA1.McpServer` como proceso hijo por stdio; los tres clientes gráficos nunca hablan MCP directamente.

**Herramientas del servidor MCP** (clases con `[McpServerToolType]` y métodos `[McpServerTool]` + `[Description]`, que el LLM lee para elegir):

| Tool | Parámetros | Ejemplo de pregunta |
| --- | --- | --- |
| `contar_juegos` | genero?, editora?, anio? | ¿Cuántos shooters hay? |
| `top_juegos` | n, region (Global/NA/EU/JP/Otras), genero?, anio? | Top 5 en ventas en Japón |
| `estadisticas_por` | agrupar_por (Genero/Editora/Anio), medida (Ventas/Cantidad) | Ventas totales por género |
| `buscar_por_nombre` | texto | ¿Qué juegos de FIFA hay? |
| `detalle_juego` | nombre | ¿Cuánto vendió God of War en Europa? |

Todas usan LINQ sobre `IVideojuegoRepositorio.Consultar()`, así funcionan igual en Memoria y en MySQL.

**Enrutamiento.** `Mcp:Enrutador` en appsettings elige entre `Reglas`, `Llm` o `Hibrido` (por defecto, el que pide el enunciado). Las dos estrategias implementan `IEnrutadorConsultas`; `Hibrido` las encadena.

1. Llega la pregunta a `McpController`.
2. `EnrutadorReglas` la normaliza (minúsculas, sin tildes) y la compara con una lista de reglas: expresión regular → tool + extracción de parámetros. Ejemplo: `^(top|mejores) (\d+)` → `top_juegos(n=$2)`. Si casa, llama a la tool por el cliente MCP y formatea la respuesta con una plantilla. Ruta = "Reglas".
3. Si ninguna regla casa, `EnrutadorLlm` envía la pregunta al LLM de LM Studio con la lista de tools del servidor MCP como funciones (`IChatClient` de Microsoft.Extensions.AI con `UseFunctionInvocation`). El modelo elige tool y argumentos, se ejecuta por MCP y el modelo redacta la respuesta en español. Ruta = "LLM".
4. La respuesta vuelve con el campo `ruta`, que los clientes muestran para que en el vídeo se vea qué mecanismo actuó.

Reglas en un JSON aparte (`reglas.json`) en vez de en código: se amplían sin recompilar y es fácil de enseñar.

- [ ] En LM Studio: descargar un modelo 7–9B con tool calling, cargarlo y arrancar el servidor (`lms server start`)
- [ ] Probar `curl http://localhost:1234/v1/models` antes de escribir código
- [ ] Preparar 8–10 preguntas de demo: la mitad resueltas por reglas, la otra mitad por LLM

## Clientes: consola, WPF y MAUI

Los tres usan el mismo `ApiClient` de `RA1.ClientCore`, así que la lógica de red se escribe una vez y cada cliente solo aporta su interfaz.

| Pantalla / función | Consola | WPF (MDI) | MAUI |
| --- | --- | --- | --- |
| Login + registro | Menú 1, pide usuario y contraseña (oculta) | Ventana modal antes de abrir la MDI | Página inicial; Shell solo se muestra tras login |
| Importar Kaggle | Menú: destino Memoria o MySQL | Pantalla Configuración: dos botones (Memoria / MySQL) + "Migrar memoria → MySQL" + barra de progreso | No pedido |
| Master (listar, borrar) | Tabla paginada en texto | Documento con DataGrid, buscador, paginación, Ver/Editar/Eliminar (como la maqueta 6.2) | CollectionView con buscador; carga por páginas al hacer scroll |
| Detail (alta, edición) | Formulario por preguntas | Documento con formulario y validación; Guardar / Cancelar / Eliminar | Página de detalle al tocar un elemento (maqueta 6.3) |
| Chat MCP | Bucle pregunta/respuesta | Documento Chatbot (maqueta 6.4) con historial | Página Chat con historial |
| Navegación | Menú numérico | Menú superior que abre documentos dentro de la ventana principal | Shell con menú lateral o pestañas |

**WPF.** MVVM con CommunityToolkit.Mvvm; cada documento MDI es una vista + ViewModel. Master y Detail se comunican por mensajes (`WeakReferenceMessenger`) para refrescar la lista al guardar. La barra de estado muestra usuario, modo de persistencia y enrutador activos.

**MAUI.** Destinos: Windows (rápido para desarrollar) y Android (para el vídeo). Desde el emulador Android la API se alcanza en `10.0.2.2`, no en `localhost`, y hay que permitir tráfico HTTP sin cifrar en desarrollo. El token se guarda en `SecureStorage`.

**Asíncrono en todos.** Ninguna llamada bloquea: comandos `AsyncRelayCommand`, indicador de carga (`IsBusy`), `CancellationToken` al salir de la pantalla, y nunca `.Result` ni `.Wait()`. En MAUI, carga diferida con `RemainingItemsThreshold` + páginas de 50 registros (es el Lazy Loading que sugiere el enunciado). En la API, todo `async` hasta EF (`ToListAsync`) y el CSV (`GetRecordsAsync`).

## Docker (opcional, sube nota)

Vale la pena porque MySQL ya va en contenedor desde el principio; el extra es contenerizar la API.

- **Dockerfile** multi-etapa (sdk:10.0 para compilar, aspnet:10.0 para ejecutar). Debe publicar también `RA1.McpServer` dentro de la misma imagen, porque la API lo lanza por stdio; `Mcp:RutaServidor` apunta a esa ruta.
- **docker-compose.yml** con dos servicios: `mysql` (mysql:8.4, volumen persistente, healthcheck) y `api` (depends_on con `condition: service_healthy`, puerto 8080 publicado como 5080).
- La configuración se sobreescribe con variables de entorno: `ConnectionStrings__MySql=Server=mysql;...`, `Jwt__Clave`, `Llm__BaseUrl=http://host.docker.internal:1234/v1` (el LLM sigue en el PC).
- Al arrancar, la API aplica migraciones con `Database.MigrateAsync()` para que la base exista sin pasos manuales.
- Prueba de aceptación: `docker compose up`, login desde WPF contra `http://localhost:5080`, CRUD y una consulta MCP.

## Fases de trabajo

Diez fases en orden de dependencia, unos 18–22 días de trabajo en total; sin fecha límite: se avanza a ritmo propio. Cada fase termina con un commit etiquetado en GitHub.

| # | Fase | Terminada cuando… | Días (estim.) |
| --- | --- | --- | --- |
| 0 | Preparación: repo GitHub (creado), solución con los 9 proyectos, MySQL en Docker, LM Studio sirviendo, CSV en `data/` | La solución compila, `docker ps` muestra MySQL y `curl :1234/v1/models` responde | 1 |
| 1 | Dominio e infraestructura: entidades, interfaz, repositorio EF + migración, repositorio DataSet + XML, opciones | Un test o consola de prueba hace CRUD en ambos repositorios cambiando solo `Persistencia:Modo` | 3 |
| 2 | Importación CSV y migración memoria → MySQL | Se importan los 1.034 juegos a cada destino y se informa de insertadas/descartadas | 1–2 |
| 3 | API + JWT: controladores, TokenService, Swagger, `.http` de pruebas | Sin token devuelve 401; con token, CRUD e importación funcionan desde Swagger | 2–3 |
| 4 | MCP: servidor con 5 tools, cliente en la API, enrutador de reglas, enrutador LLM, modo híbrido | Las preguntas de demo devuelven respuesta correcta y la ruta esperada en los tres modos | 3–4 |
| 5 | ClientCore + consola | Todas las opciones del menú funcionan de punta a punta | 1–2 |
| 6 | WPF MDI: login, configuración, master, detail, chat | Varias ventanas abiertas a la vez, la UI no se congela durante importación ni consultas LLM | 3–4 |
| 7 | MAUI: Shell, login, master con carga diferida, detail, chat | Funciona en Windows y en el emulador Android | 2–3 |
| 8 | Docker (opcional) + README | `docker compose up` deja la API y MySQL listos y los clientes conectan | 1 |
| 9 | Vídeos y transcripciones | Ver la sección de entrega | 1–2 |

Orden pensado para que lo que puntúa más (API, persistencia, MCP: 6 de 10 puntos) esté terminado antes de empezar con las interfaces. MAUI suma +1 sobre la nota final, así que va completo; Docker es el único extra opcional.

## Reparto del trabajo (3 personas)

Cada persona es dueña de una capa completa y de los bloques de la rúbrica que le corresponden. Las tres pueden empezar el mismo día porque las interfaces de `RA1.Domain` y los DTOs de `RA1.Contracts` ya están en el repositorio y hacen de contrato entre capas.

| | A · Javier Morales · Datos y persistencia | B · Javier Troya · API, seguridad y MCP | C · Eduardo Ortiz · Clientes |
| --- | --- | --- | --- |
| Proyectos | RA1.Domain, RA1.Infrastructure, RA1.ConsoleApp, Docker | RA1.Api, RA1.McpServer | RA1.ClientCore, RA1.Wpf, RA1.Maui |
| Fases | 1, 2, 5 (consola), 8 | 3, 4 | 5 (ClientCore), 6, 7 |
| Bloques de la rúbrica | 2. Persistencia (2 pt) | 1. API y JWT (2 pt) + 3. MCP (2 pt) | 4. Interfaces (3 pt + 1 MAUI) |
| Tareas | Repositorio EF Core + migraciones; repositorio DataSet + XML (modo desconectado); LINQ en ambos; importador CSV + migración memoria → MySQL; registro con servicios con clave; cliente de consola; Dockerfile y docker-compose | Controladores Auth, Videojuegos, Importacion y Mcp; JWT y `TokenService`; registro/login con `PasswordHasher`; Swagger y `.http`; servidor MCP con las 5 tools; cliente MCP; enrutador de reglas, enrutador LLM y modo híbrido; LM Studio | `ApiClient` + token; WPF MDI con AvalonDock (Login, Configuración, Master, Detail, Chat); MAUI (Shell, Login, Master con carga diferida, Detail, Chat); MVVM con CommunityToolkit |
| Mientras espera a otro | Pruebas con un proyecto de consola o tests contra los dos repositorios | Repositorio falso en memoria (lista de 20 juegos) que implementa `IVideojuegoRepositorio` | Un `ApiClient` simulado que devuelve datos fijos, para avanzar pantallas sin API |

**Rendimiento (bloque 5, 1 pt)** es de todos: cada uno se encarga de que su parte sea asíncrona de punta a punta (EF y CSV en A, controladores y MCP en B, UI sin bloqueos y carga diferida en C).

**Hitos de integración** (se prueban juntos antes de seguir):

1. Contratos cerrados: cualquier cambio en `RA1.Domain` o `RA1.Contracts` se acuerda entre los tres antes de subirlo.
2. API con login y CRUD sobre persistencia real (A + B).
3. WPF hace login y CRUD contra la API real (B + C).
4. Chat MCP de punta a punta en WPF y MAUI, por reglas y por LLM (todos).
5. Docker, README y vídeos.

**Forma de trabajar en GitHub:** una rama por tarea (`a/persistencia-ef`, `b/jwt`, `c/wpf-master`…), pull request a `main` revisado por otra persona y `main` siempre compilando. Nadie sube directamente a `main`.

**Vídeos:** en el de código (10 min), unos 3 minutos por persona explicando su capa en el orden de la rúbrica. El de funcionamiento lo graba una persona con el guion acordado. Cada uno escribe la transcripción de su parte y se unen en los dos ficheros de entrega.

- [x] Nombres asignados: A = Javier Morales, B = Javier Troya, C = Eduardo Ortiz
- [ ] Dar acceso de escritura al repositorio a los otros dos (GitHub → Settings → Collaborators)
- [ ] Confirmar con el profesor cómo se entrega un trabajo en grupo (nombres de ficheros y si cada uno entrega)

## Flujo de trabajo con Git

Una rama corta por tarea, nunca una rama fija por persona: así cada cambio llega a `main` en días y los demás pueden usarlo enseguida. `main` está protegida y solo recibe cambios por pull request revisado.

**Nombres de rama:** inicial de la persona + tarea, en minúsculas y con guiones: `a/repositorio-ef`, `b/jwt-auth`, `c/wpf-login`. Las ramas de cada persona están en el apartado siguiente.

**Ciclo de cada tarea:**

1. Partir de `main` actualizada: `git checkout main` y `git pull`.
2. Crear la rama: `git checkout -b b/jwt-auth`.
3. Trabajar en pasos pequeños. Al acabar cada paso: compilar (Ctrl+Mayús+B), probar y hacer commit con un mensaje que diga qué cambia (`Añade TokenService con HMAC-SHA256`).
4. Subir la rama: `git push -u origin b/jwt-auth` la primera vez, `git push` las siguientes.
5. Si la tarea dura más de un día, traer lo nuevo de `main` antes de seguir: `git fetch origin` y `git merge origin/main`.
6. En GitHub, abrir un pull request de la rama hacia `main` y explicar en dos líneas qué hace y cómo probarlo.
7. Otra persona lo revisa: que compile, que haga lo que dice y que no toque código de otra capa sin avisar. Si hay cambios que pedir, se comentan en el PR y se suben a la misma rama.
8. Con la aprobación se hace *Merge* y se borra la rama (GitHub ofrece el botón). La siguiente tarea vuelve al paso 1.

**Reglas:**
- Nadie hace push directo a `main`. En GitHub: *Settings → Branches → Add branch ruleset* para `main` con *Require a pull request before merging* y 1 aprobación.
- Cambios en `RA1.Domain` o `RA1.Contracts` (el contrato entre capas): se avisa a los otros dos antes de abrir el PR.
- Nunca se suben `bin/`, `obj/`, `.vs/`, la clave JWT ni contraseñas: el `.gitignore` ya los excluye y los secretos van en *user secrets*.
- Si al hacer merge salen conflictos en un fichero de otra persona, se resuelven con esa persona, no a ciegas.

## Tareas paso a paso con prompts para la IA

Cada tarea está partida en pasos pequeños; cada paso es un commit y trae un prompt listo para pegar en un asistente de IA. Los pasos sin prompt son comandos o comprobaciones que se hacen a mano.

**Cómo usar los prompts:**

1. Al abrir una conversación nueva con la IA, pega primero el **prompt de contexto** de abajo.
2. Pega el prompt del paso y, debajo, el contenido de los ficheros que el prompt menciona (la IA no ve vuestro repositorio).
3. Revisa lo que devuelve antes de copiarlo: compila, pruébalo y entiéndelo. En el vídeo cada uno explica su código, y el profesor puede preguntar por cualquier línea.
4. Si da un error, pégale el mensaje exacto de Visual Studio en la misma conversación.

Antes de empezar, confirmad con el profesor las normas del curso sobre el uso de IA en este proyecto.

**Prompt de contexto (pegar siempre primero):**

```text
Trabajo en un proyecto de clase en C# con .NET 10 y Visual Studio. Solución RA1.sln con estos proyectos:
- RA1.Domain: entidades Videojuego (Id, Nombre, Anio?, Genero?, Editora?, VentasNA, VentasEU, VentasJP, VentasOtras, VentasGlobales; ventas decimal en millones) y Usuario (Id, NombreUsuario, PasswordHash, Rol, FechaAlta); interfaces IVideojuegoRepositorio e IUsuarioRepositorio; record PaginaResultado<T>.
- RA1.Contracts: DTOs compartidos (VideojuegoDto, LoginRequest, RegistroRequest, TokenResponse, PaginaDto<T>, DestinoImportacion, ImportacionResultado, ConfiguracionDto, ConsultaRequest, ConsultaResponse).
- RA1.Infrastructure: persistencia (EF Core 9 + Pomelo MySQL y DataSet en memoria guardado en XML), importador CSV y clases Options (PersistenciaOptions, ImportacionOptions, JwtOptions, McpOptions, LlmOptions).
- RA1.Api: ASP.NET Core Web API con controladores, JWT y cliente MCP.
- RA1.McpServer: servidor MCP por stdio (SDK ModelContextProtocol).
- RA1.ClientCore: ApiClient compartido por los clientes. RA1.ConsoleApp, RA1.Wpf (MVVM con CommunityToolkit.Mvvm y AvalonDock) y RA1.Maui.
Datos: data/PS4_GamesSales.csv, codificación Mac Roman (página 10000), fin de línea \r, columnas Game, Year, Genre, Publisher, North America, Europe, Japan, Rest of World, Global.
Normas: todo asíncrono con async/await y CancellationToken; nada de .Result ni .Wait(); configuración con el patrón Options; nombres y comentarios en español. Dame código completo de cada fichero y dime en qué ruta va.
```

### A · Javier Morales · Datos y persistencia

**Rama `a/repositorio-ef`**

1. **Paquetes.** Sin prompt. En RA1.Infrastructure: `Pomelo.EntityFrameworkCore.MySql` 9.0.0 y `Microsoft.EntityFrameworkCore` 9.0.x. En RA1.Api: `Microsoft.EntityFrameworkCore.Design` 9.0.x. Todos los de EF Core en la misma 9.0.x.
2. **AppDbContext.** Prompt: «Crea RA1.Infrastructure/Datos/AppDbContext.cs, un DbContext de EF Core 9 con DbSet<Videojuego> y DbSet<Usuario>. Configura con Fluent API en OnModelCreating: Nombre requerido de 200, Genero 30, Editora 100, ventas decimal(8,2), NombreUsuario único de 50 y Rol de 20. Te pego Videojuego.cs y Usuario.cs.»
3. **Registro y migración.** Prompt: «Crea en RA1.Infrastructure un método de extensión AddPersistencia(this IServiceCollection services, IConfiguration config) que registre AppDbContext con Pomelo usando la cadena ConnectionStrings:MySql y MySqlServerVersion 8.4. Dime cómo llamarlo desde Program.cs de RA1.Api y los comandos dotnet ef para crear la migración Inicial y aplicarla.» Después, crear la migración y comprobar en MySQL que existen las tablas.
4. **Repositorios EF.** Prompt: «Implementa EfVideojuegoRepositorio : IVideojuegoRepositorio con AppDbContext. ListarAsync pagina con Skip/Take y filtra el texto en Nombre, Genero o Editora; las lecturas usan AsNoTracking; InsertarLoteAsync hace AddRange y SaveChangesAsync; Consultar() devuelve un IQueryable con AsNoTracking. Implementa también EfUsuarioRepositorio : IUsuarioRepositorio. Te pego las dos interfaces y PaginaResultado.»

**Rama `a/repositorio-dataset`**

5. **Almacén DataSet.** Prompt: «Crea RA1.Infrastructure/Memoria/AlmacenDataSet.cs, pensado como singleton: un DataSet con las DataTable Videojuegos y Usuarios, con las mismas columnas que las entidades e Id autoincremental. Métodos CargarAsync y GuardarAsync que usen ReadXml y WriteXml con XmlWriteMode.WriteSchema en la ruta de PersistenciaOptions.RutaXmlMemoria; al guardar, escribe en un fichero temporal y renómbralo al terminar. Protege las escrituras con un SemaphoreSlim.»
6. **Repositorios DataSet.** Prompt: «Implementa DataSetVideojuegoRepositorio : IVideojuegoRepositorio y DataSetUsuarioRepositorio : IUsuarioRepositorio sobre AlmacenDataSet, usando LINQ to DataSet (AsEnumerable, Field<T>) y proyectando las DataRow a las entidades. Cada operación que modifica datos llama a GuardarAsync. Consultar() devuelve las filas proyectadas con AsQueryable().»
7. **Selección por configuración (Open/Closed).** Prompt: «Amplía AddPersistencia para registrar las dos implementaciones de IVideojuegoRepositorio como servicios con clave ("MySql" y "Memoria") con AddKeyedScoped, y además un IVideojuegoRepositorio sin clave que devuelva la implementación indicada en PersistenciaOptions.Modo. Haz lo mismo con IUsuarioRepositorio.»
8. **Prueba.** Sin prompt. Con un proyecto de consola temporal o tests, crear, leer, editar y borrar un juego en los dos modos cambiando solo `Persistencia:Modo`.

**Rama `a/importacion-csv`**

9. **Lector del CSV.** Prompt: «Con CsvHelper, crea en RA1.Infrastructure/Importacion un LectorCsvVideojuegos con un ClassMap que mapee Game, Year, Genre, Publisher, North America, Europe, Japan, Rest of World y Global a Videojuego. El fichero está en Mac Roman: registra CodePagesEncodingProvider y lee con Encoding.GetEncoding(ImportacionOptions.CodigoPaginaCsv). Las líneas terminan en \r. Convierte "N/A" y vacíos en null, recorta los textos incluido el espacio duro U+00A0, y descarta filas sin nombre. Devuelve la lista de juegos y el número de filas descartadas, todo asíncrono.»
10. **Servicio de importación.** Prompt: «Crea ServicioImportacion con ImportarAsync(DestinoImportacion destino, CancellationToken ct), que lee el CSV con LectorCsvVideojuegos, pide el repositorio del destino con [FromKeyedServices] o IServiceProvider.GetRequiredKeyedService, inserta en lotes de ImportacionOptions.TamanoLote y devuelve ImportacionResultado con insertadas, descartadas y duración. Añade MigrarMemoriaAMySqlAsync, que copia todos los juegos del repositorio "Memoria" al "MySql".»

**Rama `a/consola`** (cuando exista `RA1.ClientCore`)

11. **Menú de consola.** Prompt: «Escribe Program.cs de RA1.ConsoleApp con un menú: 1 iniciar sesión (contraseña oculta), 2 importar a Memoria o MySQL, 3 listar con paginación, 4 alta, 5 editar, 6 borrar, 7 preguntar al chat MCP, 0 salir. Usa IApiClient de RA1.ClientCore, todo con async/await, y muestra los errores de la API sin cerrar el programa. Te pego IApiClient.»

**Rama `a/docker`** (opcional, al final)

12. **Dockerfile.** Prompt: «Escribe un Dockerfile multietapa para RA1.Api (.NET 10: sdk para compilar, aspnet para ejecutar) que publique también RA1.McpServer dentro de la misma imagen, porque la API lo lanza como proceso hijo por stdio. Indica qué valor debe tener Mcp:RutaServidor dentro del contenedor.»
13. **docker-compose.** Prompt: «Amplía este docker-compose.yml con un servicio api que dependa de mysql con condition: service_healthy, publique el puerto 8080 como 5080 y reciba por variables de entorno ConnectionStrings__MySql, Jwt__Clave y Llm__BaseUrl=http://host.docker.internal:1234/v1. Te pego el docker-compose actual.»

### B · Javier Troya · API, seguridad y MCP

**Rama `b/api-base`**

1. **Repositorio falso.** Prompt: «Crea en RA1.Api/Desarrollo un RepositorioFalsoVideojuegos : IVideojuegoRepositorio en memoria con 20 juegos de PS4 inventados, para poder probar la API antes de que exista la persistencia real. Te pego IVideojuegoRepositorio y Videojuego.»
2. **Errores y documentación.** Prompt: «Configura en Program.cs de RA1.Api: AddProblemDetails, un manejador global de excepciones que devuelva ProblemDetails, y OpenAPI con Scalar (o Swagger) con esquema de seguridad Bearer para probar con token. Te pego Program.cs.»

**Rama `b/jwt-auth`**

3. **TokenService.** Prompt: «Crea RA1.Api/Seguridad/TokenService.cs que genere un JWT firmado con HMAC-SHA256 con los claims sub, name y role, usando IOptions<JwtOptions> (Emisor, Audiencia, Clave, MinutosValidez). Devuelve TokenResponse. Registra JwtOptions con Bind, ValidateDataAnnotations y ValidateOnStart. Te pego JwtOptions y TokenResponse.»
4. **Autenticación.** Prompt: «Configura AddAuthentication con JwtBearer validando emisor, audiencia, firma y caducidad con los valores de JwtOptions, y AddAuthorization con una política "Admin". Dime cómo guardar Jwt:Clave en user-secrets.»
5. **AuthController.** Prompt: «Crea AuthController con POST api/auth/login y POST api/auth/registro usando IUsuarioRepositorio, PasswordHasher<Usuario> y TokenService. Login devuelve 401 si las credenciales no son válidas; registro devuelve 409 si el usuario existe. Añade al arranque la siembra de un usuario admin con rol Admin si no existe.»

**Rama `b/crud-videojuegos`**

6. **Mapeo.** Prompt: «Crea métodos de extensión ADto() y AEntidad() entre Videojuego y VideojuegoDto, y de PaginaResultado<Videojuego> a PaginaDto<VideojuegoDto>.»
7. **VideojuegosController.** Prompt: «Crea VideojuegosController con [Authorize]: GET api/videojuegos?pagina&tamano&texto paginado, GET {id}, POST, PUT {id} y DELETE {id}, usando IVideojuegoRepositorio y los DTOs. Respuestas 200, 201 con CreatedAtAction, 204, 400 y 404 correctas, y CancellationToken en todas las acciones.»
8. **Importación y configuración.** Prompt: «Crea ImportacionController: POST api/importacion?destino=Memoria|MySql y POST api/importacion/migrar, solo para rol Admin, que llaman a ServicioImportacion; y GET api/configuracion para cualquier usuario autenticado, que devuelve ConfiguracionDto con el modo de persistencia y el enrutador activos.»
9. **Pruebas .http.** Prompt: «Amplía RA1.Api.http con peticiones de login que guarden el token en una variable y lo usen en todas las demás: CRUD completo, importación, configuración y consulta MCP. Te pego el fichero actual.»

**Rama `b/mcp-servidor`**

10. **Host stdio.** Sin prompt previo: instalar `ModelContextProtocol` en RA1.McpServer. Prompt: «Escribe Program.cs de RA1.McpServer con Host.CreateApplicationBuilder, AddMcpServer().WithStdioServerTransport().WithToolsFromAssembly(), logs solo a stderr, lectura de appsettings y registro de AddPersistencia de RA1.Infrastructure para resolver IVideojuegoRepositorio según Persistencia:Modo. En modo Memoria, el XML se recarga antes de cada consulta.»
11. **Herramientas.** Prompt: «Crea HerramientasVideojuegos con [McpServerToolType] y cinco métodos [McpServerTool] con [Description] en español, todos con LINQ sobre IVideojuegoRepositorio.Consultar(): contar_juegos(genero?, editora?, anio?), top_juegos(n, region Global/NA/EU/JP/Otras, genero?, anio?), estadisticas_por(agrupar_por Genero/Editora/Anio, medida Ventas/Cantidad), buscar_por_nombre(texto) y detalle_juego(nombre). Devuelven texto o JSON corto.»

**Rama `b/mcp-cliente`**

12. **Cliente MCP.** Prompt: «Crea en RA1.Api un servicio singleton ClienteMcp que arranque RA1.McpServer como proceso hijo con StdioClientTransport usando McpOptions.RutaServidor, mantenga la sesión abierta, liste las herramientas y tenga un método LlamarHerramientaAsync(nombre, argumentos). Debe cerrarse limpio al parar la API.»
13. **Enrutador de reglas.** Prompt: «Crea la interfaz IEnrutadorConsultas con Task<ConsultaResponse> ResolverAsync(string pregunta, CancellationToken ct) y una implementación EnrutadorReglas que lea reglas.json (expresión regular → herramienta + parámetros por grupos), normalice la pregunta (minúsculas, sin tildes), llame a la herramienta por ClienteMcp y formatee la respuesta. Devuelve null si ninguna regla casa. Incluye un reglas.json con ocho reglas para las preguntas típicas.»
14. **Enrutador LLM.** Prompt: «Crea EnrutadorLlm : IEnrutadorConsultas que use IChatClient de Microsoft.Extensions.AI con el cliente OpenAI apuntando a LlmOptions.BaseUrl (LM Studio, http://localhost:1234/v1) y LlmOptions.Modelo, con UseFunctionInvocation y las herramientas del servidor MCP como funciones. Prompt de sistema corto en español. Timeout de LlmOptions.TimeoutSegundos. Devuelve ConsultaResponse con Ruta = "LLM".»
15. **Híbrido y controlador.** Prompt: «Crea EnrutadorHibrido, que prueba primero EnrutadorReglas y si devuelve null usa EnrutadorLlm, y registra en DI el IEnrutadorConsultas que indique McpOptions.Enrutador (Reglas, Llm o Hibrido). Crea McpController con [Authorize] y POST api/mcp/consulta que recibe ConsultaRequest y devuelve ConsultaResponse.»

### C · Eduardo Ortiz · Clientes

**Rama `c/clientcore`**

1. **ApiClient.** Prompt: «En RA1.ClientCore crea la interfaz IApiClient y su implementación ApiClient con HttpClient tipado: LoginAsync, RegistroAsync, ListarAsync(pagina, tamano, texto), ObtenerAsync, CrearAsync, ActualizarAsync, EliminarAsync, ImportarAsync(destino), MigrarAsync, ObtenerConfiguracionAsync y ConsultarAsync(pregunta). Usa System.Net.Http.Json y los DTOs de RA1.Contracts. Crea también un AlmacenToken y un DelegatingHandler que añada Authorization: Bearer. Te pego Dtos.cs.»
2. **Cliente simulado.** Prompt: «Crea ApiClientSimulado : IApiClient con 30 juegos fijos en memoria y retardos de 300 ms, para desarrollar las pantallas sin la API real.»

**Rama `c/wpf-base`**

3. **Base WPF.** Sin prompt previo: instalar `CommunityToolkit.Mvvm` y `Dirkster.AvalonDock` en RA1.Wpf. Prompt: «Configura RA1.Wpf con Microsoft.Extensions.Hosting y DI en App.xaml.cs (IApiClient, ViewModels, ventanas). MainWindow con menú superior (Configuración, Videojuegos, Chat, Salir) y un DockingManager de AvalonDock donde cada opción del menú abre un documento. Barra de estado con usuario, modo de persistencia y enrutador.»
4. **Login.** Prompt: «Crea LoginWindow modal con LoginViewModel (CommunityToolkit.Mvvm, AsyncRelayCommand): usuario, contraseña con PasswordBox, botones Entrar y Registrarse, indicador de carga y mensaje de error. Se muestra antes de MainWindow y solo la abre si el login va bien.»

**Rama `c/wpf-master-detail`**

5. **Master.** Prompt: «Crea el documento MasterVideojuegos (UserControl + MasterViewModel) con DataGrid de solo lectura, cuadro de búsqueda, paginación anterior/siguiente, botones Ver, Editar y Eliminar con confirmación. Carga asíncrona con IsBusy y sin bloquear la interfaz.»
6. **Detail.** Prompt: «Crea el documento DetailVideojuego (UserControl + DetailViewModel) con formulario para todos los campos de VideojuegoDto, validación con ObservableValidator, y botones Guardar, Cancelar y Eliminar. Al guardar envía un mensaje con WeakReferenceMessenger para que el Master se refresque.»

**Rama `c/wpf-config-chat`**

7. **Configuración.** Prompt: «Crea el documento Configuracion con botones Importar a memoria, Importar a MySQL y Migrar memoria → MySQL, barra de progreso indeterminada mientras dura y un resumen con ImportacionResultado. Muestra el modo y el enrutador activos con ObtenerConfiguracionAsync.»
8. **Chat.** Prompt: «Crea el documento Chat con historial de mensajes (ItemsControl), caja de texto y botón Enviar. Cada respuesta muestra un distintivo "Reglas" o "LLM" según ConsultaResponse.Ruta. Mientras espera, un indicador de escribiendo; la interfaz no se bloquea aunque el LLM tarde.»

**Rama `c/maui`**

9. **Base MAUI.** Sin prompt previo: instalar `CommunityToolkit.Mvvm` en RA1.Maui. Prompt: «Configura MauiProgram.cs con DI de IApiClient (URL http://10.0.2.2:5078 en Android y http://localhost:5078 en Windows), ViewModels y páginas. AppShell con pestañas Videojuegos y Chat que solo se muestra tras el login. LoginPage con LoginViewModel; el token se guarda en SecureStorage.»
10. **Master con carga diferida.** Prompt: «Crea MasterPage con CollectionView, SearchBar y carga diferida: páginas de 50 con RemainingItemsThreshold y RemainingItemsThresholdReachedCommand. Deslizar o mantener pulsado para eliminar. Al tocar un juego navega a DetailPage pasando el id.»
11. **Detail.** Prompt: «Crea DetailPage con DetailViewModel ([QueryProperty] para el id) que carga el juego, permite editar y guardar, y también sirve para dar de alta uno nuevo.»
12. **Chat.** Prompt: «Crea ChatPage con CollectionView de mensajes, Entry y botón Enviar, mostrando la ruta (Reglas o LLM) de cada respuesta.»
13. **Android.** Prompt: «Dime cómo permitir tráfico HTTP sin cifrar hacia 10.0.2.2 solo en Debug en una app .NET MAUI para Android (network_security_config o UsesCleartextTraffic) y cómo probarla en el emulador contra la API que corre en Windows.»

## Entrega, rúbrica y checklist

Sin transcripción del vídeo no se corrige, así que los vídeos se graban con guion y la transcripción se prepara a la vez.

| Bloque de la rúbrica | Puntos | Dónde se demuestra |
| --- | --- | --- |
| 1. API REST y JWT | 2 | Swagger + 401 sin token; `TokenService`; login en los tres clientes |
| 2. Persistencia | 2 | `IVideojuegoRepositorio`, dos implementaciones, servicios con clave, appsettings + Options, consultas LINQ en ambas |
| 3. Protocolo MCP | 2 | Servidor stdio, tools, `EnrutadorReglas`, `EnrutadorLlm`, campo `ruta` visible en el chat |
| 4. Interfaces gráficas | 3 (+1 sobre la nota final por MAUI) | Consola, WPF MDI, MAUI |
| 5. Rendimiento | 1 | `async/await` de punta a punta, UI que no se congela, carga diferida en MAUI |

**Ficheros de entrega** (formato `nombre_apellido1_apellido2`):

- [ ] Enlace al repositorio de GitHub (público o con acceso para el profesor)
- [ ] Vídeo de código, máximo 10 min, en YouTube (oculto): recorrer los 5 bloques en el orden de la rúbrica
- [ ] `fco_javier_troya_ramon_codigo.txt` (+ .pdf) con su transcripción
- [ ] Vídeo de funcionamiento, 5 min, en YouTube: login → importar → CRUD en WPF → cambio de persistencia → chat con una pregunta por reglas y otra por LLM → MAUI → consola
- [ ] `fco_javier_troya_ramon_funcionamiento.txt` (+ .pdf) con su transcripción

**Checklist del enunciado** (repasar antes de entregar):

- [ ] API REST con login y JWT; acceso desde los clientes
- [ ] Dos modos de persistencia, LINQ y configuración inicial
- [ ] Importación funcional del dataset de Kaggle desde la aplicación
- [ ] Cliente y servidor MCP con reglas primero y LLM como alternativa
- [ ] Consola, WPF y .NET MAUI en proyectos independientes
- [ ] async/await para evitar bloqueos de la interfaz
- [ ] Código, vídeos y transcripciones

## Riesgos y mitigaciones

El riesgo mayor es el LLM local: lento en la RX 580 y poco fiable eligiendo tools si el modelo es pequeño.

| Riesgo | Efecto | Mitigación |
| --- | --- | --- |
| LLM lento o que no llama bien a las tools | Consultas de 30 s+ o respuestas inventadas | Modelo 7–9B Q4 con tool calling; prompt de sistema corto con las tools; timeout configurable; las preguntas de demo se ensayan antes de grabar |
| CSV en Mac Roman con fin de línea \r, años "N/A", editoras vacías y espacios duros | Errores de conversión al importar | `ClassMap` con conversores a null, lectura con Encoding.GetEncoding(10000), Trim de espacios duros y recuento de filas descartadas |
| Versiones EF Core 10 vs Pomelo 9 | Errores NU1107/NU1608 al restaurar paquetes | Fijar todos los paquetes EF Core en 9.0.x desde el día 1, o usar el fork Microting 10.x |
| XML del DataSet escrito mientras el servidor MCP lo lee | Lectura de un fichero a medias | Escribir a un temporal y renombrar al terminar; el servidor MCP reintenta una vez si falla la lectura |
| AvalonDock en .NET 10 | Algo de configuración inicial | Probarlo en la fase 0 con un documento vacío antes de construir las pantallas |
| MAUI en Android no alcanza la API | La demo de MAUI falla | URL `10.0.2.2` en el emulador y HTTP permitido en desarrollo; probar en la fase 7, no al final |
| Clave JWT o contraseñas subidas a GitHub | Exposición de secretos | user-secrets en desarrollo, variables de entorno en Docker, `.gitignore` revisado |
| Vídeo de código de más de 10 min | Penalización o no corrección | Guion por bloques de la rúbrica, unos 2 min por bloque |
