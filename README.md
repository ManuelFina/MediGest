# MediGest 🏥
### Sistema integral de gestión para consultorios médicos

MediGest es una aplicación web desarrollada con **C# y ASP.NET Core MVC**, orientada a la administración y gestión de consultorios médicos.

El sistema permite centralizar la gestión de pacientes, profesionales, especialidades, agendas, turnos, obras sociales, planes de salud, prestaciones médicas, afiliaciones e información de facturación.

Está desarrollado con una arquitectura monolítica por capas, utilizando Entity Framework Core para el acceso a datos y ASP.NET Core Identity para la autenticación y autorización de usuarios.

---

## 📸 Capturas de pantalla

A continuación se muestran algunas de las principales funcionalidades de MediGest, organizadas según los perfiles de usuario del sistema.

### 👨‍💼 Administrador

**Dashboard general**

![Dashboard del administrador](screenshots/administrador-dashboard.png)

**Gestión de usuarios**

![Gestión de usuarios](screenshots/administrador-usuarios.png)

**Gestión de profesionales**

![Gestión de profesionales](screenshots/administrador-profesionales.png)

### 🧑‍💻 Recepcionista

**Gestión de pacientes**

![Gestión de pacientes](screenshots/recepcion-pacientes.png)

**Agenda y gestión de turnos**

![Agenda de turnos](screenshots/recepcion-turnos.png)

**Afiliaciones y coberturas médicas**

![Afiliaciones de pacientes](screenshots/recepcion-afiliaciones.png)

**Facturación y pagos**

![Facturación](screenshots/recepcion-facturacion.png)

### 🩺 Profesional médico

**Agenda profesional**

![Agenda del profesional](screenshots/profesional-agenda.png)

**Historia clínica y atención médica**

![Historia clínica](screenshots/profesional-historia-clinica.png)

---

## 🚀 Descripción general

MediGest busca simplificar las tareas administrativas y operativas de un consultorio médico mediante una plataforma centralizada, con funcionalidades específicas según el rol de cada usuario.

El sistema cuenta con tres perfiles principales:

- **Administrador:** administra usuarios, profesionales, especialidades y consulta indicadores generales del sistema.
- **Recepcionista:** gestiona pacientes, afiliaciones, turnos, agendas y facturación.
- **Profesional médico:** consulta su agenda y accede a la información clínica correspondiente a sus pacientes.

## 🚀 Funcionalidades principales

### 👨‍💼 Administración

- Gestión de usuarios del sistema.
- Administración de roles y permisos.
- Gestión de profesionales.
- Gestión de especialidades médicas.
- Dashboard con indicadores generales.
- Consulta de estadísticas de facturación.

### 🧑‍💻 Recepción

- Registro, consulta, edición y administración de pacientes.
- Búsqueda de pacientes.
- Gestión de obras sociales y planes de salud.
- Administración de afiliaciones de pacientes.
- Gestión de prestaciones médicas.
- Administración de tarifas por plan.
- Gestión de agendas y disponibilidad profesional.
- Creación y administración de turnos.
- Confirmación, cancelación y reprogramación de turnos.
- Registro de llegada de pacientes.
- Seguimiento de estados de atención.
- Gestión de facturas y pagos.

### 🩺 Profesionales médicos

- Acceso restringido al rol profesional.
- Consulta de agenda personal.
- Visualización de turnos asignados.
- Acceso a información clínica de los pacientes.
- Historia clínica.
- Registro de atenciones médicas.
- Asociación de registros clínicos con turnos.

### 💳 Facturación

- Emisión de facturas internas.
- Detalle de prestaciones y cobertura.
- Registro de pagos.
- Consulta del historial de pagos.
- Identificación de importes correspondientes al paciente y a la cobertura.
- Visualización de indicadores de facturación.

**Nota:** el módulo representa un circuito de facturación y pagos interno del consultorio. No constituye una integración de facturación electrónica fiscal con ARCA.

## 🛠️ Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| C# | Lenguaje de programación |
| .NET | Plataforma de desarrollo |
| ASP.NET Core MVC | Framework web |
| Entity Framework Core | ORM y persistencia |
| SQL Server | Base de datos |
| ASP.NET Core Identity | Autenticación y autorización |
| Bootstrap | Diseño de interfaz |
| JavaScript | Interactividad |
| HTML5 / CSS3 | Estructura y estilos |
| QuestPDF | Generación de documentos PDF |

## 🏗️ Arquitectura

MediGest utiliza una arquitectura monolítica organizada por responsabilidades, separando las entidades, la persistencia, los servicios de negocio y las interfaces de usuario.

**Estructura general del proyecto:**

```text
MediGest/
│
├── MediGest.Web/
│   │
│   ├── Areas/
│   │   ├── Admin/
│   │   ├── Reception/
│   │   └── Doctor/
│   │
│   ├── Controllers/
│   │
│   ├── Data/
│   │   ├── Migrations/
│   │   └── Seed/
│   │
│   ├── Models/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Identity/
│   │
│   ├── Services/
│   │   ├── Interfaces/
│   │   └── Implementations/
│   │
│   ├── ViewModels/
│   │
│   ├── Views/
│   │
│   ├── wwwroot/
│   │
│   ├── Program.cs
│   └── appsettings.json
│
└── MediGest.sln
```

### Principales decisiones de arquitectura

- Patrón MVC para organizar la aplicación.
- Separación entre interfaces e implementaciones de servicios.
- Inyección de dependencias mediante el contenedor nativo de ASP.NET Core.
- Entity Framework Core con enfoque Code First.
- Migraciones para controlar la evolución del esquema de base de datos.
- ViewModels para separar los datos de presentación de las entidades.
- Organización funcional mediante Areas.
- Control de acceso mediante roles y autorización.

## 🔐 Seguridad y autorización

El sistema utiliza ASP.NET Core Identity para gestionar usuarios y autenticación.

Los roles implementados son:

| Rol | Responsabilidades |
|---|---|
| Administrator | Administración general |
| Receptionist | Gestión administrativa y operativa |
| Doctor | Gestión de agenda y atención médica |

Se implementan restricciones de acceso para proteger las funcionalidades de cada área y evitar que usuarios sin los permisos correspondientes accedan a información restringida.

También se contemplan políticas de contraseñas, bloqueo por intentos fallidos y control de usuarios activos.

## 🗄️ Base de datos

La persistencia se implementa mediante SQL Server y Entity Framework Core.

El modelo contempla entidades para:

- Usuarios y roles.
- Pacientes.
- Profesionales.
- Especialidades.
- Turnos e historial de turnos.
- Agendas y disponibilidad.
- Obras sociales y prepagas.
- Planes de salud.
- Afiliaciones.
- Prestaciones médicas.
- Tarifas.
- Facturas.
- Pagos.
- Historias clínicas.
- Documentación médica.

La base de datos se administra mediante migraciones de Entity Framework Core.

## ⚙️ Instalación y ejecución local

### Requisitos

- Visual Studio 2022 o superior.
- SDK de .NET.
- SQL Server o SQL Server LocalDB.
- Entity Framework Core Tools.

### 1. Clonar el repositorio

```bash
git clone URL_DEL_REPOSITORIO
```

### 2. Configurar la conexión a SQL Server

Configurar la cadena de conexión `DefaultConnection` mediante User Secrets o variables de entorno.

Ejemplo de variable de entorno:

```text
ConnectionStrings__DefaultConnection
```

No subir credenciales ni cadenas de conexión con contraseñas al repositorio.

### 3. Configurar las variables del administrador inicial

El sistema utiliza las siguientes variables de entorno para crear el usuario administrador inicial:

```text
MEDIGEST_ADMIN_EMAIL
MEDIGEST_ADMIN_PASSWORD
MEDIGEST_ADMIN_FIRSTNAME
MEDIGEST_ADMIN_LASTNAME
```

Configurar estos valores en el entorno local antes de iniciar la aplicación.

### 4. Aplicar las migraciones

Desde la consola de administración de paquetes de Visual Studio:

```powershell
Update-Database -Context ApplicationDbContext
```

O utilizando la CLI de .NET:

```bash
dotnet ef database update --context ApplicationDbContext
```

### 5. Ejecutar el proyecto

Desde Visual Studio, iniciar el proyecto `MediGest.Web` o ejecutar:

```bash
dotnet run --project MediGest.Web
```

La aplicación estará disponible en la dirección local indicada por ASP.NET Core al iniciar.

## 🌐 Despliegue

La aplicación se encuentra desplegada en un entorno de hosting con SQL Server remoto.

El despliegue utiliza publicación de ASP.NET Core y configuración de variables de entorno para mantener las credenciales y los datos sensibles fuera del código fuente.

## 📌 Estado del proyecto

Proyecto funcional y desplegado.

MediGest integra los principales procesos administrativos y operativos de un consultorio médico, con separación de responsabilidades y acceso según roles.

## 👨‍💻 Autor

Desarrollado como proyecto de aplicación práctica de conocimientos de desarrollo de software.

**Tecnologías principales:** C# · ASP.NET Core MVC · Entity Framework Core · SQL Server
