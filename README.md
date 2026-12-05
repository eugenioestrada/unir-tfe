# Pandorium – Juego social web multi-dispositivo

**Pandorium** es un juego social de salón pensado para grupos de **4 a 16 jugadores** que comparten una misma sala física.

Cada partida se juega con:
- una **pantalla principal** (ordenador o Smart TV con navegador), y  
- los **móviles/tablets** de los jugadores, sin instalación de apps (solo navegador + QR).

El juego plantea **casos o situaciones sociales** en los que los jugadores:
- acusan en secreto a quien creen que encaja mejor en cada caso,
- realizan apuestas sobre qué decidirá la mayoría,
- y resuelven defensas y contraacusaciones.

El sistema asigna **títulos sociales** (insignias) a los jugadores según las decisiones del grupo.  
Un **comentarista automático** basado en IA generativa narra lo que ocurre (acusados, resultados, títulos) sin intervenir en las reglas ni en el resultado del juego.

Este proyecto ha sido desarrollado como parte del Trabajo de Fin de Estudio del Grado en Ingeniería Informática de UNIR.

---

## Características principales

- Party game web **zero-install** (solo navegador y código QR).
- Admite **4–16 jugadores** en la misma sala física.
- Mecánicas pensadas para:
  - generar risas y pequeñas fricciones amistosas,
  - crear "títulos sociales" y running gags para el grupo.
- Arquitectura **.NET 11** con:
  - ASP.NET Core, SignalR, Blazor, EF Core, Aspire.
- Motor de juego **determinista**, desacoplado de la IA.
- Módulo de comentariado con **IA generativa** como capa extra de ambientación.

---

## Topología de red y modelo BYOD

El proyecto está diseñado bajo el concepto **Bring Your Own Device (BYOD)**, aprovechando dispositivos que los jugadores ya poseen y tecnologías web estándar para eliminar barreras de entrada.

```mermaid
graph TB
    subgraph Internet["☁️ Internet"]
        Server["🖥️ Servidor ASP.NET Core<br/>SignalR + Blazor<br/>Puerto 443/HTTPS"]
    end
    
    subgraph SalaFisica["🏠 Sala Física - Mismo Espacio"]
        subgraph PantallaCompartida["📺 Pantalla Compartida"]
            Host["💻 PC / Smart TV<br/>Navegador Web<br/>Vista Host/Tablero<br/>Muestra QR de sala"]
        end
        
        subgraph DispositivosJugadores["📱 Dispositivos Personales (BYOD)"]
            P1["📱 Smartphone 1<br/>Navegador Web"]
            P2["📱 Smartphone 2<br/>Navegador Web"]
            P3["📱 Tablet 1<br/>Navegador Web"]
            P4["📱 Smartphone 3<br/>Navegador Web"]
            PN["📱 ...<br/>Hasta 16 jugadores"]
        end
    end
    
    Server <-->|"WebSocket/SignalR<br/>Sincronización<br/>Tiempo Real"| Host
    Server <-->|"WebSocket/SignalR<br/>Votos, Defensas<br/>Predicciones"| P1
    Server <-->|"WebSocket/SignalR"| P2
    Server <-->|"WebSocket/SignalR"| P3
    Server <-->|"WebSocket/SignalR"| P4
    Server <-->|"WebSocket/SignalR"| PN
    
    Host -.->|"📷 Escaneo QR<br/>URL + RoomCode"| P1
    Host -.->|"📷 Escaneo QR"| P2
    Host -.->|"📷 Escaneo QR"| P3
    Host -.->|"📷 Escaneo QR"| P4
    
    style Server fill:#e8f5e9
    style Host fill:#e1f5ff
    style P1 fill:#fff4e1
    style P2 fill:#fff4e1
    style P3 fill:#fff4e1
    style P4 fill:#fff4e1
    style PN fill:#fff4e1
    style SalaFisica fill:#f5f5f5,stroke:#333,stroke-width:3px,stroke-dasharray: 5 5
```

### Ventajas del modelo BYOD + Tecnologías estándar

| Aspecto | Beneficio |
|---------|-----------|
| **Sin instalación** | Los jugadores solo necesitan un navegador web moderno (Chrome, Safari, Edge, Firefox). No se requiere descarga de apps. |
| **Acceso vía QR** | La pantalla principal muestra un código QR que, al escanearse, abre directamente la sala en el navegador móvil. |
| **Multiplataforma** | Compatible con iOS, Android, Windows, macOS, Linux. Cualquier dispositivo con navegador. |
| **Cero hardware propietario** | No se necesitan mandos, consolas o periféricos específicos. |
| **Escalabilidad** | Soporta 4-16 jugadores simultáneos usando sus propios dispositivos. |
| **Tecnologías web estándar** | HTML5, CSS3, JavaScript/WebAssembly (Blazor), WebSockets (SignalR). |
| **Pantalla compartida flexible** | Puede ser un PC conectado a TV, una Smart TV con navegador, o proyección vía el protocolo de Google Cast. |

### Flujo de conexión

1. **Host** accede a la aplicación web y crea una sala
2. **Servidor** genera un código de sala único y lo muestra como QR en pantalla
3. **Jugadores** escanean el QR con la cámara de sus dispositivos
4. **Navegador móvil** abre automáticamente la URL con el código de sala
5. **Jugador** introduce su alias y se une a la partida
6. **SignalR** mantiene sincronizados en tiempo real todos los dispositivos

---

## Cómo empezar

### Requisitos previos

- SDK de .NET 11
- Git
- Visual Studio o Visual Studio Code (opcional)

### Configuración del entorno de desarrollo

Desde la raíz del repositorio:

```bash
dotnet restore src/GameTribunal.slnx
dotnet run --project src/GameTribunal.Web/GameTribunal.Web.csproj --launch-profile https
```

La aplicación web usa un repositorio en memoria para el desarrollo local; no necesita una base de datos ni migraciones para arrancar. Para orquestar con Aspire 17, usa `dotnet run --project src/GameTribunal.AppHost/GameTribunal.AppHost.csproj`. El AppHost configura un Dev Tunnel con acceso anónimo; usa el proyecto web directamente si solo quieres trabajar en local.

---

## Estructura de la documentación

La documentación del proyecto está organizada de la siguiente manera:

- [`docs/requirements.md`](docs/requirements.md)  
  Requisitos funcionales, no funcionales y casos de uso principales.

- [`docs/design.md`](docs/design.md)  
  Diseño técnico detallado: diagramas de arquitectura, secuencia, modelo de datos (ERD), especificación completa de interfaces SignalR y DTOs.

- [`docs/planning.md`](docs/planning.md)  
  Roadmap, hitos, análisis de riesgos detallado y estrategia completa de pruebas.

- [`docs/architecture.md`](docs/architecture.md)  
  Arquitectura de la solución: proyectos, capas, responsabilidades, flujo de datos, inyección de dependencias y consideraciones de escalabilidad.

- [`docs/game-logic.md`](docs/game-logic.md)  
  Modelo de dominio, fases del juego, reglas completas de votación, defensa, puntuación y títulos sociales.

- [`docs/technology.md`](docs/technology.md)  
  Stack tecnológico (.NET 11, ASP.NET Core, SignalR, Blazor, EF Core), justificación de decisiones y estrategia de validación.

- [`docs/testing.md`](docs/testing.md)  
  Estrategia completa de testing: Unit Tests (xUnit) y UI Tests (Playwright), cobertura, comandos de ejecución y best practices.
- [`docs/ui-design-principles.md`](docs/ui-design-principles.md)  
  Principios del sistema de diseño, componentes disponibles y patrones de UI para vistas de host y jugadores.

---

## Testing

El proyecto utiliza una estrategia de testing en múltiples niveles para garantizar calidad y fiabilidad.

### Unit Tests (~20 tests)
- **Framework**: xUnit + Moq
- **Cobertura**: Domain (Room, Player), Services (RoomService), SignalR
- **Ejecución**: `dotnet test src/GameTribunal.Application.Tests/`

### UI Tests (42 tests)
- **Framework**: Playwright for .NET + xUnit
- **Cobertura**:
  - 11 tests de accesibilidad WCAG AA
  - 10 tests de sistema de diseño
  - 10 tests de responsividad (7 viewports)
  - 11 tests de regresión visual
- **Ejecución**: `dotnet test src/GameTribunal.Web.UI.Tests/`

### Ejecución Completa
```bash
# Todos los tests
dotnet test

# Solo unit tests
dotnet test src/GameTribunal.Application.Tests/

# Solo UI tests (requiere instalación previa de Playwright)
cd src/GameTribunal.Web.UI.Tests
dotnet build
pwsh bin/Debug/net11.0/playwright.ps1 install chromium
dotnet test
```

Para información detallada, consulta [`docs/testing.md`](docs/testing.md).

---

## Estado del proyecto

**Nota:** Este proyecto se encuentra en fase de diseño y planificación. Los siguientes componentes están pendientes de implementación:

- [ ] Modelo de dominio (entidades y motor de juego).
- [ ] Persistencia con EF Core y migraciones iniciales.
- [ ] Hubs de SignalR y contrato de mensajes.
- [ ] Interfaz Blazor (pantalla principal y jugadores).
- [ ] Integración con IA generativa para el comentarista.
- [ ] Pruebas técnicas (unitarias, integración, carga) y pruebas con usuarios.

---

## Licencia

Este proyecto se publica bajo la licencia MIT. Consulta el archivo [LICENSE](license.md) para más detalles.
