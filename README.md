<p align="center">
  <img src="https://gramirezsunet.github.io/desarrolloAplicacionesWeb/REAF-F4/Banner_Google_Classroom_GR.jpeg" alt="Banner Asignatura DAW" width="100%" />
</p>

---

<table>
  <tr>
    <td width="95" align="center" style="border:none;">
      <img src="https://gramirezsunet.github.io/desarrolloAplicacionesWeb/REAF-F4/unet-logo.png" alt="Logo UNET" width="80" />
    </td>
    <td style="border:none;">
      <h1 style="border:none; margin:0; padding:0;">Sistema Integrado de Transporte Público de San Cristóbal (SITP)</h1>
      <h3 style="border:none; margin:0; padding:0; color:#0b3c7b;">Asignatura: Desarrollo de Aplicaciones Web (Código: 0423807T)</h3>
    </td>
  </tr>
</table>

**Facilitador:** M.Sc. Ing. Gabriel Alexis Ramírez Sánchez  
**Email:** [gramirezs@unet.edu.ve](mailto:gramirezs@unet.edu.ve)  
**Período Académico:** 2026-3 (Septiembre – Diciembre, 2026)  
**Integrantes:** Angel Sanchez CI 28.131.712; Kelwuin Carrillo CI: 31.019.515  
**San Cristóbal, Estado Táchira, Venezuela**

## 📌 Descripción General

El presente proyecto constituye el backend de una **API REST** orientada a la gestión integral de la red de **Sistema Integrado de Transporte Público (SITP)** del municipio San Cristóbal: definición de rutas de transporte, puntos de la red (paraderos y estaciones de transferencia), tramos secuenciales entre puntos, usuarios con roles diferenciados (administradores, despachadores, conductores y pasajeros) y control de incidentes de tráfico con rutas alternativas ante obstrucciones o accidentes.

La arquitectura del sistema aplica estándares de desarrollo por capas mediante **Clean Architecture** en el backend, logrando un desacoplamiento estricto entre las reglas de negocio y la infraestructura tecnológica. La persistencia se implementa con **Entity Framework Core 10** en modalidad _Code-First_ sobre **PostgreSQL**, mapeando las entidades de dominio a través de **Fluent API**, y la captura global de errores sigue el estándar **RFC 7807 (ProblemDetails)**.

> **Estado actual:** el proyecto se encuentra en la **Fase 3** de desarrollo (dominio y persistencia). Actualmente es una API sin frontend y sin endpoints de negocio expuestos aún; ver la sección _Estado Actual y Hoja de Ruta_ al final de este documento.

---

## 🏛️ Arquitectura del Sistema

El ecosistema se distribuye en una arquitectura por capas (Clean Architecture) donde cada proyecto posee una responsabilidad única:

```
┌────────────────────────────────────────────────────────────────┐
│                      Presentation.Api                          │
│   Punto de entrada · Controladores · GlobalExceptionHandler    │
├────────────────────────────────────────────────────────────────┤
│                      Core.Application                          │
│        (Reservado: Casos de uso, DTOs, Validaciones)           │
├────────────────────────────────────────────────────────────────┤
│                         Core.Domain                            │
│    Entidades puras: BaseEntity · Usuario · RutaTransporte      │
│                    PuntoRed · TramoRuta                        │
├────────────────────────────────────────────────────────────────┤
│                       Infrastructure                           │
│    AppDbContext · Fluent API · Npgsql (PostgreSQL 15+)         │
└────────────────────────────────────────────────────────────────┘
```

### Componentes Clave:

1. **Core.Domain:** Contiene las entidades puras del negocio (`Usuario`, `RutaTransporte`, `PuntoRed`, `TramoRuta`) sobre una clase base `BaseEntity` que aporta el identificador único (`Id` tipo GUID) y el borrado lógico (`IsDeleted`), sin dependencias de frameworks externos.
2. **Core.Application:** Proyecto reservado para la lógica de aplicación (casos de uso, DTOs y validaciones). Se encuentra vacío y será enlazado en las fases siguientes.
3. **Infrastructure:** Administra la persistencia con **Entity Framework Core 10**, la configuración relacional vía **Fluent API** (4 configuraciones de entidad), el registro de servicios mediante la extensión `AddPersistence()` y el proveedor **Npgsql** para PostgreSQL.
4. **Presentation.Api:** Expone el pipeline HTTP de la API: registro de controladores, documentación **OpenAPI** (entorno de desarrollo), soporte de **ProblemDetails** y captura global de excepciones estandarizada (**RFC 7807**) mediante el middleware `GlobalExceptionHandler`.

**Referencias actuales entre proyectos:** `Presentation.Api → Infrastructure → Core.Domain`. El proyecto `Core.Application` aún no posee referencias (se conectará al implementar los casos de uso).

---

## 🗄️ Modelo Entidad-Relación (Base de Datos PostgreSQL)

El esquema relacional mapeado a través de **Entity Framework Core 10 (Code-First + Fluent API)** se estructura de la siguiente manera:

```mermaid
erDiagram
    RUTAS_TRANSPORTE ||--o{ USUARIOS : "usuarios asignados"
    USUARIOS ||--o{ RUTAS_TRANSPORTE : "reporta incidentes"
    RUTAS_TRANSPORTE |o--o{ RUTAS_TRANSPORTE : "ruta alternativa"
    RUTAS_TRANSPORTE ||--o{ TRAMOS_RUTA : "compone tramos"
    PUNTOS_RED ||--o{ TRAMOS_RUTA : "origen"
    PUNTOS_RED ||--o{ TRAMOS_RUTA : "destino"

    USUARIOS {
        uuid Id PK "Identificador único (UUID)"
        varchar_40 CodigoUsuario UK "Código de usuario único"
        varchar_150 NombreCompleto "Nombre completo"
        varchar_30 Rol "Rol RBAC (Admin/Dispatcher/Conductor/Passenger)"
        varchar_50 CodigoLicencia FK "Licencia de conducir (opcional)"
        uuid RutaAsignadaId FK "Ruta asignada (opcional)"
        boolean Activo "Estado activo/inactivo"
        boolean IsDeleted "Borrado lógico (soft delete)"
    }

    RUTAS_TRANSPORTE {
        uuid Id PK "Identificador único (UUID)"
        varchar_40 CodigoRuta UK "Código de ruta único"
        varchar_150 NombreComercial "Nombre comercial de la ruta"
        varchar_30 TipoServicio "Troncal/Alimentadora/Complementaria/Suburbana"
        numeric_18_2 TarifaBase "Tarifa base de la ruta"
        int FrecuenciaMinutos "Frecuencia estimada en minutos"
        boolean Activa "Estado activa/inactiva"
        boolean TieneIncidente "Bandera de incidente activo"
        varchar_30 TipoIncidente "Ninguno/Accidente/Obstruccion/Trafico"
        int MinutosRetraso "Retraso estimado en minutos"
        uuid RutaAlternativaId FK "Ruta alternativa (opcional)"
        uuid ReportadoPorUsuarioId FK "Usuario que reportó (opcional)"
        boolean IsDeleted "Borrado lógico (soft delete)"
    }

    PUNTOS_RED {
        uuid Id PK "Identificador único (UUID)"
        varchar_40 CodigoPunto UK "Código de punto único"
        varchar_150 Nombre "Nombre del paradero/estación"
        numeric_10_8 Latitud "Coordenada geográfica latitud"
        numeric_11_8 Longitud "Coordenada geográfica longitud"
        varchar_30 TipoPunto "Paradero/EstacionTransferencia"
        varchar_100 ZonaSector "Zona o sector (opcional)"
        boolean PermiteTransbordo "Permite transbordo (opcional)"
        int CapacidadAndenes "Capacidad de andenes (opcional)"
        boolean TieneControlManual "Tiene control manual (opcional)"
        boolean IsDeleted "Borrado lógico (soft delete)"
    }

    TRAMOS_RUTA {
        uuid Id PK "Identificador único (UUID)"
        uuid RutaId FK "Ruta a la que pertenece"
        uuid PuntoOrigenId FK "Punto de origen del tramo"
        uuid PuntoDestinoId FK "Punto de destino del tramo"
        int OrdenSecuencia "Posición dentro de la ruta"
        numeric_6_2 DistanciaKm "Distancia en kilómetros"
        int TiempoBaseMinutos "Tiempo base de recorrido"
        boolean IsDeleted "Borrado lógico (soft delete)"
    }
```

**Notas del modelo:**

- Todas las tablas utilizan **borrado lógico** (`IsDeleted`) filtrado globalmente mediante `HasQueryFilter` en Fluent API.
- Índice compuesto único en `tramos_ruta (RutaId, OrdenSecuencia)`: garantiza que un tramo no se repita dentro de la secuencia de una ruta.
- Índices únicos en `usuarios.CodigoUsuario`, `rutas_transporte.CodigoRuta` y `puntos_red.CodigoPunto`.
- Todas las relaciones foráneas utilizan `DeleteBehavior.Restrict` para evitar borrados en cascada que comprometan la integridad referencial.
- Tablas en _snake_case_: `usuarios`, `rutas_transporte`, `puntos_red`, `tramos_ruta`.

---

## 📖 Catálogos y Reglas de Dominio

Valores admitidos por los campos de tipo catálogo del sistema:

| Catálogo              | Campo                          | Valores permitidos                                       |
| :-------------------- | :----------------------------- | :------------------------------------------------------- |
| **Rol de usuario**    | `Usuario.Rol`                  | `Admin`, `Dispatcher`, `Conductor`, `Passenger`          |
| **Tipo de servicio**  | `RutaTransporte.TipoServicio`  | `Troncal`, `Alimentadora`, `Complementaria`, `Suburbana` |
| **Tipo de punto**     | `PuntoRed.TipoPunto`           | `Paradero`, `EstacionTransferencia`                      |
| **Tipo de incidente** | `RutaTransporte.TipoIncidente` | `Ninguno`, `Accidente`, `Obstruccion`, `Trafico`         |

---

## 🚀 Tecnologías Empleadas

- **Backend:** .NET 10 (C#), ASP.NET Core Web API.
- **ORM & Base de Datos:** Entity Framework Core 10 (Code-First + Fluent API), Npgsql, PostgreSQL 15+.
- **API & Errores:** OpenAPI (`AddOpenApi`), ProblemDetails estandarizado (RFC 7807) con trazabilidad mediante `traceId`.
- **Arquitectura:** Clean Architecture por capas, inyección de dependencias, borrado lógico (_soft delete_).
- **Control de versiones:** Git / GitHub.

---

## 🛠️ Requisitos Previos

Para ejecutar la aplicación en un entorno de desarrollo local se requiere:

- [SDK de .NET 10](https://dotnet.microsoft.com/download) (obligatorio para compilar y ejecutar el backend)
- [PostgreSQL 15+](https://www.postgresql.org/) (o un contenedor Docker con PostgreSQL)
- [Herramienta dotnet-ef](https://learn.microsoft.com/ef/core/cli/dotnet) para migraciones: `dotnet tool install --global dotnet-ef`
- Cliente HTTP opcional para probar la API: [Bruno](https://usebruno.com/), Postman o `curl`

---

## 📦 Puesta en Marcha

### 1. Clonar e instalar dependencias

```bash
# 1. Clonar el repositorio
git clone <URL_DEL_REPOSITORIO>
cd SITP-San-Crist-bal

# 2. Restaurar los paquetes NuGet de los 4 proyectos
dotnet restore
```

### 2. Crear la base de datos

```sql
CREATE DATABASE sitp_sancristobal;
```

### 3. Configurar la cadena de conexión

Editar `Presentation.Api/appsettings.json`. **`ConnectionStrings` debe ubicarse en la raíz del archivo** (no dentro de `Logging`):

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=sitp_sancristobal;Username=postgres;Password=TU_PASSWORD"
  },
  "AllowedHosts": "*"
}
```

> ⚠️ Reemplazar `TU_PASSWORD` por la contraseña real del usuario `postgres`.

### 4. Generar y aplicar las migraciones (Code-First)

```bash
# Crear la migración inicial (genera Infrastructure/Migrations)
dotnet ef migrations add InitialCreate --project Infrastructure --startup-project Presentation.Api

# Aplicar el esquema a la base de datos
dotnet ef database update --project Infrastructure --startup-project Presentation.Api
```

> 📌 **Nota:** las migraciones aún no se han generado en el repositorio; este paso creará la carpeta `Infrastructure/Migrations` con el esquema de las 4 tablas.

### 5. Ejecutar la API

```bash
dotnet run --project Presentation.Api
```

### Puntos de Acceso del Sistema:

- **API REST (HTTPS):** [https://localhost:7230](https://localhost:7230)
- **API REST (HTTP):** [http://localhost:5009](http://localhost:5009)
- **Documentación OpenAPI (JSON):** [https://localhost:7230/openapi/v1.json](https://localhost:7230/openapi/v1.json) _(solo entorno Development)_

---

## 📂 Estructura del Repositorio

```
SITP-San-Crist-bal/
├── Core.Domain/                    # Capa de dominio (sin dependencias externas)
│   └── Entities/
│       ├── BaseEntity.cs           # Clase base: Id (GUID) + IsDeleted (borrado lógico)
│       ├── Usuario.cs              # Usuarios y roles del sistema
│       ├── RutaTransporte.cs       # Rutas de servicio e incidentes
│       ├── PuntoRed.cs             # Paraderos y estaciones de transferencia
│       └── TramoRuta.cs            # Segmentos secuenciales entre puntos
├── Core.Application/               # (Reservado) Casos de uso, DTOs y validaciones
├── Infrastructure/                 # Capa de persistencia
│   └── Persistence/
│       ├── AppDbContext.cs         # DbContext de Entity Framework Core
│       ├── DependencyInjection.cs  # Extensión AddPersistence() (registro EF + Npgsql)
│       └── Configurations/         # Fluent API de las 4 entidades
├── Presentation.Api/               # Capa de presentación (API REST)
│   ├── Controllers/                # Controladores endpoint
│   ├── Middlewares/
│   │   └── GlobalExceptionHandler.cs  # Captura global de excepciones (RFC 7807)
│   ├── Properties/                 # Perfiles de lanzamiento (puertos 7230 / 5009)
│   ├── Program.cs                  # Punto de entrada y pipeline HTTP
│   └── appsettings.json            # Logging, cadena de conexión y configuración
├── SITP San Cristóbal.slnx         # Archivo de solución (.NET 10)
├── .gitattributes                  # Reglas de normalización de Git
├── .gitignore                      # Exclusiones de Git para .NET
└── README.md                       # Documentación principal del proyecto
```

---

## 🗓️ Estado Actual y Hoja de Ruta

### ✅ Fases completadas

| Fase | Descripción                                                                                                | Estado |
| :--: | :--------------------------------------------------------------------------------------------------------- | :----: |
|  1   | Inicialización de la solución (`slnx`), proyectos y control de versiones                                   |   ✅   |
|  2   | Instalación de dependencias NuGet (EF Core Relational, Npgsql, EF Design)                                  |   ✅   |
|  3   | Dominio y persistencia: entidades, `AppDbContext`, `AddPersistence` y Fluent API con jerarquías/relaciones |   ✅   |
|  4   | `DbSet<T>` en el contexto, migraciones y base de datos operativa                                           |   ⬜   |
|  5   | Casos de uso en `Core.Application` (servicios, DTOs, validaciones)                                         |   ⬜   |
|  6   | Controladores REST con los endpoints de negocio (CRUD rutas, puntos, tramos, usuarios)                     |   ⬜   |
|  7   | Autenticación JWT y autorización por roles (_RBAC_: Admin, Dispatcher, Conductor, Passenger)               |   ⬜   |
|  8   | Pruebas unitarias y despliegue                                                                             |   ⬜   |

---

## 📚 Referencias del Curso

- 🚀 **REAF-F4:** [Plataforma Interactiva de Recomendaciones](https://gramirezsunet.github.io/desarrolloAplicacionesWeb/REAF-F4/)
- 📊 **REAP-PI:** [Analizador de Propuestas y Observaciones](https://gramirezsunet.github.io/desarrolloAplicacionesWeb/REAP-PI/)
