# Sistema de Gestión de Inventario

Este proyecto es una aplicación de consola en C# que permite gestionar el stock de productos. Los usuarios pueden añadir productos, actualizar existencias, ver el inventario y eliminar productos.

## Estructura del Código

### Clase `Product`
- **Propósito**: Representa un producto individual en el inventario.
- **Propiedades**:
  - `Name`: Nombre del producto (string).
  - `Price`: Precio del producto (decimal).
  - `Stock`: Cantidad en stock (int).
- **Generación**: Creada para encapsular los datos de cada producto, facilitando su manejo en la lista.

### Clase `Program`
- **Lista `inventory`**: Almacena todos los productos usando `List<Product>`. Es estática para acceso global en los métodos.
- **Método `Main`**:
  - Básicamente, es el corazón del programa: muestra un menú chévere con opciones y se queda esperando que elijas qué hacer. Lee tu selección y llama al método adecuado. Si metes una opción rara, te avisa y vuelve al menú. Cuando quieres salir, ahí termina todo.
- **Método `AddProduct`**:
  - Este se encarga de agregar un nuevo producto. Te pide el nombre, el precio y cuánto stock tienes al inicio, crea el producto y lo mete directo a la lista del inventario. ¡Listo, ya está adentro!
- **Método `UpdateStock`**:
  - Aquí actualizas el stock de un producto que ya existe. Primero te pregunta el nombre, lo busca en la lista (sin importar mayúsculas o minúsculas), y si lo encuentra, te pide cuánto quieres cambiar (positivo para sumar, negativo para restar). Si no lo encuentra, te dice que no existe.
- **Método `ViewProducts`**:
  - Este es para ver todo lo que tienes. Revisa si la lista está vacía; si no, te muestra cada producto con su nombre, precio (como dinero) y stock. Si no hay nada, te avisa.
- **Método `DeleteProduct`**:
  - Para quitar un producto del inventario. Te pide el nombre, lo busca y si está, lo borra. Si no, error.

## División del Trabajo
- **Planificación**: Identifiqué las funcionalidades requeridas (añadir, actualizar, ver, eliminar) y decidí usar una estructura de menú con métodos separados para modularidad.
- **Implementación**:
  - Empecé con la clase `Product` para definir la estructura de datos.
  - Creé la lista `inventory` y el bucle del menú en `Main`.
  - Implementé cada método uno por uno, probando la lógica básica.
  - Añadí validaciones (búsqueda de productos, manejo de errores).
- **Comentarios**: Agregué comentarios mínimos para explicar el propósito de clases y métodos.
- **Diagrama**: Creé un diagrama de flujo en `diagrama_flujo.md` para visualizar el flujo del programa.

## Notas
- El programa usa consola para entrada/salida.
- No persiste datos; se pierden al cerrar.
- Manejo básico de errores (productos no encontrados, opciones inválidas).