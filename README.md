# GestionServicios

Sistema de gestión de servicios técnicos desarrollado en C# con Windows Forms y SQL Server. Permite administrar clientes, equipos, órdenes de servicio, técnicos, servicios y refacciones.

## Tecnologías utilizadas

- **Lenguaje:** C#
- **Framework:** .NET 10
- **Interfaz gráfica:** Windows Forms
- **Base de datos:** Microsoft SQL Server
- **Pruebas automatizadas:** xUnit
- **Control de versiones:** Git y GitHub
- **Importación y exportación:** CSV y JSON

## Arquitectura del proyecto

La solución está organizada en diferentes proyectos para separar responsabilidades:

| Proyecto | Responsabilidad |
|---|---|
| `GestionServicios` | Interfaz gráfica de usuario (Windows Forms). |
| `GestionServicios.Domain` | Entidades y modelos del sistema. |
| `GestionServicios.Services` | Lógica de negocio y servicios de importación y exportación. |
| `GestionServicios.Data` | Acceso a datos, conexión y repositorios de SQL Server. |
| `GestionServicios.Tests` | Pruebas automatizadas unitarias y de integración. |

## Requisitos previos

Para ejecutar el proyecto se necesita:

- Windows 10 o superior.
- Visual Studio 2026 o compatible con .NET 10.
- .NET SDK 10.
- Microsoft SQL Server Express.
- SQL Server Management Studio (SSMS).
- Git.

## Instalación

### 1. Clonar el repositorio

```bash
git clone https://github.com/Slorms/GestionServicios.git
cd GestionServicios
```

### 2. Abrir la solución

Abrir el archivo:

```text
GestionServicios.slnx
```

Desde Visual Studio.

### 3. Configurar la base de datos

Dentro de la carpeta `Database` se encuentran los archivos necesarios para configurar la base de datos:

```text
Database/
├── 01_CrearTablasYRelaciones.sql
├── 02_DatosDePrueba.sql
└── GestionServiciosDB_Test.bak
```

**Opción A: Crear la base de datos mediante scripts**

1. Abrir SQL Server Management Studio.
2. Conectarse a la instancia de SQL Server.
3. Ejecutar `01_CrearTablasYRelaciones.sql`.
4. Ejecutar `02_DatosDePrueba.sql` para insertar registros de prueba.

**Opción B: Restaurar el respaldo**

1. Abrir SQL Server Management Studio.
2. Seleccionar la opción **Restore Database**.
3. Elegir el archivo `GestionServiciosDB_Test.bak`.
4. Configurar el nombre de la base de datos.
5. Ejecutar la restauración.

> Los scripts y el respaldo corresponden al entorno de prueba `GestionServiciosDB_Test`. No deben confundirse con la base de datos principal.

### 4. Configurar la conexión

En el archivo `GestionServicios/appsettings.json`, configurar la cadena de conexión de acuerdo con la instancia de SQL Server utilizada:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=GestionServiciosDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Si se utiliza otra instancia de SQL Server, modificar el valor de `Server`.

Para las pruebas automatizadas se utiliza un archivo independiente:

```text
GestionServicios.Tests/appsettings.Test.json
```

Su conexión apunta a `GestionServiciosDB_Test`, evitando modificar la base de datos principal.

## Ejecución del sistema

1. Abrir `GestionServicios.slnx` en Visual Studio.
2. Restaurar los paquetes NuGet si es necesario.
3. Configurar la cadena de conexión.
4. Establecer `GestionServicios` como proyecto de inicio.
5. Ejecutar el proyecto.

## Pruebas automatizadas

El proyecto incluye pruebas automatizadas utilizando xUnit.

Para ejecutar todas las pruebas desde la terminal, ubicarse en la carpeta raíz de la solución y ejecutar:

```bash
dotnet test GestionServicios.Tests/GestionServicios.Tests.csproj
```

También pueden ejecutarse desde Visual Studio mediante **Test Explorer**.

Las pruebas contemplan validaciones de importación CSV y pruebas de acceso a la base de datos de prueba.

## Control de versiones

El proyecto utiliza Git para administrar los cambios y GitHub para colaborar mediante ramas y Pull Requests.

Para actualizar el repositorio:

```bash
git pull origin main
```

Para crear una rama de trabajo:

```bash
git switch -c nombre-de-la-rama
```

Para guardar y enviar cambios:

```bash
git add .
git commit -m "Descripción de los cambios"
git push -u origin nombre-de-la-rama
```

## Base de datos

La base de datos contempla las siguientes entidades principales:

- Clientes
- Equipos
- Técnicos
- Servicios
- Órdenes de servicio
- Detalles de órdenes de servicio
- Refacciones
- Movimientos de inventario
- Importaciones CSV
- Errores de importación CSV
