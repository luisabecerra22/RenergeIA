# Guía de Desarrollo — RenergeIA

> Documento de referencia completo del proceso de construcción de la plataforma RenergeIA.
> Audiencia: equipo interno de Renergeia S.A.S. / desarrolladores que incorporen el proyecto.
> Última actualización: **29 de noviembre de 2026 — Secciones 37–43 (Compromisos, Helvis, Centro de control, Usuarios y permisos, Respaldos, C3 · Avance de facturación, documentación generada) y sección 44: ESTADO ACTUAL Y PENDIENTES**

---

## Tabla de contenido

1. [Contexto del proyecto](#1-contexto-del-proyecto)
2. [Visión general de la arquitectura](#2-visión-general-de-la-arquitectura)
3. [Stack tecnológico](#3-stack-tecnológico)
4. [Estructura de la solución](#4-estructura-de-la-solución)
5. [Preparación del entorno de desarrollo](#5-preparación-del-entorno-de-desarrollo)
6. [Etapa 1 — Creación de la solución y proyectos](#etapa-1--creación-de-la-solución-y-proyectos)
7. [Etapa 2 — Modelo de datos (Core)](#etapa-2--modelo-de-datos-core)
8. [Etapa 3 — Infraestructura, EF Core e Identity](#etapa-3--infraestructura-ef-core-e-identity)
9. [Etapa 4 — Autenticación y roles RBAC](#etapa-4--autenticación-y-roles-rbac)
10. [Etapa 5 — Módulo de Proyectos](#etapa-5--módulo-de-proyectos)
11. [Etapa 6 — Módulo WBS (Work Breakdown Structure)](#etapa-6--módulo-wbs-work-breakdown-structure)
12. [Etapa 7 — Módulo de Informe Diario](#etapa-7--módulo-de-informe-diario)
13. [Etapa 8 — Módulo de Documentos](#etapa-8--módulo-de-documentos)
14. [Etapa 9 — Dashboard analítico](#etapa-9--dashboard-analítico)
15. [Etapa 10 — Módulo de Costos y Partidas](#etapa-10--módulo-de-costos-y-partidas)
16. [Etapa 11 — Módulo de Histogramas](#etapa-11--módulo-de-histogramas)
17. [Etapa 12 — Control de versiones del cronograma](#etapa-12--control-de-versiones-del-cronograma)
18. [Etapa 13 — Módulo de Clima](#etapa-13--módulo-de-clima)
19. [Mejoras UI en el módulo WBS](#mejoras-ui-en-el-módulo-wbs)
20. [Módulos adicionales del modelo](#módulos-adicionales-del-modelo)
21. [Migraciones de base de datos](#migraciones-de-base-de-datos)
22. [Cómo correr el proyecto](#cómo-correr-el-proyecto)
23. [Control de versiones con GitHub](#control-de-versiones-con-github)
24. [Fases de desarrollo](#fases-de-desarrollo)
25. [Sistema de Diseño RenergeIA](#25-sistema-de-diseño-renergeia)
26. [Módulo HSEQ — Dashboards analíticos](#26-módulo-hseq--dashboards-analíticos)
27. [Módulo HSEQ — Calidad ISO 9001](#27-módulo-hseq--calidad-iso-9001)
28. [Módulo HSEQ — Ambiental ISO 14001](#28-módulo-hseq--ambiental-iso-14001)
29. [Módulo HSEQ — Social](#29-módulo-hseq--social)
30. [Módulo HSEQ — Motor de Auditoría Genérico (Corporativo)](#30-módulo-hseq--motor-de-auditoría-genérico-corporativo)
31. [Módulo HSEQ Seguridad — Matriz de Riesgos IPERV e Inspecciones con IA](#31-módulo-hseq-seguridad--matriz-de-riesgos-iperv-e-inspecciones-con-ia)
32. [Subproyecto: Plataforma de Evaluaciones HSE (Next.js)](#32-subproyecto-plataforma-de-evaluaciones-hse-nextjs)
33. [Canal de WhatsApp — Webhook y configuración en Meta Business](#33-canal-de-whatsapp--webhook-y-configuración-en-meta-business)
34. [Módulo de Costos integrado al Seguimiento de pagos](#34-módulo-de-costos-integrado-al-seguimiento-de-pagos-evolución-septiembreoctubre-2026)
35. [Histograma de Personal automático](#35-histograma-de-personal-automático)
36. [Cronograma de Actividades](#36-cronograma-de-actividades-antes-wbs--actividades)
37. [Módulo Compromisos — actas de reunión](#37-módulo-compromisos--actas-de-reunión-desde-2026-10-20)
38. [Helvis — asistente de WhatsApp](#38-helvis--asistente-de-whatsapp-etapas-1-2-3-y-5)
39. [Centro de control — una sola fuente de indicadores](#39-centro-de-control--una-sola-fuente-de-indicadores)
40. [Usuarios y permisos por proyecto y módulo](#40-usuarios-y-permisos-por-proyecto-y-módulo-configuracionusuarios)
41. [Respaldos automáticos de la base de datos](#41-respaldos-automáticos-de-la-base-de-datos)
42. [C3 · Avance de facturación](#42-c3--avance-de-facturación-costos-2026-11-14)
43. [Documentación generada](#43-documentación-generada-manuales-y-presentaciones)
44. [**Estado actual y pendientes (noviembre 2026)**](#44-estado-actual-y-pendientes-noviembre-2026)
45. [Glosario](#glosario)

---

## 1. Contexto del proyecto

### ¿Qué es RenergeIA?

RenergeIA es una **plataforma web interna** diseñada para gestionar de extremo a extremo los proyectos EPC (Engineering, Procurement & Construction) fotovoltaicos de **Renergeia S.A.S.**, empresa con operaciones en Colombia, Panamá, Ecuador e Italia.

### ¿Por qué existe?

Antes de RenergeIA, la gestión del ciclo de vida de un proyecto se distribuía entre múltiples herramientas desconectadas:

| Necesidad | Herramienta anterior |
|-----------|---------------------|
| Cronograma | Microsoft Project |
| Presupuesto / costos | Excel |
| Documentos | SharePoint |
| Comunicación interna | WhatsApp / correo |
| Informes diarios | Formatos Word/PDF manuales |

Esto provocaba pérdida de información, reprocesos, falta de trazabilidad y demoras en la toma de decisiones. RenergeIA centraliza todo en un único sistema con roles, alertas automáticas e inteligencia artificial (en fases futuras).

### Alcance final planeado

- **18 módulos** funcionales
- **13 roles RBAC** (control de acceso basado en roles)
- **20 alertas automáticas**
- **17 tipos de reportes**
- Despliegue en Azure (Fase 2)
- IA predictiva con Azure OpenAI (Fase 2)

---

## 2. Visión general de la arquitectura

La aplicación sigue el patrón **Clean Architecture** dividido en 3 capas principales:

```
┌─────────────────────────────────────────┐
│          RenergeIA.Web                  │
│   (Blazor Server — UI + servicios)      │
│   Páginas .razor, Layouts, Auth UI      │
└────────────────┬────────────────────────┘
                 │ depende de
┌────────────────▼────────────────────────┐
│        RenergeIA.Infrastructure         │
│   EF Core DbContext, Identity,          │
│   Migraciones, Seeder                   │
└────────────────┬────────────────────────┘
                 │ depende de
┌────────────────▼────────────────────────┐
│           RenergeIA.Core                │
│   Entidades, Enums, Helpers             │
│   (sin dependencias externas)           │
└─────────────────────────────────────────┘
```

**Regla fundamental:** las capas superiores pueden depender de las inferiores, pero nunca al revés. `Core` no conoce ni a `Infrastructure` ni a `Web`.

### Flujo de una petición en Blazor Server

```
Usuario (navegador)
      │  WebSocket (SignalR)
      ▼
Blazor Server (proceso en servidor)
      │
      ▼
Servicio de aplicación (.cs) en RenergeIA.Web/Services/
      │
      ▼
DbContext (EF Core)
      │
      ▼
SQL Server (base de datos)
```

A diferencia de una SPA, en Blazor Server **todo el código C# corre en el servidor**. El navegador solo recibe diferencias del DOM a través de la conexión WebSocket. Esto simplifica la autenticación y el acceso a datos.

---

## 3. Stack tecnológico

| Capa | Tecnología | Versión |
|------|-----------|---------|
| Framework | .NET | 10.0 |
| Frontend | Blazor Server (ASP.NET Core) | 10.0 |
| UI | Bootstrap | 5 (CDN) |
| Iconos | Bootstrap Icons | 1.11.3 (CDN) |
| Gráficos | Chart.js | 4.4.0 (CDN) |
| Mapas | Leaflet.js | 1.9.4 (CDN) |
| ORM | Entity Framework Core | 10.0 |
| Base de datos | PostgreSQL (Npgsql) | 10.0.2 |
| Autenticación | ASP.NET Core Identity | 10.0 |
| Interoperabilidad JS | IJSRuntime (Blazor built-in) | — |
| Reportes PDF | QuestPDF | Fase 2 |
| Almacenamiento archivos | Sistema local → GCS (Fase 2) | — |
| Clima | Open-Meteo API | Gratis, sin clave |
| IA | Anthropic Claude API | claude-sonnet-4-6 |
| Control de versiones | Git + GitHub | — |
| Exportación Excel | ClosedXML | 0.104.2 |
| Despliegue | Google Cloud Run + Artifact Registry | — |

### Paquetes NuGet instalados

**RenergeIA.Infrastructure**
```
Microsoft.AspNetCore.Identity.EntityFrameworkCore  10.0.x
Npgsql.EntityFrameworkCore.PostgreSQL              10.0.2
Microsoft.EntityFrameworkCore.Tools                10.0.x
```

**RenergeIA.Web**
```
Microsoft.AspNetCore.Identity.UI      10.0.x
Microsoft.EntityFrameworkCore.Design  10.0.x
ClosedXML                             0.104.2   ← Exportación de archivos Excel (.xlsx)
```

---

## 4. Estructura de la solución

```
Proyecto Agente/
│
├── RenergeIA.slnx                        ← Archivo de solución
│
├── RenergeIA.Core/                       ← Capa de dominio
│   ├── Entities/
│   │   ├── EntidadBase.cs
│   │   ├── Proyecto.cs
│   │   ├── CronogramaVersion.cs          ← NUEVO: versiones del cronograma
│   │   ├── ActividadWBS.cs
│   │   ├── InformeDiario.cs
│   │   ├── RegistroAvanceDiario.cs
│   │   ├── RegistroClima.cs
│   │   ├── PersonalProyecto.cs
│   │   ├── DocumentoPersona.cs
│   │   ├── Equipo.cs
│   │   ├── RegistroAvanceEquipo.cs
│   │   ├── RegistroAvancePersonal.cs
│   │   ├── RegistroAvanceRestriccion.cs
│   │   ├── RegistroHorometro.cs
│   │   ├── Fotografia.cs
│   │   ├── Partida.cs
│   │   ├── CostoReal.cs
│   │   ├── Restriccion.cs
│   │   ├── NoConformidad.cs
│   │   ├── AccionCorrectiva.cs
│   │   ├── Mantenimiento.cs
│   │   ├── Alerta.cs
│   │   ├── Documento.cs
│   │   ├── VersionDocumento.cs
│   │   ├── PlantillaHistograma.cs        ← NUEVO: histograma planificado
│   │   ├── ItemHistograma.cs             ← NUEVO: ítem mensual histograma
│   │   ├── HistogramaReal.cs             ← NUEVO: histograma de ejecución real
│   │   └── ItemHistogramaReal.cs         ← NUEVO: ítem mensual histograma real
│   ├── Enums/
│   │   ├── EstadoProyecto.cs
│   │   ├── EstadoActividad.cs
│   │   ├── EstadoAvance.cs
│   │   ├── EstadoInforme.cs
│   │   ├── EstadoDocumento.cs
│   │   ├── EstadoNoConformidad.cs
│   │   ├── EstadoRestriccion.cs
│   │   ├── CategoriaAlerta.cs
│   │   ├── CondicionClimatica.cs
│   │   ├── Disciplina.cs
│   │   ├── DisciplinaDocumento.cs
│   │   ├── SeveridadNoConformidad.cs     ← NUEVO
│   │   ├── TipoDocumento.cs
│   │   ├── TipoEquipo.cs
│   │   ├── TipoMantenimiento.cs
│   │   ├── TipoPersonal.cs
│   │   └── TipoHistograma.cs
│   └── Helpers/
│       └── EnumDisplay.cs
│
├── RenergeIA.Infrastructure/
│   ├── Data/
│   │   └── RenergeIADbContext.cs
│   ├── Identity/
│   │   ├── ApplicationUser.cs
│   │   ├── Roles.cs
│   │   └── DatabaseSeeder.cs
│   └── Migrations/                       ← Historial completo de cambios BD
│       ├── 20260607211442_InitialCreate
│       ├── 20260608001941_AddActivoWBS
│       ├── 20260609123730_AgregarDisciplinaYRelacionClima
│       ├── 20260609125338_AgregarCamposActividadWBS
│       ├── 20260611160217_AgregarModuloDocumentos
│       ├── 20260621203109_AgregarJerarquiaPartidas
│       ├── 20260621203614_AgregarHistogramas
│       ├── 20260621214119_AgregarPorcentajeEjecutadoPartida
│       ├── 20260621221117_ReemplazarPorcentajePorValorEjecutado
│       ├── 20260622000523_AgregarMesInicialHistograma
│       ├── 20260622223258_AgregarHistogramaReal
│       ├── 20260623133018_AgregarAnioInicialHistograma
│       └── AgregarCronogramaVersion      ← NUEVO
│
└── RenergeIA.Web/
    ├── Components/
    │   ├── App.razor                     ← Carga Chart.js + js/app.js
    │   ├── Routes.razor
    │   ├── _Imports.razor
    │   ├── RedirectToLogin.razor
    │   ├── Shared/
    │   │   └── Dashboard/                ← Sistema de Diseño — componentes reutilizables
    │   │       ├── GaugeCircular.razor   ← Gauge SVG animado (original, compatible)
    │   │       ├── GaugeKPI.razor        ← Gauge SVG v2 con tendencia
    │   │       ├── TarjetaKPI.razor      ← KPI con icono y valor grande (original)
    │   │       ├── ExecutiveCard.razor   ← Tarjeta ejecutiva v2 con tendencia
    │   │       ├── DonutKPI.razor        ← Donut CSS con valor central
    │   │       ├── SeccionDash.razor     ← Encabezado de sección con línea azul
    │   │       ├── ChartCard.razor       ← Tarjeta contenedora de gráficos Chart.js
    │   │       ├── AnalisisIA.razor      ← Panel IA (original, compatible)
    │   │       ├── AIPanel.razor         ← Panel IA v2 con slots Hallazgos/Alertas/Recomendaciones
    │   │       ├── DashboardLayout.razor ← Contenedor principal de módulo
    │   │       ├── PageHeader.razor      ← Cabecera de página con volver + acciones
    │   │       ├── FilterBar.razor       ← Barra de filtros / navegación de sub-módulos
    │   │       ├── StatusChip.razor      ← Badge semántico de estado (Saludable/Riesgo/Crítico)
    │   │       └── SmartTable.razor      ← Tabla con búsqueda, vacío y pie configurables
    │   ├── Layout/
    │   │   ├── MainLayout.razor
    │   │   ├── LoginLayout.razor
    │   │   ├── NavMenu.razor
    │   │   └── ReconnectModal.razor
    │   └── Pages/
    │       ├── Auth/Login.razor, Logout.razor
    │       ├── Home.razor
    │       ├── Proyectos/
    │       │   ├── ListaProyectos.razor
    │       │   ├── NuevoProyecto.razor
    │       │   ├── EditarProyecto.razor
    │       │   └── DetalleProyecto.razor
    │       ├── WBS/
    │       │   ├── ListaWBS.razor        ← Rediseñado con versiones, resize, etc.
    │       │   └── FormWBS.razor
    │       ├── InformeDiario/
    │       │   ├── ListaInformesDiarios.razor
    │       │   ├── CrearInformeDiario.razor
    │       │   └── DetalleInformeDiario.razor
    │       ├── Documentos/
    │       │   ├── ListaDocumentos.razor
    │       │   ├── CrearDocumento.razor
    │       │   └── DetalleDocumento.razor
    │       ├── Personal/
    │       │   ├── ListaPersonal.razor
    │       │   └── FormPersonal.razor
    │       ├── Equipos/
    │       │   ├── ListaEquipos.razor
    │       │   └── FormEquipo.razor
    │       ├── Costos/
    │       │   └── Costos.razor
    │       ├── Histogramas/
    │       │   └── Histogramas.razor
    │       ├── Clima/
    │       │   └── Clima.razor               ← NUEVO: mapa Leaflet + AccuWeather API
    │       ├── NoConformidades/
    │       │   └── NoConformidades.razor
    │       ├── Restricciones/
    │       │   └── Restricciones.razor
    │       ├── Dashboard/
    │       │   └── DashboardProyecto.razor
    │       └── HSEQ/
    │           ├── HSEQDashboard.razor           ← Hub central HSEQ (4 divisiones)
    │           ├── Seguridad/                    ← (ver sección 26)
    │           ├── Calidad/
    │           │   ├── CalidadDashboard.razor
    │           │   ├── ChecklistISO9001.razor
    │           │   ├── PPIs.razor
    │           │   ├── ControlCalibracion.razor
    │           │   ├── ControlDocumental.razor
    │           │   ├── NoConformidadesHSEQ.razor
    │           │   └── AccionesCorrectivasHSEQ.razor
    │           ├── Ambiental/
    │           │   ├── AmbientalDashboard.razor
    │           │   ├── ChecklistISO14001.razor
    │           │   ├── InspeccionesAmbientales.razor
    │           │   ├── GestionResiduos.razor
    │           │   ├── AspectosImpactos.razor
    │           │   ├── Derrames.razor
    │           │   ├── FaunaFlora.razor
    │           │   └── AccionesAmbientales.razor
    │           └── Social/
    │               ├── SocialDashboard.razor
    │               ├── Comunidades.razor
    │               ├── ReunionesComunitarias.razor
    │               ├── PQRModule.razor
    │               ├── CompromisosSociales.razor
    │               ├── ContratacionLocal.razor
    │               ├── ComprasLocales.razor
    │               └── ActasEvidencias.razor
    ├── Services/
    │   ├── InformeDiarioService.cs       ← KPIs, Curva S, Dashboard, filtrado por versión
    │   ├── DocumentoService.cs
    │   ├── CostoService.cs               ← cálculos de partidas y costos reales
    │   ├── HistogramaService.cs          ← lógica de histogramas planificado/real
    │   └── HomeDashboardService.cs       ← Dashboard del inicio (portafolio)
    ├── Program.cs
    ├── appsettings.json                  ← incluye AccuWeather:ApiKey
    └── wwwroot/
        ├── app.css                       ← Tema corporativo + Sistema de Diseño RenergeIA
        └── js/
            └── app.js                    ← Chart.js helpers + wbsResize + leafletMap + cap charts
```

---

## 5. Preparación del entorno de desarrollo

### Herramientas necesarias

| Herramienta | Propósito |
|------------|-----------|
| .NET SDK 10 | Compilar y ejecutar la aplicación |
| PostgreSQL 16+ | Base de datos (local y producción) |
| pgAdmin 4 o DBeaver | Visualizar la base de datos |
| Visual Studio Code o Visual Studio 2022+ | Editor de código |
| Git | Control de versiones local |
| Cuenta GitHub | Repositorio remoto del proyecto |
| Google Cloud CLI (gcloud) | Despliegue a Cloud Run (producción) |
| Docker Desktop | Construcción de imagen para Cloud Run |

### Verificar instalación

```powershell
dotnet --version   # Debe mostrar 10.x.x
git --version      # Debe mostrar 2.x.x
psql --version     # Debe mostrar 16.x o superior
gcloud --version   # Para despliegues a Cloud Run
```

### Clonar el repositorio (nuevo PC o colaboradores)

```powershell
# 1. Clonar el repositorio
git clone https://github.com/luisabecerra22/RenergeIA.git "Proyecto Agente"
cd "Proyecto Agente"

# 2. Restaurar paquetes NuGet
dotnet restore

# 3. Instalar PostgreSQL y crear la base de datos
#    (instalar PostgreSQL 16+, crear usuario postgres con contraseña postgres)
#    La BD se crea automáticamente al aplicar migraciones.

# 4. Aplicar migraciones
dotnet ef database update --project RenergeIA.Infrastructure --startup-project RenergeIA.Web

# 5. Ejecutar la aplicación
dotnet run --project RenergeIA.Web
```

### Configuración de Google Cloud (para despliegues)

```powershell
# Instalar gcloud CLI: https://cloud.google.com/sdk/docs/install
gcloud auth login
gcloud config set project renergeia-app
gcloud auth configure-docker us-central1-docker.pkg.dev
```

---

## Etapa 1 — Creación de la solución y proyectos

### Comandos ejecutados

```powershell
mkdir "Proyecto Agente"
cd "Proyecto Agente"

dotnet new sln -n RenergeIA
dotnet new classlib -n RenergeIA.Core -f net10.0
dotnet new classlib -n RenergeIA.Infrastructure -f net10.0
dotnet new blazorserver -n RenergeIA.Web -f net10.0

dotnet sln add RenergeIA.Core
dotnet sln add RenergeIA.Infrastructure
dotnet sln add RenergeIA.Web

dotnet add RenergeIA.Infrastructure reference RenergeIA.Core
dotnet add RenergeIA.Web reference RenergeIA.Core
dotnet add RenergeIA.Web reference RenergeIA.Infrastructure
```

---

## Etapa 2 — Modelo de datos (Core)

### Clase base

```csharp
public abstract class EntidadBase
{
    public int Id { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaModificacion { get; set; }
}
```

### Entidades principales

#### Proyecto

Representa un proyecto EPC fotovoltaico con su ciclo de vida completo. Tiene colecciones hacia todas las entidades hijas: `ActividadesWBS`, `InformesDiarios`, `Documentos`, `Partidas`, `NoConformidades`, `Restricciones`, `PersonalProyecto`, `Equipos`, `Alertas`.

Campos clave: `Codigo`, `Nombre`, `Cliente`, `Pais`, `CapacidadKWp`, `PresupuestoContractual`, `FechaInicioPlaneada`, `FechaFinPlaneada`, `Estado (EstadoProyecto)`.

Campos de ubicación climática (agregados en migración `AgregarUbicacionClimatica`): `Departamento?`, `Municipio?`, `Latitud?`, `Longitud?`, `AccuWeatherLocationKey?`. Estos campos permiten al módulo de Clima localizar el proyecto en el mapa y consultar la API de AccuWeather.

#### CronogramaVersion ← NUEVO

Gestiona las versiones del cronograma de un proyecto (línea base + reprogramaciones):

```csharp
public class CronogramaVersion : EntidadBase
{
    public int ProyectoId { get; set; }
    public string Nombre { get; set; }            // "Actividades Inicial", "Actividades Reprogramación 1"...
    public int NumeroVersion { get; set; }         // 0 = inicial, 1 = primera reprog., etc.
    public bool EsVigente { get; set; }            // Solo una puede ser true por proyecto
    public string? MotivoReprogramacion { get; set; }
    public string? Observaciones { get; set; }
    public string CreadoPor { get; set; }
    public ICollection<ActividadWBS> Actividades { get; set; }
}
```

#### ActividadWBS

Actividad dentro de la Estructura de Desglose de Trabajo. Soporta jerarquía padre-hijo y ahora pertenece a una versión del cronograma:

```csharp
public class ActividadWBS : EntidadBase
{
    public int ProyectoId { get; set; }
    public int? CronogramaVersionId { get; set; } // ← NUEVO: versión a la que pertenece
    public int? ActividadPadreId { get; set; }

    public string CodigoWBS { get; set; }          // Ej: "1.8.2.5"
    public string Nombre { get; set; }
    public int NivelWBS { get; set; }
    public Disciplina? Disciplina { get; set; }
    public DateTime FechaInicioPlaneada { get; set; }
    public DateTime FechaFinPlaneada { get; set; }
    public decimal AvancePlanificado { get; set; }
    public decimal AvanceReal { get; set; }        // Editable inline en la tabla WBS
    public decimal CantidadTotal { get; set; }
    public string? Unidad { get; set; }
    public decimal CantidadEjecutadaAcumulada { get; set; }
    public bool EsCritica { get; set; }
    public bool Activo { get; set; } = true;
    public string? FrenteTrabajo { get; set; }
}
```

#### InformeDiario

Registro diario de campo. Tiene flujo de aprobación (Borrador → Enviado → Aprobado/Rechazado) y soporte de versiones del mismo informe. Relaciona `RegistrosAvance`, `Fotografias`, `RegistrosClima`.

#### Partida

Ítem del presupuesto contractual con soporte de jerarquía (partidas padre-hijo):

```csharp
public class Partida : EntidadBase
{
    public int ProyectoId { get; set; }
    public int? PadreId { get; set; }             // Jerarquía de partidas
    public string Codigo { get; set; }
    public string Descripcion { get; set; }
    public decimal CantidadPresupuestada { get; set; }
    public string? Unidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal ValorEjecutado { get; set; }   // Acumulado ejecutado
    public decimal MontoPresupuestado => CantidadPresupuestada * PrecioUnitario; // calculado
}
```

#### PlantillaHistograma + ItemHistograma

Histograma de recursos/valores planificados mensualmente:

```csharp
public class PlantillaHistograma : EntidadBase
{
    public int ProyectoId { get; set; }
    public string Nombre { get; set; }
    public TipoHistograma Tipo { get; set; }    // Personal, Equipos, Costos, etc.
    public int MesInicial { get; set; }          // 1-12
    public int AnioInicial { get; set; }
    public ICollection<ItemHistograma> Items { get; set; }
}

public class ItemHistograma : EntidadBase
{
    // 12 columnas: Mes1…Mes12 (decimal) — valores planificados por mes
    public string Descripcion { get; set; }
}
```

#### HistogramaReal + ItemHistogramaReal

Contraparte real del histograma planificado, para comparación visual:

```csharp
public class HistogramaReal : EntidadBase
{
    public int ProyectoId { get; set; }
    public string Nombre { get; set; }
    public TipoHistograma Tipo { get; set; }
    public int MesInicial { get; set; }
    public int AnioInicial { get; set; }
    public ICollection<ItemHistogramaReal> Items { get; set; }
}
```

### Enumeraciones del dominio

| Enum | Valores principales |
|------|---------------------|
| `EstadoProyecto` | Planificacion, EnEjecucion, Suspendido, Completado, Cancelado |
| `EstadoActividad` | Pendiente, EnProgreso, Completada, Suspendida, Cancelada |
| `EstadoInforme` | Borrador, EnRevision, Aprobado, Rechazado |
| `EstadoDocumento` | Borrador, EnRevision, Aprobado, Obsoleto |
| `EstadoNoConformidad` | Abierta, EnAnalisis, EnImplementacion, Cerrada |
| `EstadoRestriccion` | Abierta, EnGestion, Resuelta, Aceptada |
| `EstadoAvance` | Adelantado, EnTiempo, Atrasado, Critico |
| `SeveridadNoConformidad` | Baja, Media, Alta, Critica |
| `Disciplina` | Civil, Estructural, Mecanica, Electrica, Instrumentacion, HSE, Ambiental, Otro |
| `TipoHistograma` | Personal, Equipos, Costos, Materiales, Otro |

---

## Etapa 3 — Infraestructura, EF Core e Identity

### DbContext (extracto relevante)

```csharp
public class RenergeIADbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<CronogramaVersion> CronogramasVersion => Set<CronogramaVersion>(); // NUEVO
    public DbSet<ActividadWBS> ActividadesWBS => Set<ActividadWBS>();
    public DbSet<InformeDiario> InformesDiarios => Set<InformeDiario>();
    public DbSet<RegistroAvanceDiario> RegistrosAvanceDiario => Set<RegistroAvanceDiario>();
    public DbSet<Partida> Partidas => Set<Partida>();
    public DbSet<CostoReal> CostosReales => Set<CostoReal>();
    public DbSet<PlantillaHistograma> PlantillasHistograma => Set<PlantillaHistograma>();
    public DbSet<ItemHistograma> ItemsHistograma => Set<ItemHistograma>();
    public DbSet<HistogramaReal> HistogramasReales => Set<HistogramaReal>();
    public DbSet<ItemHistogramaReal> ItemsHistogramaReal => Set<ItemHistogramaReal>();
    // ... resto de DbSets
}
```

**Configuraciones de relaciones importantes en `OnModelCreating`:**

- `ActividadWBS` → auto-referencia padre-hijo con `DeleteBehavior.Restrict`
- `ActividadWBS` → `CronogramaVersion` con `DeleteBehavior.Restrict`
- `CronogramaVersion` → `Proyecto` con `DeleteBehavior.Cascade`
- `Partida` → auto-referencia padre-hijo con `DeleteBehavior.Restrict`
- `InformeDiario` → `InformeDiarioAnterior` con `DeleteBehavior.NoAction`
- `RegistroClima` → `InformeDiario` con `DeleteBehavior.NoAction`
- `PlantillaHistograma` → `Items` con `DeleteBehavior.Cascade`
- `HistogramaReal` → `Items` con `DeleteBehavior.Cascade`

### Cadena de conexión y configuración de APIs

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=RenergeIA;Username=postgres;Password=postgres"
  },
  "AccuWeather": {
    "ApiKey": "TU_CLAVE_ACCUWEATHER_AQUI"
  },
  "Anthropic": {
    "ApiKey": "TU_CLAVE_ANTHROPIC_AQUI",
    "Model": "claude-sonnet-4-6"
  }
}
```

> **Nota:** La BD usa **PostgreSQL** con el paquete `Npgsql.EntityFrameworkCore.PostgreSQL`. En `Program.cs` se configura `AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true)` para compatibilidad de timestamps.

La clave `AccuWeather:ApiKey` es necesaria para el módulo de Clima. Se obtiene gratis (plan de desarrollo) en [developer.accuweather.com](https://developer.accuweather.com). Si no se configura, el módulo muestra un error descriptivo pero no rompe el resto de la aplicación.

La clave `Anthropic:ApiKey` es necesaria para el análisis automático de inspecciones con IA del módulo HSEQ Seguridad — Matriz de Riesgos (ver sección 31). Se obtiene en [console.anthropic.com](https://console.anthropic.com). Sin esta clave, el botón de análisis con IA falla pero el resto del módulo funciona.

---

## Etapa 4 — Autenticación y roles RBAC

Se implementó autenticación completa con ASP.NET Core Identity. 13 roles definidos en `Roles.cs`. Seed automático al iniciar la aplicación crea roles y usuario admin (`admin@renergeia.com` / `Admin123!`).

Protección de páginas: `@attribute [Authorize]` en todos los componentes privados. Redirección automática al login mediante `RedirectToLogin.razor`.

| Rol | Acceso principal |
|-----|-----------------|
| Administrador | Acceso total |
| DirectorGeneral | Reportes ejecutivos, dashboards |
| GerenteProyecto | Gestión completa del proyecto asignado |
| IngenierosResidente | WBS, informes diarios, avances de campo |
| InspectorCalidad | No conformidades, acciones correctivas |
| CoordinadorHSE | Gestión HSE |
| AdministradorContrato | Presupuesto, contratos |
| JefeAlmacen | Inventario de materiales y equipos |
| SupervisorCampo | Informes diarios, personal, equipos en sitio |
| ControlCostos | Costos reales vs. presupuesto |
| Documentador | Gestión documental |
| Consultor | Solo lectura |
| Subcontratista | Registro de avance de sus actividades |

---

## Etapa 5 — Módulo de Proyectos

CRUD completo: listar, crear, editar, ver detalle.

| Ruta | Función |
|------|---------|
| `/proyectos` | Listado en tarjetas con badge de estado |
| `/proyectos/nuevo` | Formulario de creación |
| `/proyectos/{id}` | Hub central con accesos a todos los submódulos |
| `/proyectos/{id}/editar` | Edición de datos |

El `DetalleProyecto` actúa como hub central con accesos directos a: WBS, Informes, Documentos, Personal, Equipos, Costos, Histogramas, No Conformidades, Restricciones y Dashboard.

---

## Etapa 6 — Módulo WBS (Work Breakdown Structure)

### Rutas

| Ruta | Función |
|------|---------|
| `/proyectos/{id}/wbs` | Vista árbol de actividades (`ListaWBS.razor`) |
| `/proyectos/{id}/wbs/nueva` | Crear actividad (`FormWBS.razor`) |
| `/proyectos/{id}/wbs/{actId}/editar` | Editar actividad |

### Plantilla EPC fotovoltaico estándar

Cuando un proyecto no tiene actividades, se ofrece cargar automáticamente una plantilla pre-configurada con las 110 actividades típicas de un proyecto EPC solar. Cubre:

- **1.1** Hitos Principales del Contrato (5 sub-actividades)
- **1.2** Hitos Generales del Contrato
- **1.3** Permisos de construcción
- **1.4** Estudios de Ingeniería
- **1.5** Pull Out Test
- **1.6** Ingeniería de detalle
- **1.7** Suministros (3 sub-actividades, con 1.7.3 con 17 sub-actividades de tercer nivel)
- **1.8** Construcción Planta (15 sub-actividades, varias con sub-sub-actividades)
- **1.9** Culminación Sustancial
- **1.10** Cierre
- **1.11** Aceptación Provisional

La carga se hace por niveles (1→4) para respetar las claves foráneas padre-hijo.

Al cargar la plantilla, se crea automáticamente la versión de cronograma "Actividades Inicial".

### Cálculo de Avance Planificado

Se calcula dinámicamente en tiempo real según la fecha actual y las fechas planeadas de la actividad:

```csharp
AvancePlanificado = (Hoy - FechaInicio) / (FechaFin - FechaInicio) × 100
// Acotado entre 0% y 100%
```

### Cálculo de Desviación

```
Desviación = AvanceReal − AvancePlanificado
```
- Positivo (verde): adelantado
- Negativo (rojo): atrasado

### Estado operativo de cada actividad

| Estado | Condición |
|--------|-----------|
| Pendiente | Aún no ha comenzado (hoy < fecha inicio) |
| En Progreso | Desviación ≥ −5% |
| Atrasada | Desviación entre −5% y −15% |
| Crítica | Desviación < −15% |
| Finalizada | AvanceReal ≥ 100% |
| Sin Fechas | No tiene fechas configuradas |

---

## Etapa 7 — Módulo de Informe Diario

| Ruta | Función |
|------|---------|
| `/proyectos/{id}/informes` | Lista con filtros y badge de estado |
| `/proyectos/{id}/informes/crear` | Crear / editar informe |
| `/proyectos/{id}/informes/{infId}` | Ver detalle |

### Flujo de aprobación

```
Borrador → Enviado → Aprobado
                └→ Rechazado → (corrección) → Enviado (V2, V3...)
```

### InformeDiarioService

Servicio central que encapsula toda la lógica del módulo:

- **`CalcularAvanceEsperado(inicio, fin, fechaInforme)`** — distribución lineal del trabajo
- **`ActualizarCalculosAsync(registro, actividad)`** — calcula avance acumulado, desviación, días de atraso, estado
- **`KPIsProyectoAsync(proyectoId)`** — KPIs globales basados en últimos registros por actividad
- **`ObtenerDashboardCompletoAsync(proyectoId)`** — dashboard completo filtrado por **versión vigente del cronograma**
- **`DatosCurvaSAsync(proyectoId)`** — datos para gráfico de Curva S

> **Importante:** desde la implementación del control de versiones, `ObtenerDashboardCompletoAsync` solo considera las actividades de la **versión vigente** del cronograma. Esto garantiza que el dashboard siempre refleja el cronograma contractualmente activo.

Las actividades cargadas en el formulario de Informe Diario también se filtran por versión vigente.

---

## Etapa 8 — Módulo de Documentos

| Ruta | Función |
|------|---------|
| `/proyectos/{id}/documentos` | Lista con 3 pestañas por categoría + KPIs + alertas sin atender + carga de la Planificación Documental + responsables por área + exportación |
| `/proyectos/{id}/documentos/crear` | Nuevo documento |
| `/proyectos/{id}/documentos/{docId}` | Ver y gestionar versiones |

### Rediseño v35-v38 (julio-agosto 2026)

El módulo fue completamente rediseñado para soportar la estructura real de documentos EPC:

**3 Categorías (pestañas):** Procedimientos, HSE, Ingeniería — cada una con su propia fila de KPIs y tabla filtrada.

**Estados del documento (`EstadoDocumento`):** PendienteEmitir, PendienteValidacion, ValidadoConComentarios, Validado, Informativos, NoValidado

**Campos del documento:** CodigoCliente, Codigo, Titulo, Estado, Version, Fase, Area (Civil/Mecanico/Electrico/General), FechaEmision, FechaEntrega1-4, FechaDevolucion1-4, FechaValidacion, Transmittal, Observaciones, Responsable, TiempoRetraso1-4 (calculado)

**Edición inline:** Todos los campos son editables directamente en la tabla. Al modificar un campo aparece una barra sticky amarilla con botones "Guardar cambios" y "Cancelar".

**Planificación Documental (septiembre 2026) — reemplaza la antigua "Importación inteligente de Excel", que duplicaba documentos al recargar.**

Fuente: el Excel **FO-SI-GC-002-1 Planificación Documental** de cada proyecto, que la usuaria sube con el botón **Cargar planificación** (componente `ImportarPlanificacion.razor`). La lectura automática desde SharePoint queda para una fase posterior (requiere registrar una app en Microsoft 365 / Graph).

| Pieza | Archivo | Responsabilidad |
|---|---|---|
| Lector | `RenergeIA.Web/Services/PlanificacionDocumentalParser.cs` | Lee las hojas **Construcción → Procedimientos**, **HSE** e **Ingeniería** ("Check list" se ignora). Detecta la fila de encabezados (la que contiene "Código Cliente", fila 14 en el formato) y mapea columnas **por nombre**. Lee Proyecto y Fecha de actualización (E3). Se detiene en el pie de firmas ("Revisado/Aprobado por"). |
| Comparación y carga | `RenergeIA.Web/Services/PlanificacionDocumentalService.cs` | `AnalizarAsync` → vista previa (nuevos / actualizados / sin cambios / editados en la app / datos a revisar / documentos que no están en el archivo). `Comparar(...)` es estático y sin base de datos (testeable). `AplicarAsync` guarda. |
| Alertas | `RenergeIA.Core/Helpers/SeguimientoDocumento.cs` | Días sin atender, semáforo y "en cancha de". |
| Responsables | `RenergeIA.Core/Entities/ResponsableAreaDocumento.cs` + `ResponsablesArea.razor` | Responsable interno por **área** y proyecto (cargo, nombre, correo). |

**Mapeo de columnas del Excel:**

| Encabezado del Excel | Campo | Notas |
|---|---|---|
| Código Cliente | `CodigoCliente` | "NA" se toma como vacío |
| Código Renergeia | `Codigo` | |
| Nombre del documento | `Titulo` | |
| Estado | `Estado` | Pendiente Emitir, Validado con Comentarios, Pendiente Validación, Validado, Informativos, No Validado |
| Versión | `Version` | |
| Fecha de Emisión / Entrega n / Devolución n / Validación | `FechaEmision`, `FechaEntrega1-4`, `FechaDevolucion1-4`, `FechaValidacion` | |
| Fase (solo Ingeniería) | `Fase` | "Fase 2" → 2 |
| Área | `Area` | Civil, Mecánico, Eléctrico, General, Calidad, Ambiental, Seguridad, Comunicaciones |
| **Observaciones** | **`Transmittal`** | Esa columna ES el transmittal (HSEEXT-129, COS5SO-GY-019); se guarda completa |
| Tiempo de retraso REV n / Tiempo de retraso | — | Fórmulas; la app los recalcula |
| Responsable (col. X de Ingeniería) | — | Fórmula "en cancha de quién" (Cliente/Renergeia/OK para construcción); si trae un nombre de persona se guarda en `Responsable` |
| Observación tiempo de retraso | `ObservacionRetraso` | En la tabla se muestra en la columna Observaciones |
| Observaciones para Redlines, ¿Registra Cambios?, Responsable, ¿Requiere Redline?, % Avance del Redline, ¿Aprobado por Interventoría el RL? | `ObservacionRedline`, `RegistraCambios`, `ResponsableRedline`, `RequiereRedline`, `AvanceRedline`, `RedlineAprobadoInterventoria` | Solo Ingeniería |
| %Avance de As-Built, Responsable, ¿Aprobado por Interventoría el As-Built?, Observaciones | `AvanceAsBuilt`, `ResponsableAsBuilt`, `AsBuiltAprobadoInterventoria`, `ObservacionAsBuilt` | Solo Ingeniería |

**Reglas de carga (no duplicar):**
1. Emparejamiento por categoría: Código Renergeia + Código Cliente → Código Renergeia (si no está repetido en el archivo) → Código Cliente → Nombre. Los códigos generados por la app (`IMP-…`, `DOC-…`) o vacíos se consideran compatibles.
2. Una celda vacía en el Excel **nunca borra** lo que ya está en la app.
3. Los documentos de la app que no vienen en el archivo **no se borran**; se listan en la vista previa.
4. Si un documento se editó en la app después de la última carga (`FechaEdicionApp > FechaUltimaImportacion`), **se conservan los valores de la app** y se muestran las diferencias con la opción "Usar Excel" por documento.
5. Si la fecha de actualización del archivo es anterior a la ya cargada (`Proyecto.FechaActualizacionPlanDocumental`) se muestra una advertencia.
6. Datos sucios tolerados: dos fechas en una celda (se toma la más reciente; conviven dd/MM y MM/dd, se prefiere dd/MM salvo que quede en el futuro), fechas sin separador antes del año ("03/042026"), fechas escritas en la columna Área. Todo queda listado en "Datos a revisar en el Excel".

**Alertas "sin atender" (`SeguimientoDocumento`):**
- Aplican solo a Pendiente Emitir, Pendiente Validación y No Validado.
- Días sin atender = hoy (Colombia, UTC−5) − fecha más reciente registrada en el documento (misma regla de la columna "Tiempo de retraso" del Excel).
- Semáforo: **verde < 4 días, amarillo 4–7, rojo ≥ 8** (constantes `DiasAmarillo` / `DiasRojo`). Sin ninguna fecha → "Sin fecha".
- En cancha de: Pendiente Validación → **Cliente**; Pendiente Emitir / No Validado → **Renergeia**; Validado → OK para construcción.
- Barra de alertas con filtros por semáforo, por cancha y **Mis pendientes** (cruza el usuario logueado con el correo o nombre del responsable interno).

**Responsable interno:** el `Documento.Responsable` propio manda; si está vacío se usa el `ResponsableAreaDocumento` del área. **Validar** marca Validado, pone fecha de hoy si no tiene y guarda `ValidadoPor`. Toda edición en la tabla guarda `FechaEdicionApp` y `EditadoPor`.

**Migración:** `AddPlanificacionDocumental` (2026-09-16).

**Exportación Excel (.xlsx):** Genera archivo real con ClosedXML, headers formateados en azul #183963.

**Exportación PDF con Dashboard:** Genera HTML con KPIs, gráficos de barras CSS (por estado/área/fase), tabla completa. Se abre en nueva ventana con `window.print()` automático.

**Librería:** ClosedXML 0.104.2 (ya incluida en RenergeIA.Web.csproj)

---

## Etapa 9 — Dashboard analítico

**Ruta:** `/proyectos/{id}/dashboard` → `DashboardProyecto.razor`

### KPIs principales (primera fila)

| KPI | Cálculo |
|-----|---------|
| Avance Programado | Promedio de avances esperados de todas las actividades activas a hoy |
| Avance Real | Promedio de avances reales (último registro o `AvanceReal` directo) |
| Desviación | Real − Programado |
| SPI Global | Avance Real / Avance Programado |

### KPIs de actividades (segunda fila)

Conteo de actividades: Atrasadas, Críticas, Finalizadas, Estado General.

### Gráficos (Chart.js via `IJSRuntime`)

- **Curva S**: línea comparativa avance real vs planificado por fecha de informe
- **Barras por disciplina**: avance real vs programado agrupado por disciplina
- **Donut de estados**: distribución En Línea / Atrasadas / Críticas / Finalizadas / Sin iniciar
- **Barras horizontales**: top 10 actividades más atrasadas por desviación

### Dashboard del inicio (portafolio)

`HomeDashboardService` consolida KPIs de todos los proyectos en ejecución y los muestra en la página de inicio.

---

## Etapa 10 — Módulo de Costos y Partidas

**Ruta:** `/proyectos/{id}/costos` → `Costos.razor`

**Servicio:** `CostoService.cs`

### Rediseño con pestañas (5 sub-vistas)

`Costos.razor` pasó de ser una página monolítica a un **contenedor con pestañas** que delega en 5 componentes independientes. Esto redujo el archivo de ~674 a ~40 líneas propias:

| Pestaña | Componente | Función |
|---------|-----------|---------|
| Presupuesto | `CostosPresupuesto.razor` | Gestión de partidas y presupuesto EPC por disciplina (jerarquía padre-hijo) |
| Real / Ejecutado | `CostosEjecutado.razor` | Registro de costos reales incurridos, con adjunto de evidencia (factura, vale, recibo) |
| Compromisos | `CostosCompromisos.razor` | CRUD de compromisos de gasto (órdenes de compra) — **nuevo** |
| Dashboard | `CostosDashboard.razor` | Vista consolidada: presupuesto vs ejecutado vs compromisos |
| Comparativo | `CostosComparativo.razor` | Análisis lado a lado de las tres magnitudes anteriores |

`Costos.razor` solo mantiene el encabezado del proyecto, la barra de pestañas y un `switch` que renderiza el componente activo (`_tabActivo`), pasando `ProyectoId` como parámetro.

### Modelo de datos

```
Partida (jerarquía padre-hijo)
  ├── 1. Ingeniería          → $120,000,000
  │   ├── 1.1 Básica         → $50,000,000
  │   └── 1.2 Detalle        → $70,000,000
  ├── 2. Procura             → $800,000,000
  └── 3. Construcción        → $500,000,000

CostoReal (registros de costos incurridos)
  → ProyectoId, PartidaId, Descripción, Cantidad, PrecioUnitario, Fecha, AdjuntoUrl

CompromisoCosto (compromisos de gasto — órdenes de compra) ← NUEVO
  → ProyectoId, PartidaId?, Codigo, Proveedor, Valor, Fecha, FechaVencimiento,
    Estado (EstadoCompromiso), Prioridad, Observaciones
```

### Campos de Partida

- `Codigo`, `Descripcion`, `CantidadPresupuestada`, `Unidad`, `PrecioUnitario`
- `MontoPresupuestado` (calculado: cantidad × precio, ignorado por EF)
- `ValorEjecutado` (acumulado de `CostoReal` relacionados)
- `PadreId` (jerarquía multinivel)
- `SubPartidas` (colección de partidas hijas)

### CostoReal — campo nuevo

- `AdjuntoUrl` (`string?`, máx. 500 caracteres): ruta al comprobante digital (factura, vale, recibo) subido al registrar el costo real desde `CostosEjecutado.razor`.

### CompromisoCosto ← NUEVO

Representa un compromiso de compra (orden de compra, adquisición) vinculado al proyecto y, opcionalmente, a una partida específica. Permite ver el "pipeline" de gasto que aún no se ha ejecutado pero que ya está comprometido, complementando el presupuesto (planificado) y el `CostoReal` (ya incurrido):

```csharp
public class CompromisoCosto : EntidadBase
{
    public int ProyectoId { get; set; }
    public int? PartidaId { get; set; }           // Opcional: partida asociada
    public string Codigo { get; set; }
    public string Proveedor { get; set; }
    public decimal Valor { get; set; }             // Monto comprometido
    public DateTime Fecha { get; set; }
    public DateTime? FechaVencimiento { get; set; }
    public EstadoCompromiso Estado { get; set; }
    public string? Prioridad { get; set; }          // Normal, Alta, Urgente
    public string? Observaciones { get; set; }
}
```

`EstadoCompromiso`: `Pendiente` → `Aprobado` → `EnProceso` → `Pagado` | `Vencido` → `Cancelado`.

Relaciones en `OnModelCreating`: FK a `Proyecto` con `DeleteBehavior.Restrict`, FK a `Partida` con `DeleteBehavior.SetNull` (si se borra la partida, el compromiso queda sin partida asociada en vez de borrarse).

### CostoService

- Carga de partidas con jerarquía completa
- Cálculo de porcentaje de ejecución: `ValorEjecutado / MontoPresupuestado × 100`
- Acumulado de costos reales por partida

---

## Etapa 11 — Módulo de Histogramas

**Ruta:** `/proyectos/{id}/histogramas` → `Histogramas.razor`

**Servicio:** `HistogramaService.cs`

### Propósito

Visualizar la distribución temporal de recursos (personal, equipos, costos) mes a mes, tanto planificada como ejecutada, para comparación y control.

### Modelo de datos

```
PlantillaHistograma
  ├── ProyectoId
  ├── Nombre
  ├── Tipo (Personal, Equipos, Costos, ...)
  ├── MesInicial (1-12)
  ├── AnioInicial
  └── Items: List<ItemHistograma>
       └── Descripcion, Mes1...Mes12 (decimal)

HistogramaReal (contraparte del planificado)
  ├── ProyectoId, Nombre, Tipo, MesInicial, AnioInicial
  └── Items: List<ItemHistogramaReal>
       └── Descripcion, Mes1...Mes12 (decimal)
```

### Visualización

- Tabla mensual con columnas dinámicas (los 12 meses del proyecto)
- Gráfico de barras comparativo: planificado vs real por mes
- Totales y subtotales por tipo de recurso

---

## Etapa 12 — Control de versiones del cronograma

Esta es una de las funcionalidades más importantes del sistema para **trazabilidad contractual**.

### Concepto

Permite mantener un historial de versiones del cronograma:

```
Actividades Inicial (v0)       → EsVigente: false (pasa a histórica)
Actividades Reprogramación 1   → EsVigente: false
Actividades Reprogramación 2   → EsVigente: true  ← cronograma activo
```

Solo **una versión puede estar vigente** por proyecto en cualquier momento.

### Flujo de uso

1. Al cargar la plantilla EPC (o al acceder a un proyecto con actividades existentes), se crea automáticamente **"Actividades Inicial"** (NumeroVersion = 0, EsVigente = true).

2. Cuando hay un cambio de alcance, retraso significativo u otra causa contractual, el usuario hace clic en **"+ Crear reprogramación"**.

3. El sistema muestra un modal pidiendo el **motivo de reprogramación** (campo obligatorio).

4. Al confirmar:
   - La versión vigente pasa a `EsVigente = false` (histórica)
   - Se crea una nueva `CronogramaVersion` con el número siguiente
   - Se duplican **todas las actividades** de la versión anterior:
     - Se copian en **2 pasadas**: primero sin padres (para obtener nuevos IDs), luego se mapean los `ActividadPadreId` usando el diccionario `oldId → newId`
   - La nueva versión queda como vigente

### Regla de avance real

Cada reprogramación **hereda el AvanceReal acumulado** de la versión anterior. Así no se pierden los registros de ejecución ya realizados.

### Selector de versión en la UI

En la parte superior del módulo WBS aparece un desplegable:

```
Cronograma: [ Actividades Reprogramación 2 ★ ▼ ]   ● Vigente
```

- `★` indica la versión activa en el selector
- Badge verde **Vigente** o gris **Histórica**
- Al seleccionar una versión histórica se muestra un banner 🔒 y todos los campos quedan en modo solo lectura

### Modo solo lectura para versiones históricas

| Elemento | Versión Vigente | Versión Histórica |
|----------|----------------|------------------|
| Av. Real | Editable (input) | Solo lectura (texto) |
| Fechas | Editables (date picker) | Deshabilitadas |
| Botón Editar | Visible | Oculto |
| Botón Activo/Inactivo | Visible | Oculto |
| Guardar cambios | Visible | Oculto |
| + Crear reprogramación | Visible | Oculto |
| + Nueva actividad | Visible | Oculto |

### Impacto en otros módulos

- **Dashboard**: solo considera actividades de la versión vigente
- **Informe Diario**: solo carga actividades de la versión vigente
- **FormWBS** (nueva actividad): asigna automáticamente la versión vigente a la actividad creada

### Auto-migración de datos existentes

Si un proyecto ya tiene actividades sin `CronogramaVersionId` (datos anteriores a la implementación), al entrar al módulo WBS el sistema crea automáticamente "Actividades Inicial" y asigna todas las actividades existentes a esa versión. Esto se hace con `ExecuteUpdateAsync` para eficiencia.

---

## Etapa 13 — Módulo de Clima

**Ruta:** `/proyectos/{id}/clima` → `Clima.razor`

### Propósito

Registrar automáticamente las condiciones climáticas del sitio de construcción directamente desde AccuWeather, asociadas a la ubicación geográfica exacta del proyecto. El historial climático queda almacenado en la BD para trazabilidad y análisis de impacto en avance de obra.

### Dependencias externas

| Librería / API | Versión | Clave requerida | Uso |
|----------------|---------|-----------------|-----|
| Leaflet.js | 1.9.4 (CDN) | No | Mapa interactivo para seleccionar coordenadas |
| Open-Meteo API | REST v1 | **No (gratis)** | Clima actual + pronóstico 16 días |

Ambas se cargan en `App.razor`:
```html
<!-- CSS -->
<link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />

<!-- JS (antes de blazor.web.js) -->
<script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
<script src="js/app.js"></script>
```

> **Nota:** el campo `AccuWeatherLocationKey` en `Proyectos` quedó en la BD de una versión anterior pero ya no se usa. Puede dejarse sin valor.

### Flujo de uso

```
1. Abrir módulo Clima del proyecto
2. [A] Ingresar País, Departamento, Municipio, Dirección (texto libre)
3. [B] Hacer clic en el mapa Leaflet  ──┐
   ─ O bien ─                           │ Ambos métodos actualizan
   Escribir Latitud + Longitud manualmente ─┘ los campos y mueven el marcador
4. [C] Confirmar ubicación → guarda lat/lng/municipio/departamento en BD
5. [D] Consultar clima y pronóstico → llama Open-Meteo con lat/lng
        → muestra clima actual + pronóstico 7 días (tarjetas) + tabla 16 días
        → guarda automáticamente el clima actual en RegistroClima
6. [E] Ver historial climático (últimos 100 registros guardados)
```

### Mapa Leaflet (JavaScript Interop)

La función `leafletMap` en `app.js` implementa tres operaciones:

| Función JS | Llamada desde C# | Propósito |
|-----------|-----------------|-----------|
| `leafletMap.init(divId, lat, lng, dotNetRef)` | `OnAfterRenderAsync` | Inicializa el mapa; si hay coordenadas previas, coloca marcador y centra |
| `leafletMap.setMarker(lat, lng)` | Al cambiar inputs manuales | Mueve el marcador sin recargar el mapa |
| `leafletMap.destroy()` | `DisposeAsync` | Destruye la instancia Leaflet al salir de la página |

Cuando el usuario hace clic en el mapa, Leaflet llama de vuelta a C# vía:
```javascript
dotNetRef.invokeMethodAsync('OnMapClick', lat, lng);
```

El método `[JSInvokable] OnMapClick(double lat, double lng)` actualiza los campos del formulario en Blazor.

### API Open-Meteo utilizada

```
GET https://api.open-meteo.com/v1/forecast
    ?latitude={lat}&longitude={lng}
    &current=temperature_2m,relative_humidity_2m,apparent_temperature,
             precipitation,rain,weather_code,wind_speed_10m
    &daily=weather_code,temperature_2m_max,temperature_2m_min,
           precipitation_sum,precipitation_probability_max,wind_speed_10m_max
    &timezone=auto
    &forecast_days=16
```

Devuelve condiciones actuales + array de 16 días con temperatura máx/mín, precipitación acumulada, probabilidad de lluvia y viento máximo.

### Códigos WMO → `CondicionClimatica`

| Código WMO | Descripción | Condición mapeada |
|-----------|-------------|------------------|
| 0, 1 | Despejado / Mayormente despejado | Soleado |
| 2 | Parcialmente nublado | ParcialmenteNublado |
| 3 | Nublado | Nublado |
| 45, 48 | Niebla | Niebla |
| 51-57, 61-63, 80-81 | Llovizna / Lluvia / Chubascos | Lluvia |
| 65, 82 | Lluvia fuerte / Chubascos fuertes | LluviaFuerte |
| 95-99 | Tormenta eléctrica / con granizo | Tormenta |

### Lógica "Apto para obra"

Cada día del pronóstico recibe un badge verde/rojo según:
```
Apto = probabilidad lluvia < 60%
    AND precipitación < 5 mm
    AND viento < 40 km/h
    AND sin código de tormenta (95, 96, 99)
```

### Datos guardados en `RegistroClima`

Cada consulta al clima crea un registro automático con: `ProyectoId`, `Fecha` (hora local), `Condicion`, `TemperaturaMaxima`, `TemperaturaMinima` (ambas = temp. actual), `HumedadRelativa`, `VelocidadViento`, `PrecipitacionMm`, `AfectoActividades = false`, `Observaciones = "Open-Meteo | {DescripcionCondicion}"`.

El pronóstico (16 días) **no se guarda** en BD ya que cambia a diario y se consulta en tiempo real.

---

## Mejoras UI en el módulo WBS

### Columnas redimensionables (tipo Excel / MS Project)

Implementado con **JavaScript Interop** (`IJSRuntime`). La función `wbsResize.init` en `app.js`:

1. Agrega un `<div class="wbs-resize-handle">` al borde derecho de cada `<th>`
2. En `mousedown` inicia el drag; en `mousemove` actualiza el ancho del `<th>`; en `mouseup` guarda en `localStorage`
3. En `OnAfterRenderAsync` de Blazor se re-llama `wbsResize.init` para restaurar anchos después de cada re-render
4. Los anchos se persisten en `localStorage` bajo la clave `wbs-col-widths`

**Anchos mínimos:**
- Columna Actividad: 300px
- Resto de columnas: 60px

La tabla usa `table-layout: fixed` para que los anchos explícitos sean respetados.

### Av. Planificado

- Se eliminó la barra de progreso gris
- Solo muestra el valor numérico en **negrita negra** (`100.0%`)
- Calculado dinámicamente en el servidor según la fecha actual

### Av. Real editable inline

- Campo `<input type="number">` directamente en la celda de la tabla
- Guarda en base de datos al perder el foco (`@onchange`)
- Validación: rango 0-100, sin negativos (tanto en HTML `min="0"` como en servidor `Math.Clamp`)
- Usa `InvariantCulture` para evitar problemas con separador decimal en entornos en español (coma vs punto)

### Botón "Guardar cambios"

- Botón verde en la barra de herramientas
- Guarda todos los cambios pendientes en EF Core (`Db.SaveChangesAsync()`)
- Muestra spinner mientras guarda y mensaje "✓ Cambios guardados" por 3 segundos
- Solo visible en la versión vigente

---

## Módulos adicionales del modelo

Estos módulos tienen entidades definidas y páginas UI básicas implementadas:

### Personal (`PersonalProyecto`)

`/proyectos/{id}/personal` — Listado y formulario de alta.

Campos: nombre, tipo (Propio/Subcontratado/Visitante), empresa, cargo, fechas de asignación. Relacionado con `DocumentoPersona` para gestión de documentos de vinculación.

### Equipos (`Equipo`)

`/proyectos/{id}/equipos` — Listado y formulario de alta.

Campos: tipo de equipo, placa/serial, empresa propietaria, fechas de ingreso/salida. Relacionado con `RegistroHorometro` (horas de uso) y `Mantenimiento`.

### No Conformidades (`NoConformidad`)

`/proyectos/{id}/noconformidades` — Listado de desviaciones de calidad.

Estados: Abierta → En Análisis → En Implementación → Cerrada. Cada NC puede tener una o más `AccionesCorrectivas`.

### Restricciones (`Restriccion`)

`/proyectos/{id}/restricciones` — Impedimentos que bloquean actividades.

Estados: Abierta → En Gestión → Resuelta / Aceptada.

---

## Migraciones de base de datos

### Historial completo

| Migración | Fecha | Contenido |
|-----------|-------|-----------|
| `InitialCreate` | 2026-06-07 | Tablas base: Proyectos, ActividadesWBS, InformesDiarios, RegistrosAvance, Personal, Equipos, Partidas, Costos, Restricciones, NoConformidades, Alertas, Fotografias, Identity |
| `AddActivoWBS` | 2026-06-08 | Campo `Activo` en `ActividadesWBS` |
| `AgregarDisciplinaYRelacionClima` | 2026-06-09 | Campo `Disciplina` en WBS; entidad `RegistroClima` |
| `AgregarCamposActividadWBS` | 2026-06-09 | `CantidadTotal`, `Unidad`, `CantidadEjecutadaAcumulada`, `EsCritica`, `FrenteTrabajo` |
| `AgregarModuloDocumentos` | 2026-06-11 | Tablas `Documentos` y `VersionesDocumento` con `DisciplinaDocumento` |
| `AgregarJerarquiaPartidas` | 2026-06-21 | Jerarquía padre-hijo en `Partidas` |
| `AgregarHistogramas` | 2026-06-21 | Tablas `PlantillasHistograma` e `ItemsHistograma` con columnas Mes1-Mes12 |
| `AgregarPorcentajeEjecutadoPartida` | 2026-06-21 | Campo de ejecución en `Partidas` |
| `ReemplazarPorcentajePorValorEjecutado` | 2026-06-21 | Reemplaza % por valor monetario ejecutado en `Partidas` |
| `AgregarMesInicialHistograma` | 2026-06-22 | Campo `MesInicial` en `PlantillasHistograma` |
| `AgregarHistogramaReal` | 2026-06-22 | Tablas `HistogramasReales` e `ItemsHistogramaReal` |
| `AgregarAnioInicialHistograma` | 2026-06-23 | Campo `AnioInicial` en histogramas |
| `AgregarCronogramaVersion` | 2026-06-23 | Tabla `CronogramasVersion`; campo `CronogramaVersionId` en `ActividadesWBS` |
| `AgregarUbicacionClimatica` | 2026-06-23 | Campos `Departamento`, `Municipio`, `Latitud`, `Longitud`, `AccuWeatherLocationKey` en `Proyectos` |
| `AddSeguridadV2` | 2026-06-26 | Tablas nuevas: `PlanesTrabajoHSE`, `PausasActivas`, `CapacitacionesPlanificadas`. Columnas nuevas en `InspeccionesSST` (Area, Responsable, ActosInseguros, CondicionesInseguras, AccionesGeneradas, ResponsableCierre, FechaCompromiso), `Capacitaciones` (Responsable, Area, Estado), `EntregasEPP` (Documento, Area, TipoEntrega, Talla) |
| `AddCamposISO9001` | 2026-06-29 | Renombra `Evidencia` → `OportunidadMejora` en `ItemsChecklist`; agrega `Clausula`, `EvidenciaUrl`, `Hallazgo`, `Plazo`, `Puntaje`, `Seguimiento`, `TituloClausula`; agrega `EstadoAuditoria`, `UsuarioId` en `ChecklistsAuditoria` |
| `AddSeguridadIPERV` | 2026-06-30 | Tablas nuevas: `BibliotecaPeligros` (corporativa, sin FK), `InspeccionesIA` (FK a Proyectos), `RiesgosIPERV` (FK a Proyectos e InspeccionesIA) |
| `AddCompromisoCosto` | 2026-06-30 | Tabla nueva `CompromisoCostos` (FK a Proyecto y Partida); agrega `AdjuntoUrl` en `CostosReales`; hace `ProyectoId` nullable (`SetNull`) en `ChecklistsAuditoria` para permitir auditorías corporativas sin proyecto |
| `DocumentosControlRevisiones` | 2026-07-18 | Campos nuevos en `Documentos`: `Categoria` (CategoriaDocumento), `CodigoCliente`, `Area` (AreaDocumento), `Fase`, `FechaEntrega1-4`, `FechaDevolucion1-4`, `FechaValidacion`, `Transmittal`, `Observaciones`, `Responsable`, `TiempoRetraso1-4` (calculados). Enums nuevos: `CategoriaDocumento` (Procedimientos, HSE, Ingenieria), `AreaDocumento` (Civil, Mecanico, Electrico, General). Ampliación de `EstadoDocumento` (PendienteEmitir, PendienteValidacion, ValidadoConComentarios, Validado, Informativos, NoValidado) |
| `AddPersonalHistogramaMes` | 2026-09-16 | Tabla `PersonalHistogramaMeses` (Tipo Planificado/Real, Cargo, Año, Mes, Cantidad, CantidadNomina, EsManual) para el histograma de personal |
| `AddMapeoCodigoTesoreria` | 2026-09-15 | Tabla `MapeosCodigoTesoreria` (memoria de clasificación código de pago → rubro del presupuesto) |
| `AddHitosCompromisoTesoreria` | 2026-09-15 | Tablas `HitosCompromiso` (facturas/hitos por OC) y `AsignacionesTesoreria` (memoria de asignaciones manuales); en `CompromisoCostos`: Origen, Grupo, ClaveTesoreria, ValorPagado; en `Proyectos`: FechaCorteTesoreria, ArchivoTesoreria |
| `AddPlanificacionDocumental` | 2026-09-16 | Tabla `ResponsablesAreaDocumento` (único por Proyecto+Área); en `Documentos`: `ObservacionRetraso`, `FechaUltimaImportacion`, `FechaEdicionApp`, `EditadoPor`, `ValidadoPor` y campos Redline/As-Built; en `Proyectos`: `FechaActualizacionPlanDocumental`, `ArchivoPlanDocumental`. `AreaDocumento` ampliado con Calidad, Ambiental, Seguridad, Comunicaciones |
| `AddPuntosCurvaReal` | 2026-09-26 | Tabla `PuntosCurvaReal` (histórico real de la Curva S, único por Proyecto+SoloConstruccion+Fecha) |
| `AddCategoriasCurvaS` | 2026-09-26 | Tabla `CategoriasCurvaS` (Nombre, Peso, Incluye/Excluye por prefijo WBS, EsConstruccion) para la Curva S ponderada |
| `AddRecomendacionManualActividad` | 2026-09-26 | En `ActividadesWBS`: `RecomendacionManual/Por/Fecha` (la recomendación editada gana sobre la generada) |
| `AddComentariosDisciplinaInforme` | 2026-09-28 | Tabla `ComentariosDisciplinaInforme` (único por InformeDiarioId+Clave) para los comentarios por disciplina del PDF del informe |
| `AddCortesFlujoTesoreria` | 2026-09-29 | Tabla `CortesFlujoTesoreria` (copia del flujo semanal de cada importación del Seguimiento de pagos); en `InformesConsolidados`: `CorteFlujoActual/Anterior` |
| `RenombrarDescripcionPagosSeguimiento` | 2026-10-03 | UPDATE de datos: las descripciones "Tesorería…" de `PagosCorteSemanal` pasan a "Seguimiento de pagos" (nombres internos ocultos en la UI) |

### Comandos de migración

```powershell
# Crear una nueva migración (ejecutar desde la raíz de la solución)
dotnet ef migrations add NombreDeLaMigracion `
    --project RenergeIA.Infrastructure `
    --startup-project RenergeIA.Web

# Aplicar migraciones pendientes a la base de datos
dotnet ef database update `
    --project RenergeIA.Infrastructure `
    --startup-project RenergeIA.Web

# Ver el historial de migraciones
dotnet ef migrations list `
    --project RenergeIA.Infrastructure `
    --startup-project RenergeIA.Web
```

> **Importante:** ejecutar siempre desde la carpeta raíz de la solución (`Proyecto Agente`), nunca desde dentro de un proyecto individual. Si la app está corriendo, detenerla primero (`Stop-Process -Id <PID> -Force`).

---

## Cómo correr el proyecto

### Primera vez (configuración inicial)

```powershell
cd "Proyecto Agente"

dotnet restore

dotnet ef database update `
    --project RenergeIA.Infrastructure `
    --startup-project RenergeIA.Web

dotnet run --project RenergeIA.Web
```

### Ejecución normal

```powershell
dotnet run --project RenergeIA.Web
```

Abrir en el navegador: `https://localhost:5001` o `http://localhost:5000`

### Si hay error "archivo bloqueado por otro proceso"

```powershell
Get-Process dotnet | Stop-Process -Force
dotnet run --project RenergeIA.Web
```

### Credenciales por defecto

| Campo | Valor |
|-------|-------|
| Email | `admin@renergeia.com` |
| Contraseña | `Admin123!` |

### Despliegue a Google Cloud Run

La app se despliega como contenedor Docker en GCP Cloud Run.

**Datos del proyecto GCP:**
- Proyecto: `renergeia-app`
- Región: `us-central1`
- Artifact Registry: `renergeia-repo`
- Servicio: `renergeia-web`
- Cuenta: `luisabecerra22@gmail.com`

**Pasos para desplegar una nueva versión:**

```powershell
# 1. Publicar la app
dotnet publish RenergeIA.Web/RenergeIA.Web.csproj -c Release -o publish

# 2. Construir y subir la imagen Docker (cambiar vNN por el número de versión)
gcloud builds submit --project renergeia-app `
    --tag us-central1-docker.pkg.dev/renergeia-app/renergeia-repo/renergeia-web:vNN .

# 3. Desplegar en Cloud Run
gcloud run deploy renergeia-web --project renergeia-app `
    --region us-central1 `
    --image us-central1-docker.pkg.dev/renergeia-app/renergeia-repo/renergeia-web:vNN
```

**Versión actual desplegada: v38**

**Dockerfile** (en la raíz del proyecto):
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
EXPOSE 8080
COPY publish/ .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "RenergeIA.Web.dll"]
```

> **Nota:** Las variables de entorno (ConnectionStrings, API keys) se configuran directamente en Cloud Run como variables de entorno o secretos. La BD en producción es una instancia PostgreSQL gestionada.

> **Importante:** La carpeta `publish/` es generada por `dotnet publish` y **no se sube a GitHub** (está en .gitignore). Solo se usa temporalmente para construir la imagen Docker.

---

## Control de versiones con GitHub

El proyecto usa **Git + GitHub** como sistema de control de versiones. El repositorio remoto centraliza el código y permite colaboración, respaldo y trazabilidad de cambios.

### Configuración inicial del repositorio (ya realizada)

```powershell
# Desde la carpeta raíz del proyecto
git init
git add .
git commit -m "Initial commit — RenergeIA v1.0"
git branch -M main
git remote add origin https://github.com/[organización]/renergeia.git
git push -u origin main
```

### Flujo de trabajo diario

```powershell
# 1. Antes de empezar — traer los últimos cambios
git pull origin main

# 2. Hacer cambios en el código...

# 3. Ver qué cambió
git status
git diff

# 4. Registrar los cambios
git add RenergeIA.Web/Components/Pages/HSEQ/Seguridad/EntregaEPP.razor
git add RenergeIA.Web/wwwroot/js/app.js
# (o agregar todos los cambios del día)
git add .

# 5. Crear el commit con mensaje descriptivo
git commit -m "feat: exportación Excel en EPP/Dotación con ClosedXML"

# 6. Subir al repositorio remoto
git push origin main
```

### Convención de mensajes de commit

Usar prefijos para facilitar la lectura del historial:

| Prefijo | Cuándo usarlo |
|---------|--------------|
| `feat:` | Nueva funcionalidad |
| `fix:` | Corrección de un error |
| `ui:` | Cambio visual / de estilos |
| `db:` | Nueva migración de base de datos |
| `refactor:` | Reorganización de código sin cambiar funcionalidad |
| `docs:` | Actualización de documentación |

**Ejemplos:**
```
feat: módulo HSEQ Seguridad — Plan de Trabajo, OTS, STC, Pausas Activas
fix: botón imprimir EPP ahora llama window.imprimirPagina
db: migración AddSeguridadV2 — tablas y columnas nuevas en HSEQ
ui: gráfico de barras Plan de Trabajo en Dashboard Seguridad
docs: guía de desarrollo actualizada con GitHub y módulo HSEQ
```

### Archivos que NO se suben a GitHub (.gitignore)

El archivo `.gitignore` en la raíz debe excluir:

```
# Build outputs
**/bin/
**/obj/

# Secretos y configuración local
**/appsettings.Development.json
**/appsettings.Local.json

# Base de datos local (si usas SQLite en desarrollo)
*.db
*.sqlite

# VS Code y Visual Studio
.vs/
.vscode/
*.user

# Archivos temporales de ngrok
ngrok.exe
```

> **Importante:** `appsettings.json` con la cadena de conexión real **no debe subirse** al repositorio. Cada desarrollador configura su propia conexión local. En producción (Fase 2), se usan variables de entorno de Azure.

### Ver el historial de cambios

```powershell
git log --oneline --graph    # Historial resumido con árbol
git log --since="1 week ago" # Solo la última semana
git diff HEAD~1              # Qué cambió en el último commit
```

---

## Fases de desarrollo

### Fase 1 — Operativa ← EN PROGRESO

> Lista histórica de la primera etapa. El estado al día está en la [sección 44](#44-estado-actual-y-pendientes-noviembre-2026).

**Completado:**
- [x] Estructura base de la solución (Clean Architecture 3 capas)
- [x] Modelo de datos completo (25+ entidades)
- [x] Autenticación con Identity y 13 roles RBAC
- [x] Módulo de Proyectos (CRUD completo)
- [x] Módulo WBS con plantilla EPC fotovoltaico estándar (110 actividades)
- [x] Columnas redimensionables en WBS (drag & drop tipo Excel, con localStorage)
- [x] Edición inline de Avance Real en WBS
- [x] Botón "Guardar cambios" con feedback visual
- [x] Control de versiones del cronograma (Inicial + Reprogramaciones)
- [x] Duplicación de jerarquía padre-hijo en reprogramaciones
- [x] Modo solo lectura para versiones históricas del cronograma
- [x] Módulo de Informes Diarios con flujo de aprobación
- [x] Módulo de Documentos con control de versiones
- [x] Dashboard analítico por proyecto (KPIs + 4 tipos de gráficos Chart.js)
- [x] Dashboard de portafolio (página de inicio)
- [x] Módulo de Costos y Partidas con jerarquía
- [x] Módulo de Histogramas (planificado + real, gráfico comparativo)
- [x] Módulo de Personal
- [x] Módulo de Equipos
- [x] Módulo de No Conformidades (estructura)
- [x] Módulo de Restricciones (estructura)
- [x] Módulo de Clima con mapa Leaflet y API AccuWeather (ubicación + historial climático)
- [x] Módulo HSEQ — sub-módulo **Seguridad** completo:
  - [x] Dashboard Seguridad con KPIs por sección y gráfico de barras (Chart.js) para Plan de Trabajo
  - [x] Plan de Trabajo HSE (CRUD con filtros por estado y mes)
  - [x] Inspecciones de Seguridad (filtradas por tipo = "Seguridad")
  - [x] OTS — Observaciones de Trabajo Seguro
  - [x] STC — Seguridad en Trabajo en Casa
  - [x] Indicadores de Seguridad (IF, IG, II desde incidentes reales)
  - [x] EPP / Dotación con exportación Excel (ClosedXML) e impresión
  - [x] Pausas Activas con meta 60/mes y % cumplimiento por persona
  - [x] Capacitaciones — **dashboard ejecutivo 5 niveles**: filtros, tarjeta personas, 8 gauges, 4 gráficos Chart.js (programadas vs ejecutadas por mes, HH, cumplimiento por área, por tema), timeline de vencidas, tabla inteligente con búsqueda, AnalisisIA con insights automáticos
  - [x] Incidentes y Accidentes
  - [x] ISO 45001 (Checklist de auditoría)
  - [x] Acciones Correctivas HSEQ
- [x] **Módulo HSEQ — sub-módulo Calidad** (ISO 9001):
  - [x] `HSEQDashboard.razor` — Hub central HSEQ con 4 tarjetas de división (Calidad, Seguridad, Ambiental, Social) y KPIs globales
  - [x] `CalidadDashboard.razor` — dashboard con ExecutiveCard KPIs y sub-navegación
  - [x] `ChecklistISO9001.razor` — auditoría de cumplimiento ISO 9001
  - [x] `PPIs.razor` — Puntos de Parada e Inspección
  - [x] `ControlCalibracion.razor` — calibración de equipos de medición
  - [x] `ControlDocumental.razor` — documentos de calidad
  - [x] `NoConformidadesHSEQ.razor` — no conformidades de calidad
  - [x] `AccionesCorrectivasHSEQ.razor` — acciones correctivas de calidad
- [x] **Módulo HSEQ — sub-módulo Ambiental** (ISO 14001):
  - [x] `AmbientalDashboard.razor` — dashboard con GaugeKPI y DashboardLayout
  - [x] `ChecklistISO14001.razor` — auditoría de cumplimiento ISO 14001
  - [x] `InspeccionesAmbientales.razor` — inspecciones de campo ambiental
  - [x] `GestionResiduos.razor` — registro y control de residuos
  - [x] `AspectosImpactos.razor` — matriz de aspectos e impactos ambientales
  - [x] `Derrames.razor` — registro de derrames y contingencias
  - [x] `FaunaFlora.razor` — monitoreo de biodiversidad
  - [x] `AccionesAmbientales.razor` — acciones correctivas ambientales
- [x] **Módulo HSEQ — sub-módulo Social**:
  - [x] `SocialDashboard.razor` — dashboard de gestión social del proyecto
  - [x] `Comunidades.razor` — registro de comunidades de área de influencia
  - [x] `ReunionesComunitarias.razor` — actas de reuniones con comunidades
  - [x] `PQRModule.razor` — Peticiones, Quejas y Reclamos
  - [x] `CompromisosSociales.razor` — seguimiento de compromisos sociales
  - [x] `ContratacionLocal.razor` — registro de mano de obra local
  - [x] `ComprasLocales.razor` — registro de compras a proveedores locales
  - [x] `ActasEvidencias.razor` — actas y evidencias de gestión social
- [x] **Sistema de Diseño RenergeIA** — identidad visual corporativa completa:
  - [x] CSS corporativo en `app.css`: variables, animación gauge (`rn-gauge-in`), badges semánticos, sección, chart card, panel IA, tabla
  - [x] `GaugeCircular.razor` — gauge SVG parametrizado con animación de entrada (v1)
  - [x] `GaugeKPI.razor` — gauge SVG v2 con soporte de tendencia (flecha arriba/abajo)
  - [x] `TarjetaKPI.razor` — KPI ejecutivo con icono y valor grande (v1)
  - [x] `ExecutiveCard.razor` — tarjeta ejecutiva v2 con icono, valor, tendencia y StatusChip
  - [x] `DonutKPI.razor` — donut CSS puro con valor central y badge
  - [x] `SeccionDash.razor` — encabezado de sección con decoración corporativa
  - [x] `ChartCard.razor` — tarjeta contenedora de gráficos con slot de filtros
  - [x] `AnalisisIA.razor` — panel de análisis con gradiente azul y slots de insights (v1)
  - [x] `AIPanel.razor` — panel IA v2 con slots independientes: Hallazgos, Alertas, Recomendaciones
  - [x] `DashboardLayout.razor` — contenedor principal `.rn-module-layout` para módulos
  - [x] `PageHeader.razor` — cabecera de página con botón volver, título, subtítulo y slot acciones
  - [x] `FilterBar.razor` — barra de navegación / filtros para sub-módulos
  - [x] `StatusChip.razor` — badge semántico de estado reutilizable (Saludable/En Riesgo/Riesgo/Crítico)
  - [x] `SmartTable.razor` — tabla con búsqueda integrada, estado vacío y pie configurables
  - [x] `_Imports.razor` actualizado con `@using RenergeIA.Web.Components.Shared.Dashboard`
  - [x] `SeguridadDashboard.razor` migrado a los nuevos componentes (eliminado RenderFragment local)
- [x] Control de versiones con GitHub (repositorio remoto configurado)
- [x] **Módulo de Documentos rediseñado (v35-v38)**: 3 categorías (Procedimientos, HSE, Ingeniería), importación inteligente de Excel con detección automática de hojas/headers/columnas, exportación .xlsx con ClosedXML, exportación PDF con dashboard (KPIs + gráficos por estado/área/fase + tabla completa), edición inline con barra sticky de guardado
- [x] **Despliegue en Google Cloud Run**: Docker + Artifact Registry, proyecto `renergeia-app`, versión actual v38
- [x] **Migración a PostgreSQL**: Npgsql.EntityFrameworkCore.PostgreSQL, auto-migración con `MigrateAsync()` en Program.cs
- [x] **Módulo de Costos ampliado**: rediseño en 5 pestañas (Presupuesto, Ejecutado, Compromisos, Dashboard, Comparativo); nueva entidad `CompromisoCosto` (órdenes de compra); `AdjuntoUrl` en `CostoReal` para evidencias digitales
- [x] **Módulo HSEQ — Motor de Auditoría Genérico (corporativo)**: `NormaChecklistService` centraliza auditorías de ISO 9001, ISO 14001, ISO 45001, Decreto 1072/2015 y Resolución 0312/2019, sin requerir un proyecto asociado; hub `/hseq/dashboard`, auditorías por norma, historial
- [x] **Módulo HSEQ Seguridad — Matriz de Riesgos IPERV**: metodología GTC 45 completa (ND/NE/NP/NC/NR, aceptabilidad I-V), biblioteca corporativa de peligros, dashboard SST, mapa de riesgos, acciones y evidencias
- [x] **Inspecciones con IA**: `IAInspeccionService` integra la API de Anthropic (Claude) para sugerir automáticamente peligros, clasificación GTC 45 y acciones correctivas a partir de una foto y descripción de campo
- [x] Checklist Resolución 0312/2019 (Estándares Mínimos SG-SST) en el sub-módulo Seguridad del proyecto

**Pendiente Fase 1:**
- [ ] Configurar `Anthropic:ApiKey` real en `appsettings.json`
- [x] Gestión de usuarios desde la UI (panel de usuarios y permisos, 2026-10-29)
- [ ] Carga de archivos físicos de documentos
- [ ] Generación de reportes PDF (QuestPDF)
- [ ] Sistema de Alertas automáticas con notificaciones
- [ ] Notificaciones al aprobar nueva versión de documento
- [ ] Registro de quién visualizó la versión vigente de un documento
- [ ] Dashboard in-app de documentos (gráficos por fase/especialidad/estado/área)
- [ ] Integración WBS ↔ Documentos (ver documentos asociados desde una actividad WBS)
- [ ] Comparativo de versiones de cronograma (Inicial vs Reprogramación N)
- [ ] Registro de clima desde el formulario de Informe Diario
- [ ] Horómetros y mantenimiento de equipos
- [ ] Dominio personalizado: app.renergeia.com

### Fase 2 — Analítica (meses 5-8)

- [ ] Almacenamiento de archivos en Google Cloud Storage
- [ ] Reportes automáticos por email
- [ ] Integración IA con Gemini API
- [ ] Valor Ganado (EVM): CPI, SPI avanzado, EAC
- [x] Integración WhatsApp vía Meta Business Manager (Helvis, ver §33)

### Fase 3 — Avanzada (meses 9-14)

- [ ] IA predictiva de retrasos y sobrecostos
- [ ] App móvil (MAUI Blazor Hybrid) para registro en campo sin internet
- [ ] API pública para integración con sistemas de clientes
- [ ] Tablero ejecutivo multi-proyecto

---

## 25. Sistema de Diseño RenergeIA

Implementado en esta sesión. Establece una identidad visual corporativa consistente y reutilizable en todos los módulos.

### Identidad visual

| Elemento | Valor |
|---------|-------|
| Fuente | Montserrat (pesos 400 y 700, Google Fonts) |
| Azul corporativo | `#183963` |
| Verde éxito | `#6ABF4B` |
| Gris neutro | `#D9D9D6` |
| Fondo | Blanco |
| Semaforización | Verde=Saludable, Azul=Informativo, Amarillo=En Riesgo, Naranja=Riesgo, Rojo=Crítico |

**Regla de color:** los colores comunican un estado operativo, nunca se usan de forma decorativa.

### Clases CSS en `app.css`

| Clase | Propósito |
|-------|-----------|
| `.rn-gauge-card` | Contenedor del gauge circular con hover elevado |
| `.rn-gauge-arc` | Arco SVG con animación de entrada `rn-gauge-in` (1.2 s) |
| `.rn-gauge-center` | Overlay absoluto con valor y subtexto |
| `.rn-kpi-card` | Tarjeta KPI ejecutiva (número grande + icono) |
| `.rn-badge-saludable/en-riesgo/riesgo/critico/informativo` | Badges semánticos pill |
| `.rn-section-header` | Encabezado de sección con borde azul inferior |
| `.rn-chart-card` | Tarjeta de gráfico con sombra suave |
| `.rn-ia-card` | Panel IA con gradiente azul `#183963 → #1a4e8f` |
| `.rn-ia-item` | Ítem de insight dentro del panel IA |
| `.rn-table` | Tabla con header azul corporativo y hover suave |

### Componentes Blazor (`Components/Shared/Dashboard/`)

#### `GaugeCircular.razor`

```razor
<GaugeCircular
    Titulo="Cumplimiento"
    ValorCentral="83%"
    SubTexto="18 de 22"
    Porcentaje="83"
    Estado="Saludable"
    Color="#6ABF4B"   <!-- opcional: sobrescribe color derivado de Estado -->
    SizePx="118"      <!-- opcional: tamaño del SVG en px -->
/>
```

El color se deriva automáticamente de `Estado` (Saludable=verde, En Riesgo=amarillo, Riesgo=naranja, Crítico=rojo, Informativo=azul). El parámetro `Color` lo sobrescribe cuando el color no sigue la semaforización estándar (p. ej., indicadores de conteo que son "Informativos" pero deben aparecer en gris cuando no hay datos).

La animación SVG funciona con `@keyframes rn-gauge-in { from { stroke-dasharray: 0 100; } }`. El punto "to" es el valor inline del elemento, por lo que CSS interpola automáticamente de 0 al valor real.

#### `TarjetaKPI.razor`

```razor
<TarjetaKPI Titulo="Horas Hombre" Valor="256h" Icono="bi-clock-fill"
            SubTexto="este mes" Estado="Informativo" />
```

#### `SeccionDash.razor`

```razor
<SeccionDash Titulo="Resumen Ejecutivo" Icono="bi-speedometer2">
    <!-- contenido del panel -->
</SeccionDash>
```

Renderiza un encabezado uppercase en gris con borde inferior azul de 2 px, seguido del `ChildContent`.

#### `ChartCard.razor`

```razor
<ChartCard Titulo="Programadas vs Ejecutadas" CanvasId="chartCapMes" Altura="230">
    <Filtros>
        <!-- botones de filtro opcionales sobre el gráfico -->
    </Filtros>
</ChartCard>
```

Crea el `<canvas id="...">` dentro de un `<div style="position:relative;height:Npx">`. Esta estructura es obligatoria para que `Chart.js` respete el alto con `maintainAspectRatio: false`.

#### `AnalisisIA.razor`

```razor
<AnalisisIA Titulo="Análisis Inteligente" Subtitulo="Generado por RenergeIA">
    <div class="rn-ia-item">
        <i class="bi-check-circle-fill" style="color:#6ABF4B"></i>
        <span>Texto del insight.</span>
    </div>
</AnalisisIA>
```

#### `GaugeKPI.razor` (v2)

Versión mejorada de `GaugeCircular` con soporte de tendencia:

```razor
<GaugeKPI Titulo="Cumplimiento ISO 14001"
          ValorCentral="93%"
          SubTexto="de requisitos"
          Porcentaje="93"
          Estado="Saludable"
          Tendencia="+5% vs mes anterior"
          TendenciaPositiva="true" />
```

#### `ExecutiveCard.razor` (v2)

Reemplaza a `TarjetaKPI` con soporte de tendencia y `StatusChip` integrado:

```razor
<ExecutiveCard Titulo="PPIs Ejecutados"
               Valor="16"
               Icono="bi-clipboard-check"
               SubTexto="de 23 planeados"
               Estado="En Riesgo"
               Tendencia="-2 esta semana"
               TendenciaPositiva="false" />
```

#### `DonutKPI.razor`

Donut implementado en CSS puro (sin SVG ni JS), con valor central:

```razor
<DonutKPI Titulo="Residuos Gestionados"
          ValorCentral="4.2t"
          SubTextoInterno="este mes"
          Porcentaje="72"
          Estado="Saludable" />
```

#### `DashboardLayout.razor`

Contenedor principal que aplica `.rn-module-layout`. Debe envolver todo el contenido de un módulo:

```razor
<DashboardLayout>
    <PageHeader ... />
    <FilterBar>...</FilterBar>
    <SeccionDash Titulo="KPIs">...</SeccionDash>
</DashboardLayout>
```

#### `PageHeader.razor`

Cabecera estándar de página con botón volver, título e icono, subtítulo y slot de acciones:

```razor
<PageHeader Titulo="Ambiental — ISO 14001"
            Icono="bi-tree-fill"
            Subtitulo="@(_proyecto.Nombre + " · " + DateTime.Now.ToString("dd/MM/yyyy"))"
            UrlVolver="@($"/proyectos/{ProyectoId}/hseq")"
            TextoVolver="HSEQ">
    <Acciones>
        <StatusChip Estado="Saludable" Grande="true" />
    </Acciones>
</PageHeader>
```

#### `FilterBar.razor`

Barra de navegación entre sub-módulos dentro de un módulo HSEQ:

```razor
<FilterBar>
    <span class="btn btn-success btn-sm">Dashboard</span>
    <a href="/...checklist" class="btn btn-outline-secondary btn-sm">Checklist ISO 14001</a>
    <a href="/...residuos"  class="btn btn-outline-secondary btn-sm">Residuos</a>
</FilterBar>
```

#### `StatusChip.razor`

Badge semántico reutilizable, acepta `Grande="true"` para versión más visible:

```razor
<StatusChip Estado="Saludable" />          <!-- badge pequeño -->
<StatusChip Estado="Crítico" Grande="true" />  <!-- badge grande en PageHeader -->
<StatusChip Estado="Informativo" Texto="Simulado" />  <!-- texto personalizado -->
```

Estados soportados: `"Saludable"`, `"En Riesgo"`, `"Riesgo"`, `"Crítico"`, `"Sin datos"`, `"Informativo"` (default).

#### `SmartTable.razor`

Tabla corporativa con búsqueda integrada, estado vacío y pie opcionales:

```razor
<SmartTable MostrarBusqueda="true"
            PlaceholderBusqueda="Buscar por comunidad..."
            Columnas="5"
            Vacio="@(!_items.Any())"
            MensajeVacio="No hay comunidades registradas."
            BusquedaCambiada="@(t => { _busqueda = t; StateHasChanged(); })">
    <Encabezados>
        <tr><th>Nombre</th><th>Municipio</th>...</tr>
    </Encabezados>
    <Filas>
        @foreach (var item in _itemsFiltrados)
        {
            <tr><td>@item.Nombre</td>...</tr>
        }
    </Filas>
</SmartTable>
```

#### `AIPanel.razor` (v2)

Panel IA con slots independientes para máxima flexibilidad:

```razor
<AIPanel Titulo="Análisis Ambiental" Subtitulo="Generado por RenergeIA" EsSimulado="true"
         EstadoGeneral="Cumplimiento ambiental en zona saludable.">
    <Hallazgos>
        <div class="rn-ia-item"><i class="bi-exclamation-triangle-fill" style="color:#ffc107"></i>
            <span>Residuos peligrosos superan límite del trimestre anterior.</span></div>
    </Hallazgos>
    <Alertas>
        <div class="rn-ia-item"><i class="bi-x-circle-fill" style="color:#dc3545"></i>
            <span>2 inspecciones programadas sin ejecutar este mes.</span></div>
    </Alertas>
    <Recomendaciones>
        <div class="rn-ia-item"><i class="bi-check-circle-fill" style="color:#6ABF4B"></i>
            <span>Priorizar disposición de aceites usados antes del cierre del período.</span></div>
    </Recomendaciones>
</AIPanel>
```

### Cómo agregar el namespace a una nueva página

El namespace `RenergeIA.Web.Components.Shared.Dashboard` ya está en `_Imports.razor`. Todos los componentes son accesibles en cualquier página Razor sin `@using` adicional.

### Patrón de datos para dashboards (4 niveles)

Todos los dashboards HSEQ siguen este patrón:

```
Nivel 1 — Filtros         : selects in-memory, sin nuevas consultas DB al filtrar
Nivel 2 — Gauges          : 8-12 GaugeCircular en grid responsive
Nivel 3 — Gráficos        : ChartCard con canvas → JS via IJSRuntime
Nivel 4 — Tabla           : búsqueda @bind:event="oninput" + tabs Planificadas/Ejecutadas
Nivel 5 — Análisis IA     : AnalisisIA con insights derivados de los datos cargados
```

**Control de renders de gráficos:**
```csharp
private bool _chartsReady;

// En ComputeMetrics() o CargarAsync():
_chartsReady = true;

// En OnAfterRenderAsync:
if (_chartsReady && _proyecto is not null)
{
    _chartsReady = false;
    await JS.InvokeVoidAsync("renderFuncion", "canvasId", ...datos...);
}
```

El flag `_chartsReady` evita que los gráficos se intenten renderizar antes de que el DOM esté listo y evita re-renders innecesarios.

---

## 26. Módulo HSEQ — Dashboards analíticos

### SeguridadDashboard.razor — actualizado

Ahora usa los componentes del Sistema de Diseño:

- `<SeccionDash>` reemplaza el encabezado `<h6>` manual
- `<GaugeCircular>` reemplaza el `RenderFragment GaugeCard(Gauge g)` local (50 líneas eliminadas)
- La lógica `Gauge` record y `Cpct`/`Epct` helpers se mantienen para calcular los datos; solo desapareció el HTML embebido en C#

**10 gauges:** Plan de Trabajo, Insp. Seguridad, OTS, STC, Hallazgos Abiertos, Acciones Vencidas, EPP/Dotación, Pausas Activas, Capacitaciones, ISO 45001.

### InspeccionesSST.razor — dashboard 4 niveles

Dashboard ejecutivo completo con:

**Nivel 2:** 12 GaugeCircular con datos cross-module (plan, inspecciones, acciones, EPP, pausas, capacitaciones, ISO)

**Nivel 3:** 8 gráficos Chart.js:
- `renderHallazgosPorArea` — barras horizontales coloreadas por altura relativa
- `renderActosVsCondiciones` — barras apiladas (Actos Inseguros vs Condiciones Inseguras)
- `renderEstadoHallazgos` — donut con plugin inline `afterDraw` para texto central
- `renderTendenciaInsp` — líneas (total inspecciones + hallazgos mes a mes)
- `renderInspPorMes` — barras verticales, último mes destacado en verde
- `renderParetoHallazgos` — mixto barra + línea, doble eje Y (conteo + % acumulado)
- `renderRankingInsp` — barras horizontales con filtro dinámico (Área / Tipo / Inspector)
- Heatmap CSS — tabla Área × {Seguridad, OTS, STC} con colores por cuartil

**Nivel 3 — Filtro de Ranking:**
```csharp
private async Task CambiarRankingAsync(string filtro)
{
    _rankingFiltro = filtro;
    ActualizarRanking(); // recomputa _labelsRanking y _valoresRanking
    await JS.InvokeVoidAsync("renderRankingInsp", "chartRanking", _labelsRanking, _valoresRanking, RankingTitulo);
}
```

**Nivel 4:** Tabla con 5 filtros + búsqueda + ordenamiento + exportación Excel (ClosedXML)

**Nivel 5:** AnalisisIA con insights sobre inspecciones, hallazgos, vencidas, temas críticos

### Capacitaciones.razor — dashboard 5 niveles (nuevo)

Transformación completa del módulo. Antes: 4 tarjetones simples + 2 tablas.
Ahora: dashboard ejecutivo completo.

**Datos:** `CapacitacionesPlanificadas` + `Capacitaciones`. Todos los cálculos son en memoria después de la carga inicial.

**Nivel 1 — Filtros:**
```
Área | Tema | Mes | Año | Estado
```
Los filtros aplican `ComputeMetrics()` sin relanzar consultas a BD. El método `MatchEstadoPlan(p, hoy)` encapsula la lógica para el estado "Vencida" (fecha < hoy AND no ejecutada/cancelada).

**Nivel 2 — Tarjeta Personas + 8 Gauges:**

Tarjeta "Personas Capacitadas" (gradiente azul, diseño especial):
- Total asistentes acumulados (`Sum(NumeroAsistentes)`)
- Capacitaciones este mes, promedio asistentes/sesión, áreas cubiertas
- HH acumuladas

8 GaugeCircular: Cumplimiento %, Planificadas, Ejecutadas, HH Capacitadas, Vencidas, Pendientes, Asistentes, Este Mes

**Nivel 3 — 4 gráficos Chart.js + timeline de vencidas:**

| Función JS | Tipo | Descripción |
|-----------|------|-------------|
| `renderCapMes` | Barras + línea, doble eje Y | Planificadas (navy) vs Ejecutadas (verde) + % cumplimiento (amarillo) |
| `renderCapHH` | Barras verticales | HH por mes, mes pico destacado en verde |
| `renderCapArea` | Barras horizontales | Cumplimiento % por área, color semafórico |
| `renderCapTemas` | Barras horizontales | Conteo por tema, opacidad proporcional al volumen |

Timeline de vencidas: visible solo si `_vencidas.Any()`. Tabla compacta con días de atraso.

**Fórmulas de negocio:**
```
Cumplimiento %   = Ejecutadas / Planificadas × 100
Horas Hombre     = Σ (DuracionHoras × NumeroAsistentes) por capacitación
Vencidas         = Planificadas con FechaPlanificada < hoy AND estado ≠ Ejecutada/Cancelada
Este Mes %       = Ejecutadas en mes/año actual / Planificadas en mes/año actual × 100
```

**Nivel 4 — Tabla inteligente:**
- Búsqueda en tiempo real (`@bind:event="oninput"`) sobre nombre, tema, área, instructor
- Tabs: Planificadas (con indicador de vencidas `bi-exclamation-circle-fill`) / Ejecutadas
- Clase `rn-table` para estilos corporativos

**Nivel 5 — AnalisisIA:**
Insights automáticos desde datos reales: cumplimiento global, HH, área mejor/peor, capacitaciones vencidas, temas frecuentes, alerta crítica si `_cumPct < 70`.

---

## 27. Módulo HSEQ — Calidad ISO 9001

**Ruta:** `/proyectos/{id}/hseq/calidad` → `CalidadDashboard.razor`

### Sub-módulos

| Ruta | Archivo | Propósito |
|------|---------|-----------|
| `/hseq/calidad` | `CalidadDashboard.razor` | Dashboard con KPIs ejecutivos y navegación |
| `/hseq/calidad/checklist` | `ChecklistISO9001.razor` | Auditoría de requisitos ISO 9001 |
| `/hseq/calidad/ppis` | `PPIs.razor` | Puntos de Parada e Inspección del contrato |
| `/hseq/calidad/calibracion` | `ControlCalibracion.razor` | Registro y vencimiento de calibración de equipos |
| `/hseq/calidad/documentos` | `ControlDocumental.razor` | Documentos de calidad del proyecto |
| `/hseq/calidad/no-conformidades` | `NoConformidadesHSEQ.razor` | No Conformidades de calidad |
| `/hseq/calidad/acciones` | `AccionesCorrectivasHSEQ.razor` | Acciones correctivas de calidad |

### Dashboard de Calidad

Usa `PageHeader` + `ExecutiveCard` para KPIs:
- Cumplimiento ISO 9001 (%)
- PPIs Ejecutados / Planeados
- No Conformidades Abiertas
- Acciones Correctivas Pendientes

---

## 28. Módulo HSEQ — Ambiental ISO 14001

**Ruta:** `/proyectos/{id}/hseq/ambiental` → `AmbientalDashboard.razor`

### Sub-módulos

| Ruta | Archivo | Propósito |
|------|---------|-----------|
| `/hseq/ambiental` | `AmbientalDashboard.razor` | Dashboard con GaugeKPI y navegación |
| `/hseq/ambiental/checklist` | `ChecklistISO14001.razor` | Auditoría de requisitos ISO 14001 |
| `/hseq/ambiental/inspecciones` | `InspeccionesAmbientales.razor` | Inspecciones ambientales de campo |
| `/hseq/ambiental/residuos` | `GestionResiduos.razor` | Registro de residuos sólidos, líquidos y peligrosos |
| `/hseq/ambiental/aspectos` | `AspectosImpactos.razor` | Matriz de aspectos e impactos ambientales |
| `/hseq/ambiental/derrames` | `Derrames.razor` | Registro de derrames y contingencias |
| `/hseq/ambiental/fauna-flora` | `FaunaFlora.razor` | Monitoreo de biodiversidad del entorno |
| `/hseq/ambiental/acciones` | `AccionesAmbientales.razor` | Acciones correctivas ambientales |

### Dashboard Ambiental

Usa `DashboardLayout` + `PageHeader` + `FilterBar` (navegación) + `GaugeKPI` para KPIs:
- Cumplimiento ISO 14001 (%)
- Inspecciones Realizadas
- Derrames del período
- Residuos gestionados (ton)

La arquitectura sigue el **patrón de 5 niveles** del Sistema de Diseño (ver sección 25).

---

## 29. Módulo HSEQ — Social

**Ruta:** `/proyectos/{id}/hseq/social` → `SocialDashboard.razor`

### Sub-módulos

| Ruta | Archivo | Propósito |
|------|---------|-----------|
| `/hseq/social` | `SocialDashboard.razor` | Dashboard de gestión social |
| `/hseq/social/comunidades` | `Comunidades.razor` | Registro de comunidades del área de influencia |
| `/hseq/social/reuniones` | `ReunionesComunitarias.razor` | Actas de reuniones con comunidades |
| `/hseq/social/pqr` | `PQRModule.razor` | Peticiones, Quejas y Reclamos |
| `/hseq/social/compromisos` | `CompromisosSociales.razor` | Seguimiento de compromisos sociales del contrato |
| `/hseq/social/contratacion-local` | `ContratacionLocal.razor` | Registro de mano de obra local contratada |
| `/hseq/social/compras-locales` | `ComprasLocales.razor` | Compras a proveedores locales |
| `/hseq/social/actas` | `ActasEvidencias.razor` | Actas y evidencias de gestión social |

### Dashboard Social

Usa `PageHeader` + `ExecutiveCard` para KPIs:
- Cumplimiento Social (%) — puede estar en estado Crítico si hay compromisos vencidos
- Reuniones Comunitarias realizadas
- PQR Abiertas
- Compromisos cumplidos / total

---

## 30. Módulo HSEQ — Motor de Auditoría Genérico (Corporativo)

A diferencia de los checklists por norma implementados en las secciones 27-29 (que viven **dentro de un proyecto**: `/proyectos/{id}/hseq/...`), este módulo es **corporativo**: las auditorías no requieren estar asociadas a un proyecto específico. Sirve para auditorías internas de la compañía, auditorías de cliente o de interventoría que evalúan procesos transversales (Compras, Producción, etc.).

**Ruta base:** `/hseq/...` (fuera del árbol `/proyectos/{id}/...`)

### Propósito

Antes existía un servicio (`ChecklistISO9001Service`) y una página por norma. Ahora `NormaChecklistService` centraliza la lógica para **cualquier norma soportada**, evitando duplicar código por cada nueva regulación que se agregue:

- **ISO 9001** — Gestión de Calidad
- **ISO 14001** — Gestión Ambiental
- **ISO 45001** — Gestión de Seguridad y Salud en el Trabajo
- **Decreto 1072/2015** — Sistema de Gestión de SST (normativa colombiana)
- **Resolución 0312/2019** — Estándares Mínimos SG-SST (normativa colombiana)
- **Cliente** / **Interventoría** — auditorías externas sobre el proyecto

### Entidades (compartidas con los checklists de calidad/ambiental/seguridad)

`ChecklistAuditoria` e `ItemChecklist` (ya existentes desde la sección 27) se ampliaron para soportar el modelo genérico:

**`ChecklistAuditoria`** — campos nuevos:

```csharp
public TipoNormaHSEQ TipoNorma { get; set; }        // ISO9001, ISO14001, ISO45001, Decreto1072, Resolucion0312, Cliente, Interventoria
public TipoAuditoriaHSEQ TipoAuditoria { get; set; } // Interna, Cliente, Interventoria
public string? ProcesoArea { get; set; }             // Ej: "Compras", "Producción"
public EstadoAuditoria EstadoAuditoria { get; set; } // Borrador, EnProceso, Finalizada
public string? UsuarioId { get; set; }               // Auditor responsable
public int? ProyectoId { get; set; }                 // NULLABLE — permite auditorías sin proyecto (SetNull)
```

**`ItemChecklist`** — campos nuevos (uno por cada requisito de la norma auditada):

```csharp
public string? Clausula { get; set; }              // Ej: "4.1"
public string? TituloClausula { get; set; }
public string? NumeroRequisito { get; set; }
public string? DescripcionRequisito { get; set; }
public decimal? Puntaje { get; set; }               // decimal(5,2)
public string? EvidenciaUrl { get; set; }            // máx. 500 caracteres
public string? Hallazgo { get; set; }
public string? OportunidadMejora { get; set; }       // Renombrado desde "Evidencia"
public string? Responsable { get; set; }
public DateTime? Plazo { get; set; }
public EstadoSeguimiento Seguimiento { get; set; }   // Pendiente, EnProceso, Ejecutado
public EstadoCumplimiento Estado { get; set; }        // Cumple, NoCumple, Parcial, NoAplica, EnProceso, SinEvaluar
```

### Enums nuevos

| Enum | Valores |
|------|---------|
| `TipoNormaHSEQ` | ISO9001, ISO14001, ISO45001, Decreto1072, Resolucion0312, Cliente, Interventoria |
| `EstadoAuditoria` | Borrador, EnProceso, Finalizada |
| `EstadoSeguimiento` | Pendiente, EnProceso, Ejecutado |
| `EstadoCumplimiento` (ampliado) | Cumple, NoCumple, Parcial, NoAplica, **EnProceso**, **SinEvaluar** |

### Servicio central: `NormaChecklistService`

| Método | Función |
|--------|---------|
| `ObtenerRequisitos(TipoNormaHSEQ)` | Retorna el catálogo de requisitos de la norma (delega en las clases `*ChecklistData` de solo lectura) |
| `GenerarItems(TipoNormaHSEQ)` | Crea los `ItemChecklist` completos listos para llenar, a partir del catálogo |
| `CalcularPorcentaje(IEnumerable<ItemChecklist>)` | % de cumplimiento: Cumple=100%, Parcial=50%, EnProceso=25%, resto=0% |
| `GuardarEvidenciaAsync(...)` | Sube evidencias a `/uploads/auditorias/{auditoriaId}/` |
| `GenerarCsv(...)` | Exporta la auditoría completa a CSV |
| `Meta` (diccionario estático) | Mapea `TipoNormaHSEQ` → (Título, ícono Bootstrap, color hex, versión del estándar) — usado para pintar la UI dinámicamente según la norma |

`ChecklistISO9001Service` (el servicio anterior, específico de ISO 9001) se mantiene por compatibilidad, pero `NormaChecklistService` es el punto de entrada para páginas nuevas.

### Catálogos de requisitos (`Web/Services/*ChecklistData.cs`)

Clases estáticas de solo lectura, cada una con un `record` de requisito (`NumClausula`/`NumGrupo`, `Titulo`, `SubClausula`, `Id`, `Req` (descripción), `Interp` (cómo evidenciarlo), `Docs` (documentos sugeridos)):

| Archivo | Norma | Requisitos aprox. |
|---------|-------|-------------------|
| `Iso9001ChecklistData.cs` | ISO 9001 (cláusulas 4-10) | 52+ |
| `Iso14001ChecklistData.cs` | ISO 14001 (cláusulas 4-10, enfoque ambiental) | ~50 |
| `Iso45001ChecklistData.cs` | ISO 45001 (cláusulas 4-10, enfoque SST) | ~50 |
| `Decreto1072ChecklistData.cs` | Decreto 1072/2015 SG-SST | ~126 |
| `Resolucion0312ChecklistData.cs` | Resolución 0312/2019 Estándares Mínimos | ~126 |

Todos cubren el mismo ciclo PHVA: Planificación (política, evaluación inicial, objetivos) → Implementación (gestión de peligros/aspectos, capacitación, vigilancia) → Verificación (indicadores, auditoría interna, revisión por la dirección) → Mejora continua (investigación de incidentes/no conformidades, acciones correctivas).

### Rutas y páginas (`Components/Pages/HSEQ/Global/`)

| Ruta | Archivo | Función |
|------|---------|---------|
| `/hseq/dashboard` | `HseqGlobalDashboard.razor` | Resumen corporativo con indicadores agregados de todas las normas |
| `/hseq/auditorias/norma/{normaSlug}` | `AuditoriasNorma.razor` | CRUD de auditorías para la norma seleccionada (iso9001, iso14001, iso45001, decreto1072, resolucion0312, cliente, interventoria) |
| — (componente hijo, no tiene ruta propia) | `MotorAuditoria.razor` | Componente reutilizable que renderiza el formulario de un ítem de checklist (cumplimiento, evidencia, hallazgo, oportunidad, responsable, plazo, seguimiento) — usado por `AuditoriasNorma.razor` |
| `/hseq/auditorias/historial` | `HistorialAuditorias.razor` | Historial de auditorías ejecutadas, con filtros y exportación |

### Navegación

`NavMenu.razor` agrega una sección de nivel superior **"HSEQ"** (corporativa, fuera del árbol de proyectos) con submenú expandible: Dashboard HSEQ y Auditorías (con una entrada por norma + Historial). El componente detecta la ruta activa (`EsRutaHseqGlobal`, `HseqSubActivo(...)`) y auto-expande el submenú correspondiente al navegar.

---

## 31. Módulo HSEQ Seguridad — Matriz de Riesgos IPERV e Inspecciones con IA

**Ruta:** `/proyectos/{id}/hseq/seguridad/matriz` → `MatrizRiesgosIndex.razor` (dentro del proyecto, a diferencia de la sección 30)

### Propósito

Implementa la metodología **GTC 45** (Guía Técnica Colombiana del ICONTEC) de identificación de peligros, evaluación y valoración de riesgos (IPERV — Identificación de Peligros, Evaluación y Valoración de Riesgos), con un diferencial: permite generar el análisis de riesgo **automáticamente con IA** a partir de una foto y una breve descripción de la inspección, usando la API de Anthropic (Claude).

Flujo completo:

```
1. Biblioteca de Peligros (catálogo corporativo, ~30 peligros típicos de proyectos FV)
        ↓ (referencia)
2. Nueva Inspección IA: el inspector sube foto + describe área/actividad/tarea
        ↓ (IAInspeccionService llama a la API de Anthropic)
3. Resultado IA: peligros identificados, clasificación GTC45, ND/NE/NC/NR, aceptabilidad, medidas sugeridas
        ↓ (el inspector revisa y aprueba)
4. Riesgo IPERV: queda registrado en la Matriz de Riesgos del proyecto, con trazabilidad a la inspección de origen
        ↓
5. Seguimiento: acciones correctivas, evidencias, mapa de riesgos (NP vs NC)
```

### Entidades

#### `BibliotecaPeligro` — catálogo corporativo (sin FK, es tabla de referencia)

```csharp
public class BibliotecaPeligro : EntidadBase
{
    public string Area { get; set; }
    public string Actividad { get; set; }
    public string Tarea { get; set; }
    public string Peligro { get; set; }
    public string Clasificacion { get; set; }        // GTC45: Locativo, Mecánico, Eléctrico, Químico, Biológico, Biomecánico, Psicosocial, Físico, Fenómenos naturales, Público
    public string EfectosPosibles { get; set; }
    public string? ControlFuente { get; set; }
    public string? ControlMedio { get; set; }
    public string? ControlIndividuo { get; set; }
    public string? MedidasIntervencion { get; set; }
    public string? EPPRecomendado { get; set; }
    public string? DocumentosAsociados { get; set; }
    public string? PermisosRequeridos { get; set; }
    public string? NivelRiesgoSugerido { get; set; }
    public bool Activo { get; set; } = true;
}
```

Poblada desde `BibliotecaPeligrosData.cs` — catálogo estático con ~30 peligros típicos de un proyecto EPC fotovoltaico, organizados por área: Obras Civiles, Estructuras, Módulos FV, Eléctricas AC, Salas Eléctricas, Subestación, Izajes, Trabajo en Alturas, Commissioning y O&M. Ejemplos: derrumbe en excavación (Locativo, NR sugerido 4000), atmósfera deficiente en espacio confinado (Químico, NR 6000), contacto eléctrico en AC (Eléctrico, NR 6000).

#### `InspeccionIA` — registro de la inspección de campo

```csharp
public class InspeccionIA : EntidadBase
{
    public int ProyectoId { get; set; }
    public string Area { get; set; }
    public string Actividad { get; set; }
    public string Tarea { get; set; }
    public string? Responsable { get; set; }
    public string? Ubicacion { get; set; }
    public string? Inspector { get; set; }
    public DateTime FechaInspeccion { get; set; }
    public string? ObservacionManual { get; set; }     // Notas del inspector
    public string? EvidenciaUrl { get; set; }           // Foto/video subido
    public EstadoValidacionIA EstadoValidacion { get; set; }
    public string? ValidadoPor { get; set; }
    public DateTime? FechaValidacion { get; set; }
    public string? ObservacionValidacion { get; set; }

    // Cache del resultado de IA (para no volver a llamar la API al recargar la página)
    public string? ResultadoIA { get; set; }            // JSON serializado de AnalisisIAResult
    public string? PeligrosIdentificados { get; set; }
    public string? NivelRiesgoSugerido { get; set; }
    public string? HallazgoRedactado { get; set; }
    public string? AccionCorrectivaSugerida { get; set; }

    public ICollection<RiesgoIPERV> RiesgosGenerados { get; set; } = [];
}
```

FK a `Proyecto` con `DeleteBehavior.Cascade`. Relación 1:N con `RiesgoIPERV` (una inspección puede generar varios riesgos aprobados).

#### `RiesgoIPERV` — el riesgo valorado según GTC 45

```csharp
public class RiesgoIPERV : EntidadBase
{
    public int ProyectoId { get; set; }
    public FuenteRiesgo FuenteOrigen { get; set; }      // InspeccionIA, InspeccionManual, Incidente, PermisoTrabajo, Capacitacion, AccionCorrectiva, Manual
    public int? InspeccionIAId { get; set; }             // Referencia a la inspección de origen (si aplica)

    // Identificación del peligro
    public string Area { get; set; }
    public string Actividad { get; set; }
    public string Tarea { get; set; }
    public bool EsRutinaria { get; set; }
    public string DescripcionPeligro { get; set; }
    public string ClasificacionPeligro { get; set; }
    public string EfectosPosibles { get; set; }

    // Controles existentes (jerarquía Fuente-Medio-Individuo)
    public string? ControlFuente { get; set; }
    public string? ControlMedio { get; set; }
    public string? ControlIndividuo { get; set; }

    // Valoración GTC 45
    public int ND { get; set; }              // Nivel Deficiencia: 10=MA, 6=A, 2=M, 0=B
    public int NE { get; set; }              // Nivel Exposición: 4=EC, 3=EF, 2=EO, 1=EEsp
    public int NP => ND * NE;                // Nivel Probabilidad (calculado)
    public int NC { get; set; }              // Nivel Consecuencia: 100=M, 60=MG, 25=G, 10=L
    public int NR => NP * NC;                // Nivel Riesgo (calculado)
    public string Aceptabilidad { get; set; } // I-V, derivado de NR

    // Medidas de intervención (jerarquía de controles)
    public string? Eliminacion { get; set; }
    public string? Sustitucion { get; set; }
    public string? ControlIngenieria { get; set; }
    public string? ControlAdministrativo { get; set; }
    public string? Senalizacion { get; set; }
    public string? EPP { get; set; }

    // Gestión
    public string? Responsable { get; set; }
    public DateTime? Plazo { get; set; }
    public string? EvidenciaUrl { get; set; }
    public string? Hallazgo { get; set; }
    public string? AccionCorrectiva { get; set; }

    public EstadoRiesgo Estado { get; set; }             // Activo, EnControl, Controlado, Eliminado
    public EstadoValidacionIA EstadoValidacion { get; set; }
}
```

FK a `Proyecto` (`Cascade`) y FK opcional a `InspeccionIA` (sin cascada, para no perder el riesgo si se elimina la inspección origen).

### Escala GTC 45 (valoración del riesgo)

| Variable | Significado | Valores |
|----------|-------------|---------|
| **ND** | Nivel de Deficiencia | 10=Muy Alto (MA), 6=Alto (A), 2=Medio (M), 0=Bajo (B) |
| **NE** | Nivel de Exposición | 4=Continua (EC), 3=Frecuente (EF), 2=Ocasional (EO), 1=Esporádica (EEsp) |
| **NP** | Nivel de Probabilidad | `ND × NE` |
| **NC** | Nivel de Consecuencia | 100=Mortal (M), 60=Muy Grave (MG), 25=Grave (G), 10=Leve (L) |
| **NR** | Nivel de Riesgo | `NP × NC` |

**Aceptabilidad** (derivada de NR):

| Nivel | Rango NR | Interpretación |
|-------|----------|----------------|
| I | ≥ 4000 | No Aceptable |
| II | 2000-3999 | No Aceptable |
| III | 1000-1999 | Mejorable |
| IV | 200-999 | Aceptable con control |
| V | < 200 | Aceptable |

### Enums nuevos

| Enum | Valores |
|------|---------|
| `EstadoRiesgo` | Activo, EnControl, Controlado, Eliminado |
| `EstadoValidacionIA` | PendienteValidacion, EnRevision, Aprobado, Rechazado |
| `FuenteRiesgo` | InspeccionIA, InspeccionManual, Incidente, PermisoTrabajo, Capacitacion, AccionCorrectiva, Manual |

### Servicio: `IAInspeccionService`

Integra la app con la **API de Anthropic (Claude)** para automatizar la valoración GTC 45 de una inspección:

| Método | Función |
|--------|---------|
| `AnalizarAsync(evidenciaUrl?, area, actividad, tarea, observacion?)` | Arma un prompt con el contexto GTC 45 (escalas ND/NE/NC, jerarquía de controles), adjunta la foto en base64 si existe, y hace `POST` a `https://api.anthropic.com/v1/messages` con la clave y el modelo configurados en `appsettings.json` (`Anthropic:ApiKey`, `Anthropic:Model`) |
| `ExtraerYParsearJSON(...)` | Busca el bloque JSON en la respuesta de texto de Claude (entre `{ }` o dentro de un bloque ` ```json `) |
| `LeerImagenBase64Async(...)` | Lee la foto local (jpg/png/gif/webp) y la convierte a base64 para enviarla en el mensaje |
| `SerializarResultado()` / `DeserializarResultado()` | Convierte el resultado a/desde JSON para guardarlo en caché en `InspeccionIA.ResultadoIA` |

`AnalisisIAResult` es el objeto que mapea la respuesta JSON de la IA: peligros identificados, clasificación, efectos posibles, controles existentes/faltantes, ND/NE/NC/NR (como texto, ej. `"A"`, `"EC"`, `"G"`), aceptabilidad, medidas de intervención, responsable y plazo sugeridos, hallazgo redactado, acción correctiva y EPP requerido — con propiedades calculadas para convertir los textos a los valores numéricos de la escala GTC 45 y derivar un color (`ColorNR`) para la UI.

Registrado en `Program.cs`:
```csharp
builder.Services.AddScoped<NormaChecklistService>();
builder.Services.AddScoped<IAInspeccionService>();
builder.Services.AddHttpClient(); // requerido por IAInspeccionService
```

> **Importante:** si `Anthropic:ApiKey` no está configurada, `AnalizarAsync` falla — el formulario de inspección debe seguir permitiendo captura 100% manual del riesgo (sin depender de la IA) para no bloquear el trabajo de campo.

### Rutas y páginas (`Components/Pages/HSEQ/Seguridad/MatrizRiesgos/`)

| Ruta (relativa a `/proyectos/{id}/hseq/seguridad/matriz`) | Archivo | Función |
|------|---------|---------|
| (raíz) | `MatrizRiesgosIndex.razor` | Contenedor/router del sub-módulo |
| — | `NavMatrizRiesgos.razor` | Barra de navegación: Dashboard, IPERV, Inspecciones, Biblioteca, Acciones, Evidencias, Mapa |
| `/dashboard` | `DashboardSST.razor` | KPIs de seguridad: riesgos activos, distribución por aceptabilidad, tendencias |
| `/iperv` | `MatrizIPERV.razor` | Tabla de riesgos identificados — filtrable por estado/NR, editable, con acciones de editar/eliminar/ver detalle |
| `/inspeccion-ia` | `NuevaInspeccionIA.razor` | Formulario de inspección + análisis IA: panel izquierdo con los datos de campo (área, actividad, tarea, responsable, inspector, fecha, observación, foto); panel derecho con el resultado de la IA en vivo (peligros, ND/NE/NC/NR, aceptabilidad, controles, medidas, hallazgo, acción) y un botón para generar/aprobar el riesgo IPERV a partir del análisis |
| `/biblioteca` | `BibliotecaPeligros.razor` | Consulta del catálogo de peligros genéricos, filtrable por área/actividad/tarea |
| `/acciones` | `AccionesMatriz.razor` | Gestión de acciones correctivas derivadas de riesgos activos |
| `/evidencias` | `EvidenciasMatriz.razor` | Galería/historial de evidencias fotográficas vinculadas a riesgos e inspecciones |
| `/mapa` | `MapaRiesgos.razor` | Mapa de riesgos: dispersión de NP (eje Y) vs NC (eje X), coloreado por nivel de aceptabilidad |

### Integración con otros módulos

- Las Inspecciones SST ya existentes (sección 26) pueden originar un `RiesgoIPERV` con `FuenteOrigen = InspeccionManual`.
- Un Incidente/Accidente puede originar un `RiesgoIPERV` con `FuenteOrigen = Incidente`, cerrando el ciclo entre "algo pasó" y "qué riesgo lo explica".

### Navegación

`NavSeguridad.razor` agrega la pestaña **"Matriz Riesgos"** → `/proyectos/{id}/hseq/seguridad/matriz`, junto a la nueva pestaña **"Res. 0312"** → `/proyectos/{id}/hseq/seguridad/resolucion0312` (`ChecklistResolucion0312.razor`, análogo a `ChecklistISO45001.razor` pero usando `Resolucion0312ChecklistData`).

---

## 32. Subproyecto: Plataforma de Evaluaciones HSE (Next.js)

> Este es el **segundo proyecto** del monorepo, independiente de la plataforma .NET. Tiene su propio stack, su propio proyecto de Google Cloud y su propio flujo de despliegue.

### Qué es

Aplicación web para **capacitaciones, evaluaciones de conocimiento y registro de asistencia** del área HSE/SST. Los colaboradores presentan evaluaciones y registran asistencia desde su computador o celular; el área de HSE/Calidad y RRHH administra todo desde un panel.

### Stack y ubicación

| Aspecto | Detalle |
|---|---|
| Carpeta | `evaluacion-hse/` |
| Framework | Next.js 15 + React + TypeScript |
| Datos | Firestore (Google Cloud) |
| Tipografía | Montserrat (Google Fonts) |
| Proyecto GCP | `renergeia-evaluaciones` (#64204106653) |
| Servicio Cloud Run | `evaluacion-hse` |
| URL producción | https://evaluacion-hse-64204106653.us-central1.run.app |

### Módulos

- **Público** — Portal (`/`), presentar evaluación (`/evaluacion/[id]`), registro de asistencia (`/asistencia`). Flujo del participante: datos personales → preguntas de conocimiento → retroalimentación del capacitador → firma digital (canvas) → envío → **resultado inmediato**. Si aprueba (nota ≥ 3.0/5.0) descarga su **certificado PDF** (generado con `pdf-lib` sobre `public/diploma-template.png`, nombre en Montserrat).
- **Panel de administración** (`/admin`, requiere login) — 6 pestañas: **Resultados, Evaluaciones, Dashboard, Asistencia, Personal, Usuarios**.
- **Roles** — `admin` (ve y gestiona todo) y `area` (ve solo su área: `hse`, `rrhh`).
- **Personal** — planta de personal + **matriz de asistencia ✓/✗** cruzando por cédula (asistencia registrada O evaluación presentada), con `% Asist.` y exportación a Excel.

### Despliegue (⚠ NO usar `--source .` desde la raíz)

`--source .` toma el `Dockerfile` .NET de la raíz y falla. El flujo correcto se ejecuta **desde `evaluacion-hse/`**:

```bash
cd evaluacion-hse
gcloud builds submit \
  --tag us-central1-docker.pkg.dev/renergeia-evaluaciones/cloud-run-source-deploy/evaluacion-hse \
  --project renergeia-evaluaciones --quiet
gcloud run deploy evaluacion-hse \
  --image us-central1-docker.pkg.dev/renergeia-evaluaciones/cloud-run-source-deploy/evaluacion-hse:latest \
  --region us-central1 --project renergeia-evaluaciones --allow-unauthenticated --port 8080 \
  --min-instances=1 --quiet
```

Hay un `.gcloudignore` en `evaluacion-hse/` que reduce el upload de ~491 MB a ~4 MB.

### Mejoras recientes (septiembre 2026)

- **Exportar asistencia a Excel** — botón "Exportar Excel" en la pestaña Asistencia (ruta `src/app/api/admin/asistencia/export/route.ts`, con `xlsx`), respeta los filtros activos (capacitación/departamento/búsqueda).
- **Rediseño del login** — "Capacitaciones e Inducciones de Renergeia", fondo verde translúcido, inputs azul claro, botón azul oscuro "Ingresar", texto de soporte del área de Calidad, logo principal nítido.
- **Certificado** — usa Montserrat incrustada para el nombre del participante.

### Operación — incidente de facturación (2026-09-30)

El servicio se cayó (503 *"The request failed because billing is disabled"*) porque la cuenta de facturación anterior de `renergeia-evaluaciones` (`019C0D-34F6D1-FA0CF4`) quedó inactiva. Se solucionó vinculándolo a la cuenta **activa** `01BA88-414724-57EEBB` (la misma de `renergeia-app`) y fijando **`min-instances=1`** (tras el corte, Cloud Run no escalaba desde cero y devolvía 429 "Rate exceeded" / "no available instance"). Diagnóstico: `gcloud billing projects describe renergeia-evaluaciones` (campo `billingEnabled`) y `gcloud logging read 'resource.type=cloud_run_revision AND resource.labels.service_name=evaluacion-hse'`.

### Documentación generada

- **Manual de usuario** — `docs/manual-evaluaciones/` — dentro de la plantilla corporativa `IN-SG-SS-007` (encabezado, tabla de control, índice, pie). Generado con **docx-js** (`build_manual.js`); capturas reales en `img/final/` (cédulas y correos difuminados). Cubre participante + administrador (paso a paso) + sección de "Buen uso".
- **Presentación** — `docs/presentacion-evaluaciones/` — PPTX de 17 diapositivas para HSE/RRHH, generada con **pptxgenjs** (`build_deck.js`).
- **Toolchain de documentos en este equipo** — no hay pandoc, LibreOffice ni Python real, y Word COM es inestable (se desconecta en foreground, se cuelga en ediciones complejas). Patrón confiable: construir el `.docx` con **docx-js**, convertirlo a PDF con **Word COM en background** (Open → `TablesOfContents.Update()` → `Save()` → `ExportAsFixedFormat(pdf,17)`), y renderizar/leer PDFs con **poppler** (`pdftoppm`, `pdftotext`).

---

## 33. Canal de WhatsApp — Webhook y configuración en Meta Business

### Arquitectura elegida

Se conecta **directo con la WhatsApp Cloud API de Meta, sin BSP** (no Twilio ni 360dialog): directo solo se pagan las tarifas de Meta. El webhook propio vive en `RenergeIA.Web/Services/WhatsApp/` (`WhatsAppOptions`, `WhatsAppClient`, `WhatsAppWebhook`, `WhatsAppConversacion`): endpoint `GET/POST /api/whatsapp` (`.AllowAnonymous()` + `.DisableAntiforgery()`), verificación por `hub.verify_token`, validación de firma `X-Hub-Signature-256` (HMAC-SHA256 del cuerpo crudo con el App Secret), **dedupe por `message.id`** y respuesta **siempre HTTP 200** ante errores propios (si no, Meta reintenta). El bot es de **menú, determinista** (sin IA decidiendo). Config por variables `WhatsApp__VerifyToken|AppSecret|AccessToken|PhoneNumberId`. Reglas de negocio de Meta que condicionan el diseño: solo se puede escribir libre dentro de las **24 h** desde el último mensaje de la persona; fuera de eso, **plantillas aprobadas**; desde el 01/10/2026 Meta cobra también los mensajes de servicio, con 1.000 gratis/mes por número.

### Prerrequisito de seguridad: passkey de cada usuario del Portfolio comercial

Antes de poder **conectar el número** en Meta Business (business.facebook.com → **Configuración → Usuarios → Personas**), Meta muestra el bloqueo rojo **"Passkey required / La llave de acceso no está activada"** y no deja administrar ni vincular activos (número de WhatsApp, Instagram) hasta que **cada persona con acceso al Portfolio active una passkey en SU cuenta**.

Cómo activarla (lo hace cada usuario, es seguridad personal — el agente IA nunca teclea contraseñas/passkeys):

1. Ir a **Centro de cuentas** → `accountscenter.facebook.com` o `accountscenter.instagram.com` → **Contraseña y seguridad**.
2. **No hay un botón "Llaves de acceso" suelto.** La opción está dentro de **"Autenticación en dos pasos"** → elegir la cuenta (Facebook/Instagram) → ahí aparece **"Llave de acceso" / "Passkey"** junto a app autenticadora y SMS.
3. Confirmar con biometría/PIN del dispositivo (Face ID, huella, Windows Hello).

**Gotchas detectados (2026-10-01):**
- La passkey debe activarse en **la MISMA cuenta que Meta Business marca en rojo** (p. ej. `lbecerra@renergeia.com`), no en otra cuenta de Instagram con la que se haya iniciado sesión en el Centro de cuentas. Si el aviso no se quita, revisar en "Perfiles y datos personales" con qué cuenta está la sesión.
- En un **PC de escritorio sin Windows Hello** a veces no se ofrece la opción → hacerlo desde la **app de Instagram/Facebook en el celular** (tiene sensor biométrico).
- **Cada usuario del portfolio** (Marcela, Diana, etc.) debe crear su propia passkey si va a administrar.

### Conexión realizada (octubre 2026) — paso a paso y datos definitivos

**Identificadores (no secretos — los secretos nunca van en este repo, que es público):**

| Activo | Valor |
|---|---|
| App de Meta | "Bot Renergeia" — **App ID `1867947977538846`** |
| Cuenta de WhatsApp (WABA) | **`1571718120841130`** |
| Número REAL (en uso desde 2026-11-03) | +57 312 8751116 — **Phone Number ID `1445794348613461`** |
| Número de PRUEBA (ya no lo usa la app) | +1 555-305-7165 — Phone Number ID `1384862258040037` |
| Usuario del sistema | "Bot Proyectos Renergeia" — `61595076063172` |
| Portfolio comercial | Renergeia Group — `2239149336895790` |

⚠ **Gotcha que costó días:** el App ID se transcribió mal desde un pantallazo del Business Manager (`…797…` en vez de `…977…`) y todos los comandos daban `Invalid Client ID` / error 190 como si la app no existiera. **Los IDs se confirman SIEMPRE por copiar/pegar**, nunca leídos de una captura. El WABA ID se obtiene fácil: en *Business Settings → Cuentas de WhatsApp*, al seleccionar la cuenta, la URL del navegador trae `selected_asset_id=<WABA_ID>`.

**Limitación de la cuenta:** la cuenta de la usuaria es de **solo-negocio** y no puede entrar a developers.facebook.com (`out_of_scope_redirect` / "No tienes acceso"). La App la creó **btodigital (Carlos Betancur)** con su Facebook personal; el App Secret y las pantallas del portal (API Setup, lista de números de prueba) son de ellos. **Pero el webhook NO necesitó el portal: se configuró por Graph API.**

**Pasos ejecutados (todos respondieron `{"success":true}`):**

1. **Usuario del sistema** (*Business Settings → Usuarios → Usuarios del sistema*): creado con acceso de Admin y con estos activos asignados en control total: la App, la cuenta de WhatsApp y la Messaging account.
2. **Token permanente**: *Generar token* → App "Bot Renergeia" → caducidad **Nunca** → permisos `whatsapp_business_messaging` + `whatsapp_business_management` (se muestra una sola vez; guardarlo en lugar seguro).
3. **Variables en Cloud Run** (las carga la usuaria desde SU terminal porque llevan secretos; el clasificador bloquea al agente):
   ```bash
   gcloud run services update renergeia-web --region us-central1 --project renergeia-app --update-env-vars WhatsApp__VerifyToken=...,WhatsApp__AppSecret=...,WhatsApp__AccessToken=...,WhatsApp__PhoneNumberId=1384862258040037
   ```
   Usar **`--update-env-vars`** (nunca `--set-env-vars`, que borra las demás). Armar el comando en el **Bloc de notas**: los dos errores reales fueron (a) pegar los placeholders literales (`TU_VERIFY_TOKEN`…) y (b) arrastrar texto pegado después del token → "Malformed access token".
4. **Webhook de la App por Graph API** (equivale a la pantalla WhatsApp → Configuración → Webhook del portal; exige el *app token* `APP_ID|APP_SECRET`, no sirve el token del usuario del sistema):
   ```bash
   curl -X POST "https://graph.facebook.com/v21.0/1867947977538846/subscriptions" -d "object=whatsapp_business_account" -d "callback_url=https://renergeia-web-577313322290.us-central1.run.app/api/whatsapp" -d "verify_token=<VERIFY_TOKEN>" -d "fields=messages" -d "access_token=1867947977538846|<APP_SECRET>"
   ```
   Al ejecutarlo, Meta hace el GET de verificación contra el servidor (que ya debe tener cargado el MISMO verify token) y devuelve `success:true`.
5. **Suscribir la cuenta (WABA) a la App** (este endpoint es al revés: NO acepta app token; va con el token del usuario del sistema):
   ```bash
   curl -X POST "https://graph.facebook.com/v21.0/1571718120841130/subscribed_apps" -d "access_token=<ACCESS_TOKEN>"
   ```

**Diagnóstico sin tocar secretos:** `GET /api/whatsapp?hub.mode=subscribe&hub.verify_token=cualquiera` → **403** = endpoint vivo y verify token cargado (**503** = falta el verify token). Mensajes entrantes: `gcloud logging read '… httpRequest.requestUrl:"/api/whatsapp"'` y buscar **POST** (los GET son solo verificaciones).

**Estado final (2026-10-20): ✅ FUNCIONANDO DE PUNTA A PUNTA.**

- La **lista de números de prueba** quedó resuelta: btodigital agregó el celular de la usuaria en *API Setup → campo "Para"* (el nº de PRUEBA **descarta en silencio** los mensajes de celulares fuera de esa lista, máx. 5 verificados — por eso los primeros "hola" nunca llegaban al servidor).
- El **token definitivo** quedó rotado y cargado: *Revocar tokens* (mata TODOS, incluido uno que se había expuesto) → *Generar token* (caducidad Nunca, permisos `whatsapp_business_messaging` + `whatsapp_business_management`) → recargar `WhatsApp__AccessToken` con `gcloud run services update … --update-env-vars`.
- **Prueba final superada**: "hola" al +1 555 → POSTs 200 de Meta en el servidor → **el bot respondió su menú en el WhatsApp de la usuaria**. (Un envío del bot genera además POSTs de estado enviado/entregado.)
- **Gotcha de operación**: un token revocado se manifiesta como `error 401 "Authentication Error" (code 190)` en los logs del `WhatsAppClient` **al enviar** — el webhook sigue recibiendo bien porque recibir no usa el token. Si el bot deja de responder pero los POST llegan, sospechar primero del token.

### Número real conectado (2026-11-03)

El +57 312 8751116 (SIM de Renergeia) quedó **Conectado** en la misma cuenta de WhatsApp (WABA `1571718120841130`) y la app lo usa desde la revisión `renergeia-web-00214`. Como el webhook está suscrito a nivel de WABA, el número nuevo recibió mensajes sin volver a suscribir nada. Cómo se hizo y lo que costó:

1. **El botón azul "Agregar" de *Configuración → Cuentas de WhatsApp* NO sirve**: solo ofrece *crear una cuenta de WhatsApp nueva* o *vincular la app WhatsApp Business*; un número en otra WABA no estaría conectado al bot.
2. **El Administrador de WhatsApp** (donde está "Añadir número de teléfono") no abre con la cuenta de solo-negocio de la usuaria ("No tienes acceso / Esta función aún no está disponible para ti"), igual que developers.facebook.com. Se usó la cuenta de **Facebook personal "Liz Becerra"**, a la que hubo que: (a) darle **acceso total** al portfolio y a la WABA, y (b) activarle **autenticación en dos pasos + llave de acceso** (sin eso Meta mantiene "No tienes acceso para realizar esta acción" aunque tenga acceso total).
3. Los enlaces directos (`/wa/manage/phone-numbers/?waba_id=…` y `/latest/whatsapp_manager/phone_numbers/?asset_id=<WABA>`) siguieron dando `reason=waba_access`; **lo que funcionó fue entrar por `https://business.facebook.com/latest/whatsapp_manager/overview?business_id=2239149336895790`** y desde ahí *Herramientas de la cuenta → Números de teléfono*. Ojo: esa interfaz usa otro `asset_id` (`1643922893980183`) para la misma cuenta; se confirma que es la correcta porque lista el +1 555.
4. **Añadir número de teléfono** (perfil: nombre visible, categoría, descripción; luego el número). Queda **"Sin verificar"** y el SMS NO se envía solo: pasar el mouse por el estado → **"Enviar código de verificación"** → Mensaje de texto → escribir los 6 dígitos. Queda **"Pendiente"**.
5. **"Pendiente" = falta registrarlo en la Cloud API** (no se puede desde la pantalla). Con el token del usuario del sistema y un PIN de 6 dígitos elegido por la usuaria (guardado por ella):
   ```bash
   curl.exe -X POST "https://graph.facebook.com/v21.0/1445794348613461/register" -d "messaging_product=whatsapp" -d "pin=<PIN>" -d "access_token=<ACCESS_TOKEN>"
   ```
   → `{"success":true}` y el estado pasa a **Conectado**. En PowerShell usar `curl.exe` (`curl` es alias de Invoke-WebRequest).
6. `gcloud run services update renergeia-web --region us-central1 --project renergeia-app --update-env-vars WhatsApp__PhoneNumberId=1445794348613461` (sin secretos; el token, el verify token y el App Secret no cambian).
7. Prueba: "hola" al número nuevo → POSTs 200 en los logs y respuesta del bot, sin errores.

Alternativa si la pantalla vuelve a bloquear: todo se puede hacer por Graph API con el token del usuario del sistema (`POST /<WABA>/phone_numbers` con `cc`, `phone_number`, `verified_name` → `request_code` → `verify_code` → `register`).

**Pendiente para producción:**

- Aprobación de Meta del **nombre visible** "Renergeia Group" (mientras tanto los avisos que inicia Helvis pueden fallar).
- **Método de pago** en *Administrador de WhatsApp → Configuraciones de pagos* (alerta "Falta un método de pago válido": sin él solo se responde, no se inicia conversación).
- **Verificar la empresa** para subir el límite de 250 conversaciones iniciadas por la empresa cada 24 h.
- Crear **plantillas aprobadas** para poder escribirle a la gente fuera de la ventana de 24 h.

### Cómo probar el webhook sin base de datos

En este equipo `dotnet` no está en el PATH (vive en `C:\Users\Luisa Becerra\.dotnet\dotnet.exe`) y no hay PostgreSQL local, así que la app completa no corre aquí. Para probar solo el webhook se levanta un `.csproj` temporal en el scratchpad que enlaza esos `.cs` con `<Compile Include>` y se prueba con `curl` + `openssl dgst -sha256 -hmac`. Cualquier cambio al webhook debe conservar la validación de firma, el dedupe y el 200 siempre.

---

## 34. Módulo de Costos integrado al Seguimiento de pagos (evolución septiembre–octubre 2026)

> Nombres visibles en la página (pedido de gerencia, 2026-10-03): el archivo de tesorería/Forecast Control se muestra como **"Seguimiento de pagos"** y la BOM como **"Presupuesto base"**. Solo cambió el texto visible (títulos, botones, Excel exportado); los identificadores del código (`LineaBOM`, `TesoreriaImportService`, tab `bom`…) no se tocaron.

### Una sola importación alimenta todo

El botón **Importar** (componente `ImportarTesoreria.razor` + `TesoreriaImportService`) lee el Excel semanal del Seguimiento de pagos (fecha del corte tomada del nombre `MM.DD.AAAA`, con advertencia si el archivo es anterior al ya cargado) y en una sola pasada actualiza:

1. **Flujo de Caja** (`PagosCorteSemanal`): reemplazo total por código de rubro y semana, con la memoria de clasificaciones (`MapeosCodigoTesoreria`).
2. **Compromisos**: órdenes de compra con sus hitos/facturas (`CompromisoCosto` + `HitoCompromiso`); E = aprobado, H = facturado, relleno verde en K = pagado. Alerta **Sobrepasada** si facturado − aprobado > $1.000 COP o > US$ 1. Las OC sin consecutivo (`CO_..._XXX`) son valor **presupuestado**, no comprometido. Las facturas sin código se asignan a mano y quedan recordadas (`AsignacionesTesoreria`). **Salarios** se muestra sin nombres (quincena → cargo → código de rubro); los pagos de impuestos DIAN no se importan; el **Proyectado (sin OC)** tiene su propia pestaña.
3. **Presupuesto**: `CostoService.SincronizarEjecutadoDesdeFlujoAsync` recalcula **Ejecutado** (flujo desde el inicio hasta la semana anterior, hora Colombia) y **Comprometido** (flujo desde la semana en curso, descontando las OC XXX vía `PresupuestadoSinOCAsync`), respetando la moneda de cada partida (COP/USD nativos; conversión por TRM solo si el código existe en una sola moneda).
4. **Histograma de Personal (Real)**: ver sección 35.
5. **Cortes para variaciones**: copia del flujo semanal en `CortesFlujoTesoreria`.

### Consolidado — Variación temporal y comparativo de semanas

- Las tablas **Variación temporal USD+COP / USD / COP** ya no se digitan: comparan dos cortes del Seguimiento de pagos ("Comparar cortes": el actual contra la semana anterior por defecto, o cualquier semana hacia atrás). Si el corte elegido no fue importado, se **deriva del documento cargado** (el archivo es acumulado): a un cierre X están pagadas las semanas anteriores a X. Estructura intacta: dos bloques Semana/Ingresos/Pagos/Caja + Variación (diferencia de Cajas) + Justificación. Los **Ingresos** siguen digitables hasta que exista la hoja de ingresos. La tabla **USD+COP se expresa en dólares** con la TRM de cierre del informe.
- El **Comparativo Semana N vs Semana M** (Presupuesto/Ejecutado/Comprometido/Disponible) tiene tres grupos: USD, COP y **USD+COP en dólares**, ambas semanas con la **misma TRM de cierre actual** (la variación refleja solo costos, sin efecto cambiario).

---

## 35. Histograma de Personal automático

- **Real**: ya no se digita. Sale de la nómina del Seguimiento de pagos (sección Salarios): personas distintas por cargo y mes (`PersonalHistogramaMes`, sin tope de 12 meses; la pantalla muestra 12 desde el mes/año elegido). La I y II quincena del mismo mes cuentan una vez; primas, seguridad social y liquidaciones no son personal; una persona con dos cargos en el mes cuenta en ambos cargos pero una sola vez en el total. Los nombres se normalizan (se quita " - PAGO …"); los parecidos se unifican solo con confirmación de la usuaria y la decisión queda recordada. Las celdas editadas a mano quedan marcadas (naranja) y se conservan entre importaciones.
- **Planificado**: se importa de la hoja **H PER** del Presupuesto base (máximo semanal de cada mes) con equivalencia cargo del archivo → cargo de la nómina (recordada), más edición manual. Los cargos nuevos de la nómina aparecen en 0.
- **Comparativo**: además del total, tabla por cargo Real/Planificado mes a mes.

---

## 36. Cronograma de Actividades (antes "WBS / Actividades")

- El módulo se renombró a **"Cronograma de Actividades"** en el menú, las tarjetas del proyecto y el título (la ruta `/wbs` se conserva).
- Las actividades de **nivel 1 son títulos de sección**: fondo gris, sin avance, fechas, disciplina ni estado, y no cuentan en las tarjetas (Activas/Completadas/En progreso/Con problemas).
- **"Cargar plantilla EPC"** lee el cronograma Timing Template `.mpp` embebido (`RenergeIA.Web/Plantillas/Cronograma_EPC_Template.mpp`) y desplaza las fechas al inicio planeado del proyecto; para cambiar la plantilla basta reemplazar ese archivo y publicar.
- **"Reiniciar plantilla" nunca borra avances del Informe Diario**: si la versión tiene registros, se crea una versión nueva con la plantilla y la actual queda Histórica.
- **Cantidades** (`/proyectos/{id}/wbs/cantidades`, botón en el encabezado del cronograma; desde 2026-12-01): cantidad total y unidad de cada actividad hoja de la versión vigente, que es lo que usa Helvis para pasar "hoy hincamos 20 pilotes" a %. Tres pantallas: lista (`CantidadesWBS.razor`: tarjetas, filtros por planta —leída del nombre de la actividad o de sus padres: "VL 1", "Planta 2"— y por estado, edición manual con motivo obligatorio si ya había total), importación (`ImportarCantidadesWBS.razor`, exige Editar en Cronograma) y detalle (`DetalleCantidadWBS.razor`: reportes en cantidad del Informe diario y de WhatsApp, por código WBS, e historial). Lector `ControlCantidadesParser` (hoja con encabezados Concepto + Descripción + Unidad + Propuestas/Ingeniería/Construcción, columnas por NOMBRE; "VL1" → "VL 1"; "VL" sola = total de las plantas; 0 = vacío) y `CantidadesCronogramaService`. Reglas: **regla de qué cantidad manda** elegible en la carga (Construcción → Ingeniería → Propuesta por defecto, Solo Ingeniería o Solo Construcción; se recuerda la última usada); varias filas en una actividad **se suman** si tienen la misma unidad y si no, conflicto sin cambio (así una actividad sin plantas recibe VL 1 + VL 2 + VL 3 + VL 4); las filas de total "VL" se omiten solas; la app **solo sugiere** cuando hay una única actividad que coincide por palabras (raíces de 5 letras) y planta —o que coincide con TODO su nombre propio, como "Hincado"—, nunca propone actividades de compra o despacho ("OC …", "Envío de material a obra …", que se eligen a mano) e ignora palabras genéricas (suministro, sistema, material, obra, envío), y si una actividad recibe filas de conceptos o descripciones distintos (concreto, acero y solado de la cimentación; trinchera SO, BT y MT) las devuelve a pendientes para que la persona elija; la asignación queda en `EquivalenciasCantidad` (por código WBS; código vacío = "no mide avance") y gana en la siguiente carga; cada cambio de total queda en `CambiosCantidadActividad` (antes → después, fuente, regla, archivo, filas, revisión Ing/Cons, motivo, usuario, avance antes → después). Con un total nuevo **lo ejecutado se conserva y el % se recalcula** (`CantidadEjecutadaAcumulada ÷ CantidadTotal`, tope 100, y se recalculan los padres); no se permite cambiar la unidad si ya hay cantidades ejecutadas. Una reprogramación desde .mpp copia por código el total, la unidad y lo ejecutado de la versión anterior (`CopiarCantidadesAsync`). **Villanueva (COS6VL):** su cronograma vigente tiene 95 actividades hoja y NO separa las plantas (una actividad por tipo de trabajo, p. ej. `1.5.2.3 Hincado`): las filas VL 1–VL 4 se suman en ella (hincado = 306 + 327 + 322 + 326 = 1.281 und). Con el Excel del 13.11.26 la carga sugiere solo 10 filas (hincado, premoldeados MT, transformador de SSAA y una de fibra); las demás se asignan a mano porque el Excel trae materiales y el cronograma trabajos. Migración `AddCantidadesCronograma` (solo tablas nuevas). Maqueta: claude.ai/artifact/5Kz9MN1nEDEzpbRMDkrPHg.

---

## 37. Módulo Compromisos — actas de reunión (desde 2026-10-20)

Ítem corporativo **Compromisos** (`/actas`, páginas en `Components/Pages/Actas/`) que consolida el sistema anterior "Actas IA" (carpeta local + Firebase `actas-renergeia`) **sin tocarlo**: la usuaria decide cuándo apagar el sistema viejo.

- **Entidades** (migración `AddModuloActasCompromisos`, solo tablas nuevas): `ActaReunion`, `CompromisoReunion` (IdOrigen único `<códigoActa>-NN`), `ActualizacionCompromisoReunion` (historial solo-agregar; Origen Web/WhatsApp/Migracion), `ComentarioActaReunion`, `ArchivoActaReunion` (Word/PDF como bytea), `RegistroSeguimientoActa`, `ProyectoActa` (catálogo con alias; FK opcional a `Proyecto`), `LoteImportacionActas` (respaldo + reversión).
- **Dos formas de cargar**: (1) **Importar paquete ZIP** (`ActasZipParser` + `ActasImportService`): simulación primero, aplicación idempotente, continuidades resueltas al compromiso raíz, fechas descriptivas conservadas como texto, reversión por lote bloqueada si hay gestión posterior en la app; (2) **Subir actas (Word)** una a una (`ActasWordParser`, formato FO-SG-GC-021, máx. 20 por carga): **complementa y nunca reescribe**; los compromisos salen SOLO del acta interna; las filas de Seguimiento quedan como actualización sin cambiar el estado.
- **Vistas**: lista y detalle de actas (descarga Word/PDF, comentarios), **tablero** (propios vs recordatorios a clientes, semáforo 7 días, cierre con nota + autor, agrupar por área/persona/proyecto) y **Seguimiento por persona** (`/actas/seguimiento`, `SeguimientoPersonas`): % de cumplimiento = cerrados ÷ total asignado, solo responsable principal, solo compromisos propios de Renergeia, nombres unificados automáticamente; **proyecto efectivo** calculado desde el código COSxxx o la etiqueta `[Proyecto]` del texto.
- Detalle de reglas en el registro de aprendizajes (2026-10-20 y 2026-10-26) y en `docs/manual/17-compromisos.md`.

---

## 38. Helvis — asistente de WhatsApp (Etapas 1, 2, 3 y 5)

Sobre el webhook de la sección 33 se construyó **Helvis**, el asistente de Renergeia por WhatsApp. Código en `Services/WhatsApp/` (`WhatsAppConversacion.cs` + `.Reporte.cs` + `.Revision.cs` + `ReporteTexto.cs`) y panel `/helvis` (`Pages/Helvis/PanelHelvis.razor`).

- **Identidad = celular** (`ContactoHelvis.Telefono`, solo dígitos con indicativo, ej. `573187222977`): sin registro en Contactos no se entrega información. **Todo mensaje** entrante y saliente queda en `MensajeHelvis` (`WaMessageId` único = deduplicación persistente). Migraciones: `AddHelvisBase`, `AddHelvisProyectoActivo`, `AddHelvisOpcionPendiente`, `AddHelvisReportesYBloqueos`.
- **Panel `/helvis`**: Contactos (nombre, celular, cargo, proyectos, 5 permisos, pausa), Conversaciones (hilo estilo chat, hora Colombia), Asignaciones de actividades, y enlace directo `/helvis?conversacion=<telefono>` desde los avisos.
- **Lo que hace hoy (iniciado por la persona)**: saludo por nombre la primera vez del día; selector de proyecto y menú por permisos; consulta de avance; **reporte de avance** por texto natural ("hoy hincamos 80 pilotes", "35 %", "8 personas 9 horas") que queda como `ReporteAvanceHelvis` en borrador y **solo toca el avance oficial al Confirmar**; **fotos** (`FotoHelvis`, bytes en la BD) que salen en el Informe diario y su PDF; "Terminé por hoy" → informe **EnRevision** con botones Aprobar/Devolver a los `PuedeAprobar`; **bloqueos** → `Restriccion` RES-### del proyecto con aviso a `RecibeBloqueos`; número desconocido → aviso a los administradores con nombre del perfil y enlace al panel.
- **Lo que NO hace todavía**: mensajes que Helvis inicie por horario (Etapa 4): exige **plantillas aprobadas por Meta**; mientras tanto los avisos a aprobadores pueden fallar con 131037 o fuera de la ventana de 24 h.
- **Espejo del bot**: `docs/helvis/panel-conversacion.html` (84 mensajes del bot, pestaña "Editar respuestas"; las respuestas editadas por la usuaria se copian al código y se marcan `aplicado`). **Cualquier cambio a un texto del bot se hace en el código y en el panel en el mismo commit.**
- **Prueba sin Meta**: simulador (EF InMemory + `HttpMessageHandler` falso) con 10 escenarios; su salida alimenta la pestaña "Reporte, revisión y bloqueos" del panel.
- **Número real** +57 312 8751116 conectado el 2026-11-03 (Phone Number ID `1445794348613461`, misma WABA `1571718120841130`; rev 00214). Pendientes con Meta en la sección 44.

- **Especificación funcional** (ahora en el repositorio): `docs/helvis/ESPECIFICACION_HELVIS.md` (v1.1). Su **sección 21** describe la **Etapa 4** aprobada por la usuaria el 2026-12-02 y aún no construida: confirmación de la jornada a las 12:00 m., pedido del reporte al cierre, seguimiento de la aprobación y correcciones, todo siguiendo la **cadena de mando configurable por proyecto** (Villanueva: Coordinador Eduard Rodríguez → Jefe de obra Luisa → Project manager Yesid → Directora de operaciones Michelle), con tiempos de espera y horario por proyecto. Maqueta: claude.ai/artifact/LnPyvr75s1uhZFB4NhR4yQ.

---

## 39. Centro de control — una sola fuente de indicadores

Inicio (`Home.razor`) y Dashboard del proyecto mostraban avances distintos. Desde el 2026-10-21 **`PortafolioService`** calcula todo por proyecto y ambas pantallas lo consumen:

- Avance programado/real = `DatosCurvaSAsync` (igual a la Curva S y a las tarjetas); **brecha** en puntos porcentuales e **índice de cumplimiento** = real ÷ programado (no es SPI de valor ganado: el `.mpp` no trae costos).
- Fecha proyectada = fin del cronograma vigente vs contractual = `Proyecto.FechaFinPlaneada`; costos en COP desde las partidas; sobrecosto = Σ por código de max(0, ejecutado + comprometido − presupuesto); bloqueos = `Restriccion` abiertas (vencida si `FechaCompromiso` < hoy).
- **Estado** con umbrales PROPUESTOS (pendientes de aprobación de gerencia): Crítico si retraso > 30 d, brecha ≤ −10 p.p. o bloqueo vencido con brecha ≤ −3; En riesgo si retraso > 0 o brecha ≤ −3; aparte "Por iniciar" (solo si la fecha de inicio es futura) y "Sin información". La calidad del dato se muestra separada del desempeño.
- Inicio: dona de estados, presupuesto vs costo al cierre, avance real vs programado (`renderPortafolio`). Dashboard: `AvanceActividades` (semanas con slider, línea de Hoy, filtro por área con su responsable, próximas N días; clic en la Curva S salta a esa semana) y `PresupuestoProyecto`.
- Gotchas: `app.js` se sirve con huella vía `@Assets["js/app.js"]` (nunca ruta fija); la Curva S del dashboard se asegura con `AsegurarCurvaAsync`; toda llamada JS opcional va en try/catch.

---

## 40. Usuarios y permisos por proyecto y módulo (`/configuracion/usuarios`)

Hasta el 2026-10-29 todas las páginas solo tenían `[Authorize]`. Ahora:

- **Tablas** (migración `AddPermisosUsuarios`): `ProyectosUsuario`, `PermisosUsuario` (usuario + proyecto o corporativo + módulo + `NivelAcceso` Ninguno/Ver/Editar/Aprobar), `PerfilesAcceso`/`PermisosPerfil` (plantillas que se copian al usuario), `BitacoraAccesos`; en `AspNetUsers`: `PermisosConfigurados`, `PerfilAccesoId`, `UltimoIngreso`.
- **Regla por ruta** en `Core/Helpers/ModulosAcceso.RequisitoDeRuta`: `/proyectos/{id}/<segmento>` → módulo; crear/nuevo/editar → Editar; `/actas`, `/helvis`, `/hseq` → corporativos; **una ruta no mapeada exige Administrador** (toda página nueva debe seguir los patrones o agregarse allí). `GuardiaAcceso` la aplica en `MainLayout` antes de dibujar; `PermisosService` (caché 1 min) entrega el `AccesoUsuario` que filtran el menú, el inicio (oculta cifras de dinero sin Costos), proyectos y HSEQ.
- Decisiones de la usuaria: niveles Ver/Editar/Aprobar; HSEQ por área; contraseña fijada por el admin; perfiles editables; un usuario con `PermisosConfigurados = false` conserva acceso total hasta que se guarde en el panel. Aprobar un informe y validar un documento exigen Aprobar. Login bloquea inactivos y registra el último ingreso.
- ⚠ El `DatabaseSeeder` trae contraseñas fijas en el repo público: deben cambiarse desde el panel.

---

## 41. Respaldos automáticos de la base de datos

Hasta el 2026-10-29 `renergeia-db` (Cloud SQL, POSTGRES_15) no tenía copias. Ahora:

- **Capa 1**: copias automáticas diarias 00:00 Colombia, 30 retenidas + PITR 7 días.
- **Capa 2**: workflow `respaldo-db-diario` (`infra/respaldos/respaldo-db-diario.yaml`) disparado por Cloud Scheduler a la 01:00 Colombia, que exporta la base a `gs://renergeia-app-respaldos-db/AAAA/MM/renergeia_AAAA-MM-DD_HHMM.sql.gz` (retención 90 d) con la cuenta `respaldo-db@` de permisos mínimos.
- Respaldo extra antes de una carga masiva o migración riesgosa: `gcloud scheduler jobs run respaldo-db-diario --location=us-central1 --project renergeia-app`.
- **Nunca restaurar encima de la base en uso**: siempre en una instancia o base aparte. Procedimiento en `directives/respaldos_base_datos.md`.

---

## 42. C3 · Avance de facturación (Costos, 2026-11-14)

Pestaña **C3** del módulo de Costos (`CostosFacturacion.razor`, `FacturacionService`, cálculo puro en `Core/Helpers/CalculoFacturacion`), construida a partir del Excel `LMSGE-CFOG01 - Control de Facturación`:

- **Entidades** (migración `AddFacturacionC3`): `ContratoFacturacion` (valor de venta editable, % de obra y de hitos, plazo de pago), `ItemFacturacion` (ligado a actividades del cronograma por **código WBS**, para sobrevivir reprogramaciones), `CorteFacturacion` (Mensual/Anticipo; Borrador → ActaGenerada → Facturada; totales congelados al generar el acta) y `DetalleCorteFacturacion`.
- **Reglas**: 80 % por avance de obra + 20 % por hitos finales (culminación mecánica 5, sustancial 5, aceptación provisional 10); anticipo amortizado en el mismo % de cada factura; régimen IVA pleno / AIU 14-1-5 (IVA solo sobre la U) / exento; % sugerido por ítem = promedio ponderado por duración desde el cronograma, ajustable a mano.
- **Acta imprimible** en `/proyectos/{id}/costos/acta/{corteId}` con **formato provisional** (la usuaria entregará el oficial). Registro manual de factura con fecha estimada de pago.
- El **Consolidado** toma los Ingresos del flujo de caja de las facturas del C3 y deja de permitir digitarlos cuando el proyecto tiene facturas.

---

## 43. Documentación generada (manuales y presentaciones)

| Documento | Fuente | Cómo se regenera |
|---|---|---|
| Manual de usuario (20 capítulos) | `docs/manual/*.md` | `node docs/build-pdf/build.js usuario` → PDF con portada y colores de marca |
| Manual general para gerencia | `docs/manual-general/Manual-General-RenergeIA.md` | `node docs/build-pdf/build.js general` |
| Instructivo Helvis | `docs/instructivo-helvis/Instructivo-Helvis-WhatsApp.md` | `node docs/build-pdf/build.js helvis` |
| Los tres en la **plantilla oficial Word** MA-SG-GC-001-A + `Pendientes.docx` | mismos Markdown + `docs/build-word/preliminares/*.md` | `powershell -File docs/build-word/generar.ps1` → `docs/word/*.docx` (campos de control documental quedan en amarillo) |
| Manual de Evaluaciones HSE | `docs/manual-evaluaciones/` | `build_manual.js` (docx-js) |
| Presentaciones (gerencia, evaluaciones) | `docs/presentacion-*/build_deck.js` | `node build_deck.js` (pptxgenjs) |

Reglas: nunca escribir "BOM", "Tesorería" ni "Forecast Control" en manuales (usar "Presupuesto base" y "Seguimiento de pagos"); no editar PDF ni `.docx` a mano salvo los campos en amarillo; al cambiar un módulo se actualiza su capítulo y se regenera.

---

## 44. Estado actual y pendientes (diciembre 2026)

> Fotografía de **dónde vamos** al 2 de diciembre de 2026. El detalle técnico de cada módulo está en su sección o en el "Registro de aprendizajes" de `CLAUDE.md`; aquí va el resumen para retomar el trabajo.

### Revisiones en producción

| Plataforma | Revisión | Último cambio desplegado |
|---|---|---|
| RenergeIA (.NET) — `renergeia-web` | `renergeia-web-00221` | Proyecto general (Villanueva = suma de sus plantas) y archivos en la base de datos (2026-12-01) |
| Evaluaciones HSE — `evaluacion-hse` | `evaluacion-hse-00062` | Área Calidad y opción "Otra…" en el editor (2026-11-29) |

### Dónde vamos — lo construido desde octubre de 2026

| Fecha | Módulo / cambio | Estado | Dónde está el detalle |
|---|---|---|---|
| 2026-10-20 | **Compromisos** (`/actas`): actas de reunión y compromisos migrados de Actas IA, importador ZIP con simulación y reversión, tablero y vista gerencial | En producción | Aprendizaje 2026-10-20 |
| 2026-10-21 | **Centro de control** (inicio) y Dashboard con una sola fuente de indicadores (`PortafolioService`): estados, brecha, fecha proyectada, costo al cierre, bloqueos | En producción (umbrales por aprobar) | Aprendizaje 2026-10-21 |
| 2026-10-22 → 11-11 | **Helvis (WhatsApp)**: contactos y permisos, historial, menú por proyecto, reporte de avance conversacional, fotos, revisión del informe (aprobar/devolver), bloqueos → restricciones, respuestas editadas por la usuaria | En producción con número real | §33 y aprendizajes 2026-10-22, 10-29, 11-03, 11-09 |
| 2026-10-26 | **Compromisos**: carga de actas Word una a una y **Seguimiento por persona** con % de cumplimiento | En producción | Aprendizajes 2026-10-26 |
| 2026-10-29 | **Respaldos automáticos** de la base de datos (copias diarias + exportación diaria a Cloud Storage) | Activo y probado | `directives/respaldos_base_datos.md` |
| 2026-10-29 | **Usuarios y permisos** por proyecto y módulo (`/configuracion/usuarios`): niveles Ver/Editar/Aprobar, perfiles, bitácora | En producción | Aprendizaje 2026-10-29 |
| 2026-10-28 → 10-30 | **Manuales**: general, de usuario e instructivo de Helvis en PDF con colores de marca y en la plantilla oficial de manuales (Word) | Borrador cargado en SharePoint | `docs/build-pdf`, `docs/build-word`, `docs/word/` |
| 2026-11-03 | **Número real de Helvis** +57 312 8751116 conectado | En producción | §33 "Número real conectado" |
| 2026-11-14 | **C3 · Avance de facturación** en Costos: contratos, ítems ligados al cronograma, cortes mensuales, AIU/IVA/anticipo, acta imprimible; los ingresos del Consolidado salen del C3 | En producción (acta con formato provisional) | Aprendizaje 2026-11-14 |
| 2026-12-01 | **Cantidades del cronograma** (`/proyectos/{id}/wbs/cantidades`): importación del Excel de control de cantidades con vista previa, regla de qué cantidad manda, memoria de asignaciones e historial; edición manual y detalle con los reportes en cantidad | En producción (`renergeia-web-00219`); falta la primera carga real con Juan / Yesid | §36 |
| 2026-12-01 | **Archivos subidos en la base de datos** (evidencias de checklists, auditorías e inspección con IA; Documentos; Control de ingreso): antes se perdían en cada despliegue | En producción (`renergeia-web-00220`) | Aprendizaje 2026-12-01 |
| 2026-12-01 | **Proyecto general** (`/proyectos/{id}/general`): un proyecto suma a sus plantas (Villanueva → VL 1…VL 4) con pesos iguales: avance, Curva S, costos, restricciones, informes y documentos; cantidades repartidas por planta | En producción (`renergeia-web-00221`); falta crear VL 1–VL 4 y cargar sus cronogramas | §45 |
| 2026-12-02 | **Helvis Etapa 4 especificada**: cadena de mando configurable por proyecto (Villanueva: Eduard → Luisa → Yesid → Michelle), confirmación de jornada, pedido de reporte, aprobación, correcciones y reporte incompleto | Especificada y aprobada; **sin construir** (falta construir y plantillas de Meta) | `docs/helvis/ESPECIFICACION_HELVIS.md` §21 |
| 2026-11-05 → 11-29 | **Evaluaciones HSE**: áreas base (HSE, Recursos Humanos, Calidad) y opción "Otra…" en el editor | En producción (`evaluacion-hse-00062`) | Aprendizaje 2026-11-05 |

### Qué tenemos pendiente

**Lo más urgente (resumen al 2 de diciembre de 2026)**

1. **Cambiar las contraseñas** que estuvieron escritas en el repositorio público (RenergeIA: `admin@renergeia.com` y la cuenta de Luisa; Evaluaciones HSE: administrador). El código ya no las tiene, pero siguen en el historial de GitHub.
2. **Villanueva:** crear VL 1–VL 4, cargar sus cronogramas y marcar Villanueva como proyecto general; decidir qué pasa con lo ya cargado en Villanueva.
3. **Avisar a HSEQ y Documentos** que vuelvan a subir los archivos cargados antes del 01/12/2026.
4. **Cantidades:** primera carga del control de cantidades con Juan y Yesid.
5. **Helvis:** registrar al equipo de obra (hoy solo Eduard), trámites de Meta (nombre visible, verificación, plantillas) y construir la Etapa 4 ya especificada.
6. **Word de los manuales:** regenerarlos cuando aparezca la plantilla `MA-SG-GC-001-A.docx`.

**Villanueva: proyecto general, plantas y cantidades (lo más próximo, diciembre 2026)**

- [ ] **Crear los 4 proyectos de las plantas** (sugerido "Villanueva VL 1" … "Villanueva VL 4": el nombre debe llevar "VL N" para que la importación de cantidades reconozca la planta de cada fila).
- [ ] **Cargar el cronograma (.mpp) de cada planta** y el **cronograma general de referencia** en Villanueva (sus actividades sin duración salen como hitos en el panel).
- [ ] En **Villanueva → Editar → Tipo de proyecto**, marcarlo como **Proyecto general** y elegir sus 4 plantas.
- [ ] **Decidir qué pasa con lo que ya tiene el proyecto Villanueva** (cronograma de 95 actividades, informes diarios, costos, documentos, restricciones): el panel general **solo suma las plantas**, no lo que esté cargado en el propio general. Opciones: dejarlo como histórico, o volver a cargarlo en la planta que corresponda.
- [ ] **Primera carga real del control de cantidades** con Juan y Yesid, desde **Cronograma → Cantidades** del general (así cada fila VL 1–VL 4 va a su planta). Antes deben confirmar: la regla de qué cantidad manda (por defecto Construcción → Ingeniería → Propuesta), con qué material se mide cada actividad que agrupa varios (cimentación del CT, canalizaciones, vías) y para qué es la hoja "Ejecución" del Excel. Revisar antes de guardar la fila 26 (cobre desnudo dentro de "Suministro de fibra óptica") y los premoldeados MT.
- [ ] **Helvis con las plantas**: asignar a cada persona de obra el proyecto de su planta (VL 1…VL 4) en `/helvis`, para que reporte sobre el cronograma correcto.
- [ ] Confirmar si los **pesos iguales** (25 % por planta) se mantienen o se cambian a presupuesto o capacidad (es un cambio en `ProyectoGeneralService`).

**Archivos que se perdieron en despliegues anteriores**

- [ ] **Avisar a HSEQ y a Documentos** que vuelvan a subir lo que habían cargado antes del 1 de diciembre de 2026 (evidencias de checklists ISO 9001/14001/45001 y Resolución 0312, auditorías por norma, inspección con IA, versiones de documentos y documentos de control de ingreso). Esos archivos no se pueden recuperar; desde la revisión 00220 se guardan en la base de datos y ya no se pierden.

**Decisiones o insumos de la usuaria / gerencia**

- [ ] **Centro de control:** aprobar los umbrales de estado (Crítico / En riesgo) que hoy son una propuesta.
- [ ] **C3:** enviar el **formato oficial del acta** de avance para reemplazar el provisional.
- [ ] **Helvis:** decisión K (vigencia de la selección de proyecto: 12 h, como está hoy, o hasta el fin del día).
- [ ] **Compromisos:** vincular a mano los proyectos del catálogo de actas que no coinciden por código, decidir cuándo apagar el sistema anterior (Actas IA / Firebase) y hacer después la auditoría de Firebase.
- [ ] **Documentos:** confirmar la regla cuando la app y el Excel difieren (hoy gana lo editado en la app, con opción "Usar Excel").
- [ ] **Costos:** reconfirmar que La Soberana es el único proyecto con codificación antigua, y definir los % del semáforo de desfase y las alertas del Presupuesto base vs Real.
- [ ] **Manuales:** revisar `docs/word/Pendientes.docx` (puntos por confirmar), que control documental complete los campos en amarillo (código, proceso, custodio, firmas) y pasar los documentos de la carpeta temporal de SharePoint a la carpeta oficial.

**Helvis — Etapa 4 (especificada el 2026-12-02, sin construir; `docs/helvis/ESPECIFICACION_HELVIS.md` §21)**

- [x] Decidido el 2026-12-02: aprueba primero el **jefe de obra (Luisa)** y luego el **project manager (Yesid)**; las **plantas VL 1–VL 4 usan la cadena de Villanueva general**; **se trabaja domingos y festivos**; un **reporte incompleto lo completa el jefe de obra** (secuencia propuesta en la §21.7 de la especificación).
- [x] Confirmada (2026-12-02) la regla de reporte incompleto (§21.7): aviso al coordinador con la lista de faltantes, a los 30 min al jefe de obra para que lo complete, informe marcado «Incompleto» hasta cerrarlo, trazabilidad de quién completó qué, y **quien completa el informe no lo aprueba** (pasa al project manager).
- [ ] La usuaria registra en Helvis a los demás **responsables de frente** (por ahora solo el coordinador mecánico Eduard Rodríguez) en los espacios de la cadena.
- [ ] Construir: cadena de mando por proyecto en el panel, motor de seguimientos con Cloud Scheduler, pestaña «Programados» y envío por plantilla fuera de la ventana de 24 h. Puede encenderse primero en modo «solo dentro de 24 horas».
- [ ] Redactar y enviar a Meta las **6 plantillas** (jornada, reporte, aprobación, corrección, bloqueo, número desconocido) cuando estén aprobados el nombre visible y la verificación de la empresa.

**Helvis en producción (trámites ante Meta)**

- [ ] Aprobación del **nombre visible** "Renergeia Group" (hoy en WhatsApp se ve "BOT Renergeia").
- [x] **Método de pago** registrado por IT (Mastercard ···4416, moneda **COP**, facturado a Renergeia Colombia SAS). Pendiente: captura de *Administrador de WhatsApp → Configuración de pagos* que confirme que quedó asignado a la cuenta de WhatsApp **ID 1571718120841130** (+57 312 8751116), y la factura mensual de Meta.
- [ ] **Verificar la empresa** para subir el límite de conversaciones iniciadas por la empresa.
- [ ] **Plantillas aprobadas** → Etapa 4: mensajes que Helvis envía solo (recordatorios por horario, avisos fuera de la ventana de 24 h).
- [ ] **Línea Claro**: bajar la eSIM al plan mínimo o prepago **conservando el número** (solo debe recibir los SMS/llamadas de verificación de Meta; no usa datos ni minutos). La eSIM no se activa en la app de WhatsApp de ningún celular.
- [ ] **Uso en obra**: registrar en `/helvis` a las personas de obra, asignarles actividades, cargar **cantidades y unidades** del cronograma con **Cantidades → Importar control de cantidades** (Juan / Yesid deben confirmar la regla de qué cantidad manda, con qué material se mide cada actividad que agrupa varios —cimentación del CT, canalizaciones, vías— y para qué es la hoja "Ejecución" del Excel; el cronograma de Villanueva no separa plantas, así que VL 1–4 se suman) y hacer una prueba real completa (reporte, foto, "Terminé por hoy", aprobación). Primer uso real: Juan Francisco, 09/11/2026.
- [ ] Decisiones L, M, N y O del panel de revisión (además de K). S04: si se quiere el nombre y la empresa del número desconocido como datos aparte, programar un paso que los pregunte (hoy llega el nombre del perfil de WhatsApp y el enlace a la conversación).

**Costos mensuales estimados de Helvis** (25–30 usuarios; enviados a IT el 11/11/2026):

| Concepto | Uso normal / mes | Tope sugerido |
|---|---|---|
| Meta – WhatsApp Business (COP 2,95 por mensaje que envía el bot; 1.000 respuestas gratis al mes; lo que escriben las personas no cuesta) | ≈ COP 50.000 | COP 100.000 |
| IA, cuando se active: API de Claude Haiku 5.5 **o** OpenAI gpt-6-luna (ambas US$ 0,10 / 0,50 por millón de tokens) | ≈ US$ 10 | US$ 20 |
| Línea Claro (mantener el número) | Plan mínimo / recarga | — |

**IA en Helvis (propuesta aprobada en concepto, no iniciada)**

- [ ] IT crea la cuenta de **API** (recomendada console.anthropic.com) con saldo prepagado y tope de US$ 20/mes. Una suscripción de chat (Pro, Plus, Business) **no** sirve para conectar el bot.
- [ ] Fase 1: la IA entiende el texto libre del reporte y redacta respuestas naturales; el código sigue validando y guardando (nada se guarda sin confirmación). Fase 2: consultas con análisis ("¿cómo vamos?"). Fase 3: causas de atraso y planes de acción (§10 de la especificación).

**C3 · Avance de facturación (además del acta oficial)**

- [ ] Prueba con datos reales por la usuaria (La Soberana → Costos → C3).
- [ ] Recibir el **audio** de indicaciones transcrito (no se procesan audios) y ajustar.
- [ ] Definir si el **anticipo lleva IVA** (hoy va sin IVA, como en el Excel).
- [ ] Importar los ítems desde el Excel de Control de Facturación (hoy se crean en pantalla).
- Referencias: maqueta claude.ai/artifact/Rn9xpMcB4eqSFyfBCKgoKv · página del acta `/proyectos/{id}/costos/acta/{corteId}` · cálculo en `Core/Helpers/CalculoFacturacion.cs`.

**Traslado de cuentas a la empresa** (inventario del 14/11/2026: hoy todo está a nombre de la cuenta personal de la usuaria)

- [ ] Cuenta de Google corporativa y **cuenta de facturación de Google Cloud con tarjeta de la empresa**. La facturación actual `01BA88-414724-57EEBB` es personal y paga `renergeia-app` y `renergeia-evaluaciones`; cambiar ambos proyectos sin dejarlos ni un momento sin facturación.
- [ ] Cuenta corporativa como **dueña** de `renergeia-app`, `actas-renergeia` y `renergeia-evaluaciones` (este último hoy tiene como único dueño a una persona externa, Carlos Betancur).
- [ ] Nueva **clave de Gemini** desde la cuenta corporativa (hoy en el proyecto personal `gen-lang-client-0547009183`).
- [ ] **GitHub**: transferir `luisabecerra22/RenergeIA` a una organización de la empresa y ponerlo **privado**.
- [ ] **Meta**: dar administración a una persona de la empresa (hoy se usa el Facebook personal "Liz Becerra"; la app "Bot Renergeia" la administra btodigital).
- [ ] **Dominio**: publicar la plataforma en un subdominio de la empresa (sugerido `app.renergeia.com`, y `evaluaciones.renergeia.com` para Evaluaciones HSE). El DNS de `renergeia.com` está en **GoDaddy** (servidores `domaincontrol.com`). Opción recomendada: **asignación de dominio de Cloud Run** (sin costo extra; Google la marca como vista previa): se verifica la propiedad del dominio con un registro TXT, quien administre GoDaddy agrega el CNAME `app → ghs.googlehosted.com` (y `evaluaciones` igual), y el certificado HTTPS sale solo (de 15 min a unas horas); no requiere comprar dominio. Alternativa empresarial: balanceador de carga de Google (≈ US$ 18–25/mes), solo si después se quieren restricciones por red. Un dominio propio acorta el enlace pero no hace la app más privada: eso lo siguen haciendo el inicio de sesión y los permisos. La URL `run.app` sigue funcionando, así que nada se rompe; después, actualizar `WhatsApp__UrlApp` para que los enlaces de Helvis usen el dominio (el webhook en Meta puede quedarse con la URL vieja). **Falta definir:** quién tiene el acceso a GoDaddy (la usuaria, sistemas o un proveedor) y el nombre definitivo del subdominio (`app`, `gestion` o `renergeia`).

**Seguridad y operación**

- [x] **Contraseñas fuera del código** (2026-12-02): `DatabaseSeeder` ya no trae contraseñas ni correos; la primera cuenta de administrador solo se crea en una base nueva y con `Seed__AdminPassword` (y `Seed__AdminEmail`) definida en el entorno. En `evaluacion-hse` se quitó la contraseña de `HANDOFF.md` y el valor por defecto de `scripts/seed.ts` (exige `ADMIN_PASSWORD`).
- [ ] **Cambiar esas contraseñas** (siguen en el historial público de GitHub): en RenergeIA las cuentas `admin@renergeia.com` y la de Luisa (panel de usuarios), y en Evaluaciones HSE la del administrador (pestaña Usuarios o Mi cuenta). Hasta entonces cualquiera que lea el historial del repositorio podría entrar.
- [ ] Configurar los permisos de cada usuario: mientras no se guarden, conservan el acceso total.
- [ ] **CI/CD con GitHub Actions**: la service account ya existe; faltan los roles IAM, la key como secreto `GCP_SA_KEY` y el workflow (ver `TRASPASO-Y-ESTADO.md` §5). Evitaría además las subidas lentas desde este PC: el deploy del 14/11/2026 falló dos veces porque la subida (~240 MB) superó 5 minutos; se resolvió con `CLOUDSDK_CORE_HTTP_TIMEOUT=3600` antes de `gcloud run deploy`.
- [x] **Instructivo de Helvis v2.0** y **capítulo 19 del manual** actualizados el 2026-12-02 (reporte de avance, fotos, bloqueos, revisión, pestaña Reportes, número real, cantidades y Etapa 4 especificada) y sus **PDF regenerados**. Falta regenerar los **Word** en la plantilla oficial: el archivo `Downloads/MA-SG-GC-001-A.docx` ya no está en el equipo (`generar.ps1 -Plantilla <ruta>` cuando la usuaria indique dónde quedó).
- [x] **Archivos subidos guardados en la base de datos** (2026-12-01): las evidencias de los checklists ISO 9001/14001/45001 y Resolución 0312 y de la inspección con IA (`ChecklistISO9001Service`), las de las auditorías por norma (`NormaChecklistService`) y los archivos de Documentos y de Control de ingreso → Alertas (`DocumentoService`) se guardaban en `wwwroot/uploads/` y Cloud Run los borraba en cada despliegue. Ahora van a la tabla `ArchivosAlmacenados` (migración `AddArchivosAlmacenados`) mediante `ArchivoService` (singleton con DbContext propio, para no guardar cambios pendientes del circuito) y se sirven en `/archivos/{clave}/{nombre}` con sesión iniciada (PDF e imágenes se abren en el navegador; lo demás se descarga). Los enlaces viejos `/uploads/…` muestran una página que explica que el archivo se perdió y pide volver a subirlo; esos archivos NO se pueden recuperar. Falta: publicar y avisar a los usuarios de HSEQ y Documentos que vuelvan a subir lo que habían cargado antes.
- [ ] **Facturación de Gemini** para las funciones con IA (hoy da 429).

**Mejoras ya identificadas**

- [ ] Curva S ponderada por **costo u horas-hombre** (hoy es por duración).
- [ ] Planificación documental leída desde **SharePoint** y **notificaciones por correo** (requieren una app registrada en Microsoft 365, la registra IT).
- [ ] **"La Oficina"** (agentes por área): Fase 0 sin IA con la bandeja única de solicitudes (ver `TRASPASO-Y-ESTADO.md` §5).
- [ ] **Evaluaciones HSE:** envío real del certificado por correo. El código ya existe (`src/lib/email.ts`, Resend) y `MAIL_FROM` está en Cloud Run; **falta `RESEND_API_KEY`**. Si Calidad va a administrar sus propias evaluaciones, crear en Usuarios una cuenta de rol `area` con área `calidad`.

**Helvis — desarrollo pendiente (después de la Etapa 4)**

- [ ] Revisiones del informe (001-0, 001-1…), PDF del informe adjunto por WhatsApp, reparto de maquinaria y recursos compartidos, planes de acción y escalamiento de pagos.

---

## 45. Proyecto general — suma de plantas (Villanueva, 2026-12-01)

Decidido por la usuaria (maqueta claude.ai/artifact/SzFBEAVWmasF7weNLCDT2T): Villanueva se lleva como **4 proyectos, uno por planta (VL 1–VL 4)**, cada uno con su cronograma, y el proyecto Villanueva queda como **general** que se alimenta solo.

- **Modelo** (migración `AddProyectoGeneral`): `Proyecto.EsGeneral` y `Proyecto.ProyectoGeneralId` (FK al mismo `Proyectos`, `SetNull` al borrar el general). Se configura en **Editar proyecto → Tipo de proyecto**: "Proyecto general (suma otros proyectos)" + casillas de las plantas. Reglas (`ProyectoGeneralService.GuardarPlantasAsync`): una planta no puede ser general, un general no puede ser planta, una planta pertenece a un solo general, nadie se suma a sí mismo.
- **Panel general** (`/proyectos/{id}/general`, `GeneralProyecto.razor`; segmento `general` → módulo Dashboard en `ModulosAcceso`): botones General / cada planta; tarjetas (avance real y programado, brecha, costo ejecutado vs presupuesto, restricciones); tabla por planta con fila General; Curva S combinada; hitos del cronograma general; restricciones, informes recientes y documentos por atender de las plantas, con la planta marcada. El Dashboard de un general redirige al panel.
- **Cálculo** (`ProyectoGeneralService`): avance = suma del avance de cada planta ÷ número de plantas (**pesos iguales**, decidido por la usuaria; una planta sin cronograma cuenta 0 % y se avisa); costos, comprometido y sobrecosto sumados en COP (cada planta con su TRM, igual que `PortafolioService`); fecha proyectada = la más tardía de las plantas; contractual = la del general. Curva S = en cada fecha de la unión de fechas de las plantas, promedio con pesos iguales (antes de que empiece una planta cuenta 0 %; después de su último punto, su último valor; el real llega hasta hoy).
- **Cronograma del general = solo referencia** (fechas macro e hitos contractuales; confirmado por la usuaria): no entra en el avance. Sus actividades sin duración se muestran como **hitos**, en rojo si alguna planta termina después.
- **Centro de control**: el general aparece con la suma de sus plantas y las plantas NO se listan aparte (para no contar dos veces avance ni costos); clic abre el panel general (`IndicadoresProyecto.EsGeneral` → `UrlDashboard`).
- **Menú lateral**: el general se marca "(general)" con su "Panel general", y sus plantas aparecen debajo con sangría.
- **Cantidades desde el general**: la pestaña Cantidades del general lista las actividades de TODAS sus plantas (columna Planta) y la importación del control de cantidades reparte cada fila al proyecto de su planta: las opciones llevan la llave `{proyectoId}:{código}` (`ActividadOpcion.Clave`, porque las plantas comparten códigos de la misma plantilla) y el nombre de la planta delante de la ruta, así "VL 1" en el Excel encuentra las actividades del proyecto VL 1. El historial (`CambiosCantidadActividad`) queda en el proyecto de la planta; la memoria de asignaciones, en el general.
- **Pendiente para usarlo con datos reales**: crear los 4 proyectos (VL 1–VL 4), cargar sus cronogramas (.mpp) y el cronograma general de referencia, y en Editar proyecto de Villanueva marcarlo como general con sus 4 plantas. Las obras comunes (vías, cerramiento, línea, subestación) van **repartidas en las plantas** (decisión de la usuaria).

---

## Glosario

| Término | Definición |
|---------|-----------|
| **EPC** | Engineering, Procurement & Construction — contrato llave en mano donde el contratista es responsable de ingeniería, compra de equipos y construcción |
| **WBS** | Work Breakdown Structure — Estructura de Desglose de Trabajo; descomposición jerárquica de todas las actividades |
| **RBAC** | Role-Based Access Control — los permisos se asignan a roles, no directamente a usuarios |
| **KWp** | Kilowattpeak — medida de potencia máxima de un sistema fotovoltaico en condiciones estándar |
| **Curva S** | Gráfico del avance acumulado a lo largo del tiempo; la forma de "S" es característica de proyectos con lento inicio, fase intensa y cierre gradual |
| **EVM** | Earned Value Management — metodología que integra alcance, tiempo y costo |
| **SPI** | Schedule Performance Index — índice de desempeño del cronograma: AvanceReal / AvanceProgramado |
| **KPI** | Key Performance Indicator — indicador clave de desempeño |
| **Línea base** | Versión del cronograma aprobada contractualmente como referencia de control |
| **Reprogramación** | Nueva versión del cronograma aprobada que reemplaza a la anterior como referencia vigente, conservando los avances reales acumulados |
| **EF Core** | Entity Framework Core — ORM de Microsoft para .NET que mapea clases C# a tablas SQL |
| **ORM** | Object-Relational Mapper — capa que traduce entre objetos C# y tablas de base de datos |
| **Blazor Server** | Framework donde la UI se renderiza en el servidor y se sincroniza con el navegador via WebSocket (SignalR) |
| **IJSRuntime** | Servicio de Blazor para ejecutar código JavaScript desde C# (interoperabilidad) |
| **Clean Architecture** | Patrón de arquitectura en capas con dependencias hacia el interior: Web → Infrastructure → Core |
| **O&M** | Operación y Mantenimiento — fase posterior a la construcción del parque solar |
| **HSE** | Health, Safety & Environment — Salud, Seguridad y Medio Ambiente |
| **No Conformidad (NC)** | Desviación detectada respecto a un requisito de calidad, seguridad o contrato |
| **LocalStorage** | Almacenamiento del navegador que persiste entre sesiones; se usa para guardar anchos de columnas WBS |
| **Leaflet.js** | Librería JavaScript open-source para mapas interactivos; se usa en el módulo de Clima para seleccionar coordenadas del proyecto |
| **LocationKey** | Identificador único de AccuWeather para una ubicación geográfica; se obtiene con el endpoint Geoposition Search y se usa para consultar condiciones climáticas |
| **Open-Meteo** | API meteorológica REST completamente gratuita y sin clave; provee clima actual y pronóstico de hasta 16 días usando modelos GFS/ECMWF |
| **WMO Code** | Código estándar de la Organización Meteorológica Mundial para describir condiciones climáticas (0=Despejado, 95=Tormenta, etc.) |
| **No Conformidad (NC)** | Desviación detectada respecto a un requisito de calidad, seguridad o contrato; tiene severidad (Baja/Media/Alta/Crítica) y estados de resolución |
| **GTC 45** | Guía Técnica Colombiana 45 del ICONTEC — metodología estándar para identificación de peligros, evaluación y valoración de riesgos laborales |
| **IPERV** | Identificación de Peligros, Evaluación y Valoración de Riesgos — matriz de riesgos de seguridad industrial basada en GTC 45 |
| **ND / NE / NP / NC / NR** | Variables de la valoración GTC 45: Nivel de Deficiencia, Nivel de Exposición, Nivel de Probabilidad (ND×NE), Nivel de Consecuencia, Nivel de Riesgo (NP×NC) |
| **Aceptabilidad (I-V)** | Clasificación del riesgo según su NR: I y II No Aceptable, III Mejorable, IV Aceptable con control, V Aceptable |
| **SG-SST** | Sistema de Gestión de Seguridad y Salud en el Trabajo — marco normativo colombiano (Decreto 1072/2015, Resolución 0312/2019) |
| **Decreto 1072/2015** | Decreto Único Reglamentario del Sector Trabajo en Colombia; define el SG-SST obligatorio para empresas |
| **Resolución 0312/2019** | Norma colombiana que define los Estándares Mínimos del SG-SST según el tamaño y riesgo de la empresa |
| **Anthropic / Claude** | Proveedor de modelos de lenguaje (LLM) usado por `IAInspeccionService` para analizar fotos/descripciones de inspecciones y sugerir la valoración GTC 45 de un riesgo |

---

*Guía actualizada el 3 de agosto de 2026 — RenergeIA v1.0 en desarrollo activo. Desplegado en GCP Cloud Run (v38). Módulo de Documentos rediseñado con importación/exportación Excel inteligente y PDF con dashboard. Motor de Auditoría HSEQ genérico multi-norma. Matriz de Riesgos IPERV (GTC 45) con IA. Base de datos PostgreSQL.*