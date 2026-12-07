# Cafetería El Espumoso (En Honor a la Abuela Odilie)

Sistema de información de escritorio para la gestión de clientes, inventario y ventas de una cafetería.

Proyecto final del curso **ISB-13 Programación II**, Ingeniería en Sistemas de Información, Universidad Internacional San Isidro Labrador (UISIL). Profesor: Ing. Joshua Granados Loría.

## Descripción

La cafetería necesita llevar el control de sus clientes, de los productos que vende y de las ventas que realiza. El sistema permite:

- **Clientes:** registrar, consultar, buscar, modificar y eliminar clientes. Cada cliente tiene un porcentaje de descuento.
- **Inventarios:** administrar los productos con su categoría, precio y stock. Calcula el estado de cada producto (Disponible, Stock bajo, Agotado o Inactivo) y el valor total del inventario.
- **Ventas:** armar una venta con varios productos, calcular subtotal, descuento del cliente, IVA (13 %) y total, registrarla en la base de datos y descontar el stock vendido. Incluye un historial de ventas.

## Integrantes

- Félix Lorenzo Araya Marín - Proyecto individual

## Tecnologías utilizadas

- Lenguaje: C#
- Interfaz gráfica: Windows Forms (.NET Framework 4.7.2)
- Entorno de desarrollo: Visual Studio
- Base de datos: Microsoft SQL Server (LocalDB)
- Administración de la base de datos: SQL Server Management Studio (SSMS)
- Control de versiones: Git y GitHub

## Requisitos para ejecutar el programa

- Windows
- Visual Studio con la carga de trabajo "Desarrollo de escritorio de .NET"
- .NET Framework 4.7.2 o superior
- SQL Server (LocalDB o una instancia local) y SQL Server Management Studio

## Instalación de la base de datos

1. Abra SQL Server Management Studio y conéctese a su servidor (por defecto `(localdb)\MSSQLLocalDB`).
2. Abra el archivo `CafeteriaElEspumosoDB.sql` de este repositorio.
3. Ejecútelo completo con **Execute** (F5). El script crea la base de datos `CafeteriaElEspumosoDB`, sus tablas, relaciones, restricciones y los datos de prueba.

El script se puede ejecutar varias veces: recrea las tablas y los datos de prueba, por lo que **borra cualquier dato que se haya guardado antes**.

## Cadena de conexión

La cadena de conexión está en el archivo `App.config`, con el nombre `CafeteriaDB`:

```xml
<connectionStrings>
  <add name="CafeteriaDB"
       connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CafeteriaElEspumosoDB;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Si usa otra instancia de SQL Server, cambie el valor de `Data Source`.

## Instrucciones para ejecutar el proyecto

1. Clone o descargue este repositorio.
2. Instale la base de datos como se indica arriba.
3. Abra la solución en Visual Studio (archivo `.sln`).
4. Revise la cadena de conexión en `App.config`.
5. Presione **F5** para ejecutar.
6. En el menú principal elija **Clientes**, **Inventarios** o **Ventas**.

## Datos de prueba

La base de datos incluye 2 usuarios, 4 clientes, 8 productos y 2 ventas de ejemplo.

| Usuario | Contraseña | Rol |
|---|---|---|
| admin | admin123 | Administrador |
| cajero | cajero123 | Cajero |

Nota: el sistema todavía no tiene pantalla de inicio de sesión. Estos usuarios existen en la tabla `Usuarios` y, en el módulo de Ventas, el cajero que registra la venta se selecciona de una lista.

## Estructura del proyecto

El código está organizado por capas:

```
IAVANCE-FELIXLORENZOARAYAMARIN
├── Entidades/          Capa de lógica: clases y reglas de negocio
│   ├── Persona.cs      Clase base abstracta
│   ├── Cliente.cs      Hereda de Persona
│   ├── Usuario.cs      Hereda de Persona
│   ├── Producto.cs
│   ├── Venta.cs        Cálculo de subtotal, descuento, IVA y total
│   └── DetalleVenta.cs
├── Datos/              Acceso a la base de datos
│   ├── ConexionBD.cs
│   ├── ClienteDatos.cs
│   ├── ProductoDatos.cs
│   ├── UsuarioDatos.cs
│   └── VentaDatos.cs   Registro de la venta con transacción
├── Formularios/        Capa de interfaz
│   ├── FrmClientes.cs
│   ├── FrmInventario.cs
│   └── FrmVentas.cs
├── Form1.cs            Menú principal
├── App.config          Cadena de conexión
└── CafeteriaElEspumosoDB.sql
```

### Aspectos de programación aplicados

- **Herencia:** `Cliente` y `Usuario` heredan de la clase abstracta `Persona`.
- **Encapsulamiento:** atributos privados con propiedades `get` y `set` y validaciones en los `set`.
- **Polimorfismo:** el método `ObtenerResumen()` se sobrescribe en las clases hijas.
- **Atributos calculados:** `NombreCompleto`, `ValorInventario`, `EstadoStock`, `SubtotalLinea`, `Subtotal`, `Descuento`, `Impuesto` y `Total`.
- **Colecciones:** `List<T>` para los detalles de la venta y para las listas de registros.
- **Validaciones:** campos vacíos, formatos, rangos y duplicados, con `ErrorProvider` y mensajes al usuario.
- **Manejo de errores:** excepciones de conexión, registros inexistentes y violaciones de llave foránea o de unicidad.
- **Transacciones:** el registro de una venta guarda el encabezado, los detalles y el descuento de stock en una sola operación.

## Herramientas adicionales

No se usaron bibliotecas externas. Solo se usan los componentes de .NET Framework (`System.Data.SqlClient`, `System.Configuration` y Windows Forms).

## Estado del proyecto

- El proyecto queda listo para ser utilizando y entregado al profesor, con las diferentes módulos que fueron solicitados. 

## Declaración del uso de inteligencia artificial generativa


- Se hizo uso de la Herramienta: Claude (Anthropic).
- Se buscó la guía y conceptos, apoyo en la depuración de errores de compilación y del diseñador de Windows Forms, ejemplos de código y apoyo en la redacción de la documentación.
- En casa paso y etapa se hacen y pruebas las diferentes capas de acceso a datos, formularios de clientes, inventario y ventas, validaciones y borrador de este README.
- El sistema es funcional y permite llevar un control, es una lastima la parte visual, ya poder sacar la página y hacer el FrontIn a como debe de hacerse y venderse.

Soy responsable de todo el código entregado y puedo explicar su funcionamiento.
