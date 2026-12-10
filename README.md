# Innovation Hub

## Comentarios Avance Final
Para la Tarea 3 diseñe la base de datos completa y ya había adelantado los Modelos del API, por lo que podrán encontrar los Modelos de todas las Tablas. Hubo alguna cosas que no tome en cuenta en la tarea por lo que tuve que hacer algunos ajustes al diseño de la DB entregado en la Tarea.

No contaba con conocimiento de como usar seguridad con hash para autenticación, pero intenté hacer la implementación completa.

Debido a el estado incompleto del Avance 2 debí corregir varios bugs en el cliente REACT y aproveche para agregar funcionalidades que faltaban.

## Selección de CRUDs
 - CRUD CATEGORÍA A: **Iniciativas**
 - CRUD CATEGORÍA B: **Solicitudes de Participación**

## Requisitos

- Visual Studio Code y la extensión **SQL Server (mssql)**.
- Una instancia local o accesible de Microsoft SQL Server.
- .NET 10 SDK.
- Node.js y npm.

## Preparar SQL Server desde VS Code

1. Instala y abre la extensión **SQL Server (mssql)**.
2. Desde la paleta de comandos (`Ctrl+Shift+P`), ejecuta **MS SQL: Connect** y conecta a tu instancia. Usa autenticación de Windows o SQL Server, según la configuración local. Para crear la base de datos, conecta inicialmente a `master`.
3. Abre `servidor-net/sql/crearSQL.sql` y ejecuta el script completo con **Execute** (o `F5`) en el editor SQL.
4. Conecta a la base de datos `DBInnovationHub`, abre `servidor-net/sql/datosPruebaSQL.sql` y ejecuta el script completo.

`crearSQL.sql` elimina y vuelve a crear `DBInnovationHub`. **Ejecutarlo de nuevo borra los datos existentes de esa base de datos.** Asegúrate de seleccionar la instancia SQL correcta y de que no haya otras conexiones activas a esa base.

El script de datos inserta catálogos y usuarios de prueba. Todos los usuarios de prueba tienen la contraseña de desarrollo `Password123!`; no uses esa contraseña fuera de una base local de desarrollo.

## Configurar User Secrets

La API obtiene la cadena SQL de `ConnectionStrings:innovation-hub` y el secreto de firma JWT de `Jwt:Password`. Ambos valores se guardan localmente con .NET User Secrets, no en el repositorio. El `UserSecretsId` ya está definido en `servidor-net/servidor-net.csproj`, por lo que no es necesario inicializarlo.

Abre una terminal de PowerShell en la raíz del repositorio y ejecuta:

```powershell
Set-Location .\servidor-net

dotnet user-secrets set "ConnectionStrings:innovation-hub" "Server=localhost;Database=DBInnovationHub;Trusted_Connection=True;TrustServerCertificate=True"
```

Si tu instancia usa otro nombre, sustituye `localhost` por el servidor correcto; por ejemplo, `localhost\SQLEXPRESS`. Si usas autenticación de SQL Server en lugar de autenticación de Windows, la cadena tiene esta forma:

```text
Server=localhost;Database=DBInnovationHub;User Id=TU_USUARIO;Password=TU_CONTRASENA;TrustServerCertificate=True
```

En PowerShell, guarda esa cadena en User Secrets (reemplazando los valores de ejemplo):

```powershell
dotnet user-secrets set "ConnectionStrings:innovation-hub" "Server=localhost;Database=DBInnovationHub;User Id=TU_USUARIO;Password=TU_CONTRASENA;TrustServerCertificate=True"
```

Genera y guarda un secreto aleatorio para JWT:

```powershell
dotnet user-secrets set "Jwt:Password" "UnaClaveSecretaSuperSeguraDeAlMenos32Caracteres!"
```

Ejecuta estos comandos desde `servidor-net`. `Program.cs` carga User Secrets al iniciar y la API no arranca si falta `Jwt:Password`. Esta configuración es para desarrollo local; no publiques secretos ni expongas la API fuera de un entorno seguro.

## Ejecutar la aplicación

Inicia la API en una terminal:

```powershell
Set-Location .\servidor-net
dotnet restore
dotnet run --launch-profile http
```

El perfil `http` inicia la API en `http://localhost:3000`.

En otra terminal, inicia el cliente:

```powershell
Set-Location .\cliente
npm ci
npm run dev
```

Abre la dirección que muestra Vite, normalmente `http://localhost:5173`. El archivo `cliente/.env` debe contener:

```dotenv
VITE_API_URL=http://localhost:3000/api
```

Si no tienes `cliente/.env`, copia `cliente/.env.example` a `cliente/.env`. El servidor permite solicitudes CORS desde `http://localhost:5173`, que es el origen de desarrollo configurado.

Para validar cambios del cliente:

```powershell
Set-Location .\cliente
npm run build
npm run lint
```

## Estructura y arquitectura del sistema

```mermaid
flowchart LR
    Browser[ Navegador ] --> React[ Cliente React + Vite :5173 ]
    React -->|HTTP JSON, token Bearer cuando aplica| API[ ASP.NET Core API :3000 ]
    API --> Auth[ Middleware JWT ]
    Auth --> Controllers[ Controladores ]
    Controllers --> Services[ Servicios de aplicación ]
    Services --> EF[ EF Core / InnovationHubContext ]
    EF --> SQL[( SQL Server: DBInnovationHub )]
```

El cliente contiene las páginas, formularios, estado de autenticación y funciones HTTP. La API recibe las solicitudes en los controladores, delega validaciones y operaciones a los servicios y usa EF Core para consultar o persistir datos. Las rutas protegidas validan el token JWT; los catálogos y algunas consultas de lectura son públicas.

### Carpetas principales

```text
innovation-hub/
├── cliente/                 Aplicación React con Vite
│   └── src/
│       ├── api/              Llamadas HTTP al backend
│       ├── autenticacion/    Sesión y contexto de autenticación
│       ├── components/       Formularios y componentes reutilizables
│       ├── dataPrueba/       Constantes de interfaz
│       ├── paginas/          Páginas de la aplicación
│       ├── scss/             Estilos Sass
│       ├── assets/           Recursos gráficos
│       ├── App.jsx           Rutas principales
│       └── main.jsx          Punto de entrada React
├── servidor-net/            Backend activo: ASP.NET Core y EF Core
│   ├── Controllers/          Endpoints HTTP
│   ├── Datos/                DbContext y acceso a datos
│   ├── Dtos/                 Contratos de entrada y salida
│   ├── Modelos/              Entidades de SQL Server
│   ├── Servicios/            Lógica de negocio
│   ├── Utilidades/           Constantes y utilidades
│   ├── sql/                  Crear esquema y cargar datos de prueba
│   ├── Properties/           Perfiles de ejecución
│   ├── Program.cs            Configuración e inicio de la API
│   ├── servidor-net.csproj   Framework y dependencias
│   └── pruebas.http          Ejemplos para probar la API
├── servidor/                Backend Express/MongoDB anterior
├── docs/                    Documentación adicional del proyecto
├── avance1/                 Prototipo inicial estático
└── herramientas/            Scripts de apoyo
```

El cliente actual apunta a `servidor-net` mediante `VITE_API_URL`; `servidor/` es la implementación anterior con Express y MongoDB.