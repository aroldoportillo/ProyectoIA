#Descripcion del proyecto
se realizara la creacion de una api, la cual utiliza la base de datos adventureWorks2014, el sistema tendra 3 modulos Recursos Humanos, Ventas y Produccion.
las tablas a utilizar se encuentran en: C:\Users\aroldoportillo\source\repos\AdventureWorks.Enterprise.Api\BD.md
la solucion debe estar en C# y utilizar Entity Framework Core para la gestion de datos.

el proyecto a usar es AdventureWorks.Enterprise.Api
crea los tres controller dentro del proyecto AdventureWorks.Enterprise.Api:

1-crea el controlador RecursosHumanosController.
 Debe permitir CRUD completo sobre la tabla Employee, genera los metodos get, post y put necesarios para el crud, se debe de poder seleccionar departamento para el empleado en el crud al crear empleado o modificarlo.
Implementa validaciones, manejo de excepciones con try-catch.
Usa DTOs para entrada y salida de datos y entity framework core para la gestion de datos.

2-Crea el controlador VentasController
Se debe permitir CRUD completo sobre la tabla SalesOrderHeader la cual es la tabla encabezado y 
la tabla SalesOrderDetail la cual es la tabla detalle, genera los metodos get, post y put necesarios para el crud,
se debe de poder seleccionar el cliente y los productos en el crud al crear o modificar una orden de venta.
tambien se debe poder seleccionar el empleado que realiza la venta el cual esta relacionado con la tabla Sales.SalesPerson.
Implementa validaciones, manejo de excepciones con try-catch.

3-Crea el controlador ProduccionController
debe permitir CRUD completo sobre la tabla Product la cual es la tabla de productos y la tabla ProductInventory
 la cual es la tabla de inventario, genera los metodos get, post y put necesarios para el crud,
 utiliza la tabla WorkOrder para gestionar las ordenes de produccion y tambien la tabla productsubcategory para gestionar las subcategorias de productos.
implementa validaciones, manejo de excepciones con try-catch.
usa DTOs para entrada y salida de datos y entity framework core para la gestion de datos.

genera los modelos correspondientes a los DTOs para cada controlador.

 Modifica mi archivo 'appsettings.json' para agregar una cadena de conexión llamada 'DefaultConnection'. Debe apuntar a la base de datos
'AdventureWorks2014' en mi servidor local SQL Express: localhost (usando Integrated Security).

configura la inyección de dependencias en Program.cs. Registra el AdventureWorksDbContext para que use SQL Server con la cadena de conexión 'DefaultConnection'