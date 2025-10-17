se agrego un nuevo proyecto para el frontend de blazor llamado:AdventureWorks.Enterprise.WebApp para consumir api del proyecto: AdventureWorks.Enterprise.Api , necesito que realices una pantalla principal:
que contenga 4 menus:

el primero llamado Produccion con 3 submenus:
- Productos: nos debe enviar a una nueva pantalla llamada: Productos.razor en la cual se puedan agregar, modificar y eliminar productos, asi como mostrar una lista de los productos los productos se debe consumir el controlador ProduccionController.cs utilizar los metodos "products".
- Inventario: nos debe enviar a una nueva pantalla llamada: Inventario.razor en la cual se puedan agregar, modificar y eliminar inventarios, se debe consumir el controlador ProduccionController.cs y los metodos "product-inventory".
- Ordenes: nos debe enviar a una nueva pantalla llamada: Ordenes.razor en la cual se puedan crear, modificar y eliminar ordenes de trabajo, asi como mostrar una lista de las ordenes de trabajo se debe consumir el controlador ProduccionController.cs y los metodos "work-orders".

el segundo menu llamado Ordenes de Ventas y nos reenvie a una nueva pantalla llamada: OrdenesVentas.razor en la cual se puedan crear, modificar y eliminar ordenes de venta, asi como mostrar una lista de las ordenes de venta se debe consumir el controlador VentasController.cs y los metodos "sales-orders". 
al crear o modificar una orden de venta se debe seleccionar el cliente(customer) de una lista desplegable que consuma la api del proyecto: AdventureWorks.Enterprise.Api del controlador VentasController.cs del metodo GetCustomers.
asi como tambien seleccionar el vendedor(salesperson) de una lista desplegable que consuma la api del proyecto: AdventureWorks.Enterprise.Api del controlador VentasController del metodo GetSalesPersons.

el tercer menu llamado Recursos Humanos y nos reenvie a una nueva pantalla llamada: RecursosHumanos.razor en la cual se puedan agregar, modificar y eliminar empleados, asi como mostrar una lista de los empleados se debe consumir el controlador RecursosHumanosController.cs y los metodos "employees".
en la pantalla se debe de poder seleccionar a que departamento pertenece el empleado de una lista desplegable que consuma la api del proyecto: AdventureWorks.Enterprise.Api del controlador RecursosHumanosController.cs del metodo GetDepartments.

el cuarto menu llamado Reportes y nos reenvie a una nueva pantalla llamada: Reportes.razor en la cual se puedan generar los siguientes reportes:
-RRHH: Empleados con más tiempo en su departamento actual, se debe consumir el controlador RecursosHumanosController.cs y el metodo "top-employees".
-Ventas: El top 10 de productos más vendidos, se debe consumir el controlador VentasController.cs y el metodo "top-products".
-Producción: Un listado de productos con bajo inventario (ej. cantidad menor a 10), se debe consumir el controlador ProduccionController.cs y el metodo "low-inventory".

modifica _baseUrl en los servicios del proyecto AdventureWorks.Enterprise.WebApp para que utilice la api que se encuentra en  https://localhost:7159/api/

a todas las pantallas colocales un diseño novedoso y moderno.