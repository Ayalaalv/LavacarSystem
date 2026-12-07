# LavacarSystem

Sistema de escritorio para manejar un lavacar (Detailing Ayala). Lo hice como proyecto final del curso ISB-13 Programación II en la UISIL.

## De qué se trata

En muchos lavacares pequeños todo se apunta en un cuaderno: quién es el cliente, qué carro trajo, qué servicio pidió y cuánto hay que cobrarle. Con este sistema esa información queda guardada en una base de datos y se puede consultar rápido.

El sistema permite:
- Registrar, buscar, modificar y eliminar clientes.
- Registrar los vehículos de cada cliente (la placa no se puede repetir).
- Tener un catálogo de servicios con su precio en colones.
- Crear órdenes de lavado con la fecha y hora del momento y cambiarles el estado (Pendiente, En proceso o Terminado).
- Filtrar las órdenes por estado y por placa.
- Calcular el total a cobrar de cada orden, el total de las órdenes filtradas, las ventas del día y los días que lleva cada orden.

## Autor

- Diego Antonio Ayala Alvanez
- Curso: ISB-13 Programación II
- Profesor: Ing. Joshua Granados Loría
- Universidad Internacional San Isidro Labrador (UISIL)

## Tecnologías

- C# con Windows Forms (.NET 10)
- Visual Studio 2026
- SQL Server Express y SQL Server Management Studio (SSMS)
- Paquete NuGet `Microsoft.Data.SqlClient` 7.1.2 para conectarse a SQL Server (ADO.NET con `SqlConnection`, `SqlCommand` y `SqlDataReader`)
- Git y GitHub

## Requisitos

- Windows 10 u 11
- Visual Studio 2026 con la carga de trabajo "Desarrollo de escritorio de .NET"
- SQL Server Express (o cualquier edición de SQL Server) y SSMS

## Cómo ejecutarlo

1. Abrir SSMS, abrir el archivo `lavacar_script.sql` y ejecutarlo completo (F5). Esto crea la base `LavacarDB` con datos de prueba (5 clientes, 6 vehículos, 5 servicios y 8 órdenes).
2. Abrir la solución `LavacarSystem/LavacarSystem.slnx` en Visual Studio. El paquete NuGet se descarga solo al compilar.
3. Si la computadora tiene otro servidor de SQL Server, cambiar el nombre del servidor en `LavacarSystem/Datos/ConexionBD.cs`. Yo uso `LAPTOP-20BJTKI5\SQLEXPRESS`. La conexión es con autenticación de Windows, así que no lleva usuario ni contraseña.
4. Presionar F5. Si no se puede conectar a la base de datos, el programa lo avisa con un mensaje al abrir el menú.

## Cómo está organizado

El proyecto está separado en capas:

| Carpeta | Qué tiene |
|---|---|
| `Presentacion` | Los formularios (menú principal, clientes, vehículos, servicios y órdenes) y la clase `Estilos` con los colores |
| `Entidades` | Las clases que representan los datos: `EntidadBase`, `Persona`, `Cliente`, `Vehiculo`, `Servicio`, `Orden` |
| `Logica` | Las validaciones, reglas del negocio y cálculos (`ClienteLogica`, `VehiculoLogica`, `ServicioLogica`, `OrdenLogica`) |
| `Datos` | La conexión (`ConexionBD`) y las consultas SQL con parámetros (`ClienteDatos`, `VehiculoDatos`, `ServicioDatos`, `OrdenDatos`) |

Los formularios no tienen SQL: llaman a la capa de lógica, la lógica valida y llama a la capa de datos.

**Programación orientada a objetos:**
- Herencia: `EntidadBase` es una clase abstracta con el `Id`. De ella heredan `Persona`, `Vehiculo`, `Servicio` y `Orden`, y `Cliente` hereda de `Persona`.
- Encapsulamiento: los atributos son privados y se usan con propiedades que validan en el `set`.
- Colecciones: `List<Cliente>`, `List<Vehiculo>`, `List<Servicio>` y `List<Orden>`.
- Cálculos: `Orden.CalcularTotal()`, `Orden.CalcularDiasTranscurridos()`, `OrdenLogica.CalcularTotal()` y `OrdenLogica.CalcularVentasDelDia()`.

## Archivos del repositorio

- `lavacar_script.sql`: crea la base de datos con sus tablas, restricciones y datos de prueba.
- `diccionario_de_datos.md`: explica cada tabla y campo.
- `diagrama_er.png`: diagrama entidad-relación.
- `Avance_1_LavacarSystem.docx`: documento del primer avance.
- `Manual_Tecnico_LavacarSystem.docx` y `Manual_Usuario_LavacarSystem.docx`: manuales en formato APA 7.

## Uso de inteligencia artificial

Durante el proyecto usé Claude Code como apoyo. Lo usé para:
- Organizar el plan de trabajo por días.
- Que me explicara cómo separar el proyecto en capas y cómo conectar C# con SQL Server usando ADO.NET.
- Resolver errores que me salieron en Visual Studio.

