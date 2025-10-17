# Manual de Usuario - Módulo de Producción
## AdventureWorks Enterprise

---

### **?? Información General**

| **Campo** | **Valor** |
|-----------|-----------|
| **Sistema** | AdventureWorks Enterprise |
| **Módulo** | Producción |
| **Versión** | 1.0 |
| **Fecha** | Diciembre 2024 |
| **Usuarios** | Personal de Producción, Supervisores, Administradores |

---

## **?? Introducción**

El Módulo de Producción de AdventureWorks Enterprise le permite gestionar de manera integral todos los aspectos relacionados con la producción de su empresa, incluyendo:

- **?? Productos**: Catálogo completo de productos
- **?? Inventario**: Control de existencias por ubicación
- **?? Órdenes de Trabajo**: Planificación y seguimiento de producción

### **?? Beneficios del Sistema**
- ? Control completo del inventario en tiempo real
- ? Gestión eficiente de órdenes de producción
- ? Seguimiento detallado de productos
- ? Reportes automáticos de bajo inventario
- ? Interfaz intuitiva y moderna

---

## **?? Navegación en el Módulo**

### **Acceso al Módulo de Producción**

1. **Desde el menú principal**: Haga clic en **"Producción"** en la barra de navegación
2. **Submenús disponibles**:
   - ?? **Productos** (`/productos`)
   - ?? **Inventario** (`/inventario`) 
   - ?? **Órdenes** (`/ordenes`)

### **Elementos Comunes de la Interfaz**

| **Elemento** | **Descripción** |
|--------------|-----------------|
| ?? **Botón Azul** | Acciones principales (Nuevo, Guardar) |
| ?? **Botón Lápiz** | Editar registro |
| ??? **Botón Ojo** | Ver detalles |
| ? **Badge Verde** | Estado positivo/activo |
| ?? **Badge Amarillo** | Advertencia/atención |
| ? **Badge Rojo** | Estado crítico/inactivo |

---

## **?? Submódulo: Productos**

### **?? Propósito**
Gestione el catálogo completo de productos de su empresa, incluyendo información técnica, precios, y especificaciones.

### **?? Ubicación**
**Menú Principal** ? **Producción** ? **Productos** ? `/productos`

---

### **?? Pantalla Principal de Productos**

#### **Elementos de la Pantalla:**

1. **Encabezado**
   - ??? Título: "Gestión de Productos"
   - ? Botón "Nuevo Producto" (esquina superior derecha)

2. **Tabla de Productos**
   - **ID**: Identificador único del producto
   - **Nombre**: Denominación del producto
   - **Número**: Código del producto
   - **Color**: Color del producto (si aplica)
   - **Costo Estándar**: Costo de fabricación
   - **Precio Lista**: Precio de venta sugerido
   - **Stock Seguridad**: Nivel mínimo de inventario
   - **Acciones**: Botones para editar y ver detalles

3. **Controles de Paginación**
   - Navegación entre páginas
   - Selector de registros por página (40 por defecto)

---

### **? Crear Nuevo Producto**

#### **Pasos a Seguir:**

1. **Iniciar Creación**
   ```
   Clic en "Nuevo Producto" ? Se abre ventana modal
   ```

2. **Completar Formulario**
   ```
   Campos Obligatorios (*):
   • Nombre*: Ingrese nombre del producto
   • Número de Producto*: Código único (no editable después)
   • Costo Estándar*: Valor numérico con decimales
   • Precio Lista*: Precio de venta
   • Stock de Seguridad*: Cantidad mínima
   • Punto de Reorden*: Nivel para reabastecimiento
   • Fecha de Inicio de Venta*: Seleccione fecha
   
   Campos Opcionales:
   • Color: Descripción del color
   • Días de Manufactura: Tiempo de producción
   ```

3. **Guardar Producto**
   ```
   Clic en "Guardar" ? Confirmación ? Actualización de lista
   ```

#### **?? Validaciones Importantes:**
- El **Número de Producto** debe ser único en el sistema
- **Costos y precios** deben ser valores positivos
- **Stock de Seguridad** debe ser mayor a 0
- **Fecha de Inicio** es obligatoria

---

### **?? Editar Producto Existente**

#### **Pasos a Seguir:**

1. **Seleccionar Producto**
   ```
   Localizar producto en la tabla ? Clic en botón ?? (Editar)
   ```

2. **Modificar Información**
   ```
   Campos Editables:
   • Nombre
   • Color  
   • Costo Estándar
   • Precio Lista
   • Stock de Seguridad
   • Punto de Reorden
   • Días de Manufactura
   
   Campos NO Editables:
   • Número de Producto (bloqueado)
   • ID (sistema)
   ```

3. **Confirmar Cambios**
   ```
   Clic en "Guardar" ? Mensaje de confirmación
   ```

---

### **??? Ver Detalles de Producto**

#### **Información Mostrada:**
- **Datos Básicos**: ID, Nombre, Número, Color
- **Especificaciones**: Tamaño, Peso
- **Costos**: Estándar y Lista
- **Inventario**: Stock de Seguridad, Punto de Reorden
- **Producción**: Días de Manufactura
- **Fechas**: Inicio y fin de venta

#### **Acceso:**
```
Tabla de productos ? Clic en botón ??? (Ver) ? Modal de detalles
```

---

## **?? Submódulo: Inventario**

### **?? Propósito**
Controle las existencias de productos por ubicación, estante y bin, manteniendo un registro preciso del inventario disponible.

### **?? Ubicación**
**Menú Principal** ? **Producción** ? **Inventario** ? `/inventario`

---

### **?? Pantalla Principal de Inventario**

#### **Elementos de la Pantalla:**

1. **Encabezado**
   - ?? Título: "Gestión de Inventario"
   - ? Botón "Nuevo Inventario"

2. **Tabla de Inventario**
   - **Producto ID**: Identificador del producto
   - **Ubicación ID**: Código de la ubicación
   - **Ubicación**: Nombre descriptivo del lugar
   - **Estante**: Identificación del estante
   - **Bin**: Número del compartimento
   - **Cantidad**: Stock actual con indicadores de color:
     - ?? **Rojo**: ? 10 unidades (crítico)
     - ?? **Amarillo**: 11-50 unidades (bajo)
     - ?? **Verde**: > 50 unidades (normal)

3. **Controles**
   - Paginación estándar
   - Botón de edición por registro

---

### **? Crear Nuevo Registro de Inventario**

#### **Pasos a Seguir:**

1. **Iniciar Creación**
   ```
   Clic en "Nuevo Inventario" ? Modal de creación
   ```

2. **Completar Datos**
   ```
   Campos Obligatorios (*):
   • Producto ID*: Número del producto existente
   • Ubicación ID*: Código de la ubicación
   • Estante*: Identificador del estante
   • Cantidad*: Número de unidades (? 0)
   
   Campos Opcionales:
   • Bin: Número de compartimento (0-100)
   ```

3. **Validar y Guardar**
   ```
   Verificar datos ? Clic en "Guardar" ? Confirmación
   ```

#### **?? Reglas de Negocio:**
- **Producto debe existir** en el sistema
- **Combinación única**: Un producto solo puede tener un registro por ubicación
- **Cantidad** puede ser cero (inventario agotado)
- **Bin** tiene rango válido de 0 a 100

---

### **?? Editar Inventario Existente**

#### **Campos Modificables:**
- ? **Estante**: Cambiar identificación
- ? **Bin**: Modificar número de compartimento  
- ? **Cantidad**: Actualizar existencias

#### **Campos Fijos:**
- ?? **Producto ID**: No modificable
- ?? **Ubicación ID**: No modificable

#### **Proceso de Edición:**
```
1. Localizar registro en tabla
2. Clic en botón ?? (Editar)
3. Modificar campos permitidos
4. Guardar cambios
5. Confirmar actualización
```

---

### **?? Interpretación de Niveles de Inventario**

| **Color Badge** | **Rango** | **Significado** | **Acción Recomendada** |
|-----------------|-----------|-----------------|------------------------|
| ?? **Rojo** | ? 10 | Inventario Crítico | Reabastecer URGENTE |
| ?? **Amarillo** | 11-50 | Inventario Bajo | Planificar reabastecimiento |
| ?? **Verde** | > 50 | Inventario Normal | Monitoreo rutinario |

---

## **?? Submódulo: Órdenes de Trabajo**

### **?? Propósito**
Planifique, programe y dé seguimiento a las órdenes de producción, controlando cantidades, fechas y estado de avance.

### **?? Ubicación**
**Menú Principal** ? **Producción** ? **Órdenes** ? `/ordenes`

---

### **?? Pantalla Principal de Órdenes de Trabajo**

#### **Elementos de la Pantalla:**

1. **Encabezado**
   - ?? Título: "Órdenes de Trabajo"
   - ? Botón "Nueva Orden"

2. **Tabla de Órdenes**
   - **ID Orden**: Identificador único
   - **Producto**: Nombre del producto a fabricar
   - **Cantidad Ordenada**: Unidades solicitadas
   - **Cantidad En Stock**: Unidades completadas (Ordenada - Desechada)
   - **Desechada**: Unidades perdidas en producción
   - **Fecha Inicio**: Comienzo programado
   - **Fecha Vencimiento**: Fecha límite de entrega
   - **Estado**: Indicador visual del progreso:
     - ?? **Completada**: Orden finalizada
     - ?? **Vencida**: Pasó fecha límite sin completar
     - ?? **En Proceso**: Actualmente en producción

---

### **? Crear Nueva Orden de Trabajo**

#### **Pasos a Seguir:**

1. **Iniciar Orden**
   ```
   Clic en "Nueva Orden" ? Modal de creación
   ```

2. **Definir Parámetros**
   ```
   Campos Obligatorios (*):
   • Producto ID*: Código del producto a fabricar
   • Cantidad Ordenada*: Unidades a producir (> 0)
   • Fecha de Inicio*: Cuándo comenzar (hoy por defecto)
   • Fecha de Vencimiento*: Fecha límite (+7 días por defecto)
   
   Campos Opcionales:
   • Cantidad Desechada: Unidades perdidas (0 por defecto)
   • Fecha de Finalización: Cuándo se completó (vacío = en proceso)
   ```

3. **Validar Fechas**
   ```
   Verificaciones Automáticas:
   • Fecha Vencimiento ? Fecha Inicio
   • Fecha Finalización ? Fecha Inicio (si se especifica)
   • Producto debe existir en sistema
   ```

4. **Crear Orden**
   ```
   Clic en "Guardar" ? Validación ? Confirmación
   ```

---

### **?? Gestionar Orden Existente**

#### **Campos Modificables:**
- ? **Cantidad Ordenada**: Ajustar producción requerida
- ? **Cantidad Desechada**: Registrar pérdidas
- ? **Fecha Vencimiento**: Extender o adelantar entrega
- ? **Fecha Finalización**: Marcar como completada

#### **Campos Fijos:**
- ?? **Producto ID**: No modificable una vez creada
- ?? **Fecha de Inicio**: No modificable una vez iniciada

#### **Proceso de Actualización:**
```
1. Localizar orden en tabla
2. Clic en botón ?? (Editar)  
3. Actualizar campos según progreso
4. Guardar cambios
5. Estado se actualiza automáticamente
```

---

### **?? Estados de Órdenes de Trabajo**

#### **?? Completada**
- **Criterio**: Tiene fecha de finalización
- **Significado**: Producción terminada
- **Acciones**: Solo consulta, no modificable

#### **?? Vencida**
- **Criterio**: Fecha vencimiento < Hoy + Sin fecha finalización
- **Significado**: Orden atrasada
- **Acciones**: Revisar motivos, extender fecha, o completar

#### **?? En Proceso**
- **Criterio**: Fecha vencimiento ? Hoy + Sin fecha finalización
- **Significado**: Producción activa dentro de plazo
- **Acciones**: Seguimiento normal, actualizar progreso

---

### **?? Cálculos Automáticos**

#### **Cantidad En Stock**
```
Cantidad En Stock = Cantidad Ordenada - Cantidad Desechada
```

**Ejemplo:**
- Ordenada: 100 unidades
- Desechada: 5 unidades  
- **En Stock: 95 unidades**

#### **Estado Automático**
El sistema calcula el estado basado en:
1. **Fecha de finalización** (si existe ? Completada)
2. **Fecha de vencimiento vs. hoy** (si vencida ? Vencida)
3. **Por defecto** ? En Proceso

---

## **?? Características de la Interfaz**

### **?? Diseño Visual**

#### **Esquema de Colores por Módulo:**
- ?? **Productos**: Azul primario (`btn-primary`, `text-primary`)
- ?? **Inventario**: Verde (`btn-success`, `text-success`)  
- ?? **Órdenes**: Amarillo/Naranja (`btn-warning`, `text-warning`)

#### **Iconografía:**
- ?? **Productos**: `bi-box-seam` (caja sellada)
- ?? **Inventario**: `bi-stack` (pila/stock)
- ?? **Órdenes**: `bi-clipboard-check` (lista de verificación)

### **?? Responsividad**

#### **Adaptación por Dispositivo:**
- **Desktop**: Vista completa de tabla con todas las columnas
- **Tablet**: Tabla con scroll horizontal
- **Móvil**: Cards apiladas (en futuras versiones)

#### **Controles de Navegación:**
- **Paginación**: Botones Anterior/Siguiente + números de página
- **Registros por página**: Selector desplegable (20, 40, 60, 100)
- **Navegación total**: "Mostrando X-Y de Z registros"

### **? Funcionalidades Interactivas**

#### **Modales (Ventanas Emergentes):**
- **Crear/Editar**: Formularios en ventana modal
- **Detalles**: Información completa de solo lectura
- **Confirmaciones**: Alertas JavaScript para acciones críticas

#### **Validaciones en Tiempo Real:**
- **Campos requeridos**: Marcados con asterisco (*)
- **Tipos de datos**: Validación automática (números, fechas)
- **Rangos**: Verificación de valores mínimos/máximos
- **Formatos**: Validación de estructura de datos

---

## **?? Mensajes y Notificaciones**

### **? Mensajes de Éxito**
- "Producto creado exitosamente"
- "Inventario actualizado exitosamente"  
- "Orden de trabajo creada exitosamente"

### **? Mensajes de Error**
- "Error al crear el producto"
- "Error al cargar inventarios: [detalle]"
- "El producto con ID X no existe"

### **?? Validaciones**
- "El nombre del producto es requerido"
- "La cantidad debe ser mayor a 0"
- "Ya existe inventario para este producto en esa ubicación"

---

## **?? Consejos y Mejores Prácticas**

### **?? Gestión de Productos**

#### **? Recomendaciones:**
- **Nombres descriptivos**: Use nombres claros y específicos
- **Códigos únicos**: Establezca convención para números de producto
- **Costos actualizados**: Revise precios regularmente
- **Fechas coherentes**: Verifique fechas de inicio/fin de venta

#### **? Errores Comunes:**
- Duplicar números de producto
- Costos negativos o cero
- Fechas de fin anteriores al inicio
- Stock de seguridad insuficiente

### **?? Control de Inventario**

#### **? Estrategias Efectivas:**
- **Revisiones regulares**: Verifique niveles semanalmente
- **Códigos consistentes**: Use nomenclatura estándar para estantes
- **Alertas de stock**: Atienda badges rojos inmediatamente
- **Ubicaciones lógicas**: Organice por tipo de producto

#### **?? Puntos de Atención:**
- No permita inventario negativo
- Verifique ubicaciones físicas vs sistema
- Actualice cantidades después de movimientos
- Mantenga registros de auditoría

### **?? Planificación de Producción**

#### **? Buenas Prácticas:**
- **Fechas realistas**: Considere capacidad de producción
- **Buffer de tiempo**: Agregue margen para imprevistos
- **Priorización**: Ordene por fecha de vencimiento
- **Seguimiento activo**: Actualice progreso regularmente

#### **?? Indicadores Clave:**
- Porcentaje de órdenes a tiempo
- Cantidad promedio desechada
- Tiempo promedio de producción
- Órdenes vencidas por período

---

## **?? Solución de Problemas Comunes**

### **? Problema: "No puedo crear un producto"**

#### **Posibles Causas:**
1. **Número duplicado**: Ya existe producto con ese código
2. **Campos vacíos**: Faltan datos obligatorios (*)
3. **Valores inválidos**: Costos negativos, fechas incorrectas

#### **Soluciones:**
```
1. Verificar unicidad del número de producto
2. Completar todos los campos requeridos
3. Validar que costos sean > 0
4. Confirmar fecha de inicio válida
```

---

### **? Problema: "Error al actualizar inventario"**

#### **Posibles Causas:**
1. **Producto inexistente**: ID de producto no válido
2. **Ubicación duplicada**: Ya hay registro para esa combinación
3. **Valores fuera de rango**: Bin > 100 o cantidad negativa

#### **Soluciones:**
```
1. Verificar que el producto exista en el sistema
2. Revisar si ya hay inventario en esa ubicación
3. Validar rangos: Bin (0-100), Cantidad (? 0)
```

---

### **? Problema: "Orden de trabajo no se guarda"**

#### **Posibles Causas:**
1. **Producto inexistente**: ID de producto incorrecto
2. **Fechas inválidas**: Vencimiento antes que inicio
3. **Cantidades incorrectas**: Valores negativos o cero

#### **Soluciones:**
```
1. Confirmar que el producto existe
2. Verificar: Fecha Vencimiento ? Fecha Inicio
3. Asegurar: Cantidad Ordenada > 0
```

---

## **?? Soporte y Contacto**

### **??? Soporte Técnico**
- **Email**: soporte@adventureworks.com
- **Teléfono**: +1 (555) 123-4567
- **Horario**: Lunes a Viernes, 8:00 AM - 6:00 PM

### **?? Recursos Adicionales**
- **Manual Técnico**: DocTecnica.md
- **Videos Tutoriales**: [Portal de Capacitación]
- **FAQ**: [Base de Conocimiento]
- **Actualizaciones**: [Portal de Descargas]

### **?? Reportar Problemas**
Para reportar errores o sugerir mejoras:
1. Capture pantalla del error
2. Describa pasos para reproducir
3. Incluya información del navegador
4. Envíe a: bugs@adventureworks.com

---

### **?? Información de Versión**

| **Campo** | **Valor** |
|-----------|-----------|
| **Versión Sistema** | AdventureWorks Enterprise v1.0 |
| **Última Actualización** | Diciembre 2024 |
| **Compatibilidad** | Chrome 90+, Firefox 88+, Edge 90+ |
| **Resolución Recomendada** | 1920x1080 o superior |

---

**?? ¿Necesita ayuda adicional?**  
Contacte a nuestro equipo de soporte técnico en **soporte@adventureworks.com**

**?? ¿Desea capacitación?**  
Consulte nuestros programas de entrenamiento disponibles

---

*© 2024 AdventureWorks Enterprise. Todos los derechos reservados.*