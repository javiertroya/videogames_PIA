// Servidor MCP (stdio). La API lo lanza como proceso hijo y le pide ejecutar herramientas
// (contar_juegos, top_juegos, estadisticas_por, buscar_por_nombre, detalle_juego)
// sobre los juegos de PS4 importados de PS4_GamesSales.csv.
//
// Fase 4: instalar el paquete ModelContextProtocol y sustituir este fichero por un host con
//   builder.Services.AddMcpServer().WithStdioServerTransport().WithToolsFromAssembly();
//
// Importante: en un servidor stdio la salida estándar es el canal del protocolo.
// Los logs deben ir a stderr, nunca con Console.WriteLine.

Console.Error.WriteLine("RA1.McpServer: pendiente de implementar en la fase 4.");
