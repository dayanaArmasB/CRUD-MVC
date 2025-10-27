using Microsoft.AspNetCore.Mvc;
using TiendaMVC.Data;
using TiendaMVC.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace TiendaMVC.Controllers
{
    public class ProductoController : Controller
    {
        // Campo privado solo de lectura para acceder al contexto de base de datos
        private readonly AppDbContext _context;

        // Constructor que recibe el contexto mediante inyección de dependencias (DI)
        public ProductoController(AppDbContext context)
        {
            _context = context; // Asigna el contexto recibido al campo interno
        }

    // Acción que muestra la lista de productos (GET: /Producto/Index)
        public async Task<IActionResult> Index()
        {
            // Obtiene todos los productos de la base de datos de forma asíncrona
            var productos = await _context.Productos.ToListAsync();

            // Retorna la vista "Index" pasando la lista como modelo
            return View(productos);
        }


        // Acción que muestra el formulario para crear un nuevo producto (GET)
        public IActionResult Crear()
        {
            return View(); // Devuelve la vista vacía del formulario
        }

        // Acción que recibe los datos del formulario de creación (POST)
        [HttpPost]
        public async Task<IActionResult> Crear(Producto p)
        {
            // Verifica si las validaciones del modelo (DataAnnotations) se cumplen
            if (ModelState.IsValid)
            {
                // Agrega el nuevo producto al contexto (aún no guarda en BD)
                _context.Productos.Add(p);

                // Guarda los cambios en la base de datos
                await _context.SaveChangesAsync();

                // Redirige al listado principal
                return RedirectToAction("Index");
            }

            // Si hay errores, vuelve a mostrar el formulario con los datos ingresados
            return View(p);
        }

        // Acción que muestra el formulario de edición de un producto existente (GET)
        public async Task<IActionResult> Editar(int id)
        {
            // Busca el producto por su Id en la base de datos
            var producto = await _context.Productos.FindAsync(id);

            // Si no existe, devuelve una respuesta 404
            if (producto == null) return NotFound();

            // Si se encuentra, devuelve la vista con los datos del producto
            return View(producto);
        }

        // Acción que procesa el formulario de edición (POST)
        [HttpPost]
        public async Task<IActionResult> Editar(Producto actualizado)
        {
            // Si las validaciones fallan, se devuelve la vista con los errores
            if (!ModelState.IsValid) return View(actualizado);

            // Busca el producto original en la base de datos
            var producto = await _context.Productos.FindAsync(actualizado.Id);

            // Si no existe, devuelve 404
            if (producto == null) return NotFound();

            // Actualiza los campos del producto original con los nuevos valores
            producto.Nombre = actualizado.Nombre;
            producto.Precio = actualizado.Precio;
            producto.Stock = actualizado.Stock;

            // Guarda los cambios en la base de datos
            await _context.SaveChangesAsync();

            // Redirige al listado principal
            return RedirectToAction("Index");
        }

        // Acción que muestra la vista de confirmación para eliminar (GET)
        public async Task<IActionResult> Eliminar(int id)
        {
            // Busca el producto por Id
            var producto = await _context.Productos.FindAsync(id);

            // Si no existe, 404
            if (producto == null) return NotFound();

            // Muestra la vista de confirmación con los datos del producto
            return View(producto);
        }

        // Acción que confirma la eliminación (POST)
        // "ActionName" permite usar el mismo nombre de ruta 'Eliminar' para GET y POST
        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            // Busca el producto a eliminar
            var producto = await _context.Productos.FindAsync(id);

            // Si existe, lo elimina del contexto
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }

            // Redirige al listado
            return RedirectToAction("Index");
        }

        /* 
         
         // 🧠 Simulamos una base de datos en memoria con una lista estática
        private static List<Producto> productos = new List<Producto>()
        {
            new Producto { Id = 1, Nombre = "Laptop", Precio = 2500, Stock = 5 },
            new Producto { Id = 2, Nombre = "Mouse", Precio = 50, Stock = 30 }
        };

        // ✅ Muestra la lista completa de productos
        public IActionResult Index()
        {
            // Enviamos la lista de productos a la vista Index.cshtml
            return View(productos);
        }

        // ✅ Muestra el formulario para crear un nuevo producto
        public IActionResult Crear()
        {
            // Simplemente carga la vista vacía (sin datos)
            return View();
        }

        // ✅ Método POST: recibe los datos del formulario de creación
        [HttpPost]
        public IActionResult Crear(Producto p)
        {
            // Asigna un nuevo ID (máximo ID actual + 1)
            p.Id = productos.Max(x => x.Id) + 1;

            // Agrega el nuevo producto a la lista
            productos.Add(p);

            // Redirige al listado principal
            return RedirectToAction("Index");
        }

        // ✅ Muestra el formulario de edición con los datos de un producto
        public IActionResult Editar(int id)
        {
            // Busca el producto que tenga el ID indicado
            var producto = productos.FirstOrDefault(p => p.Id == id);

            // Envía el producto encontrado a la vista para mostrar sus datos en el formulario
            return View(producto);
        }

        // ✅ Método POST: guarda los cambios del producto editado
        [HttpPost]
        public IActionResult Editar(Producto actualizado)
        {
            // Busca el producto original
            var producto = productos.FirstOrDefault(p => p.Id == actualizado.Id);

            // Si existe, actualiza sus valores
            if (producto != null)
            {
                producto.Nombre = actualizado.Nombre;
                producto.Precio = actualizado.Precio;
                producto.Stock = actualizado.Stock;
            }

            // Redirige al listado principal
            return RedirectToAction("Index");
        }

        // ✅ Muestra una vista de confirmación antes de eliminar
        public IActionResult Eliminar(int id)
        {
            // Busca el producto que se desea eliminar
            var producto = productos.FirstOrDefault(p => p.Id == id);

            // Envía los datos del producto a la vista para confirmar la eliminación
            return View(producto);
        }

        // ✅ Método POST: elimina definitivamente el producto
        [HttpPost, ActionName("Eliminar")]
        public IActionResult ConfirmarEliminar(int id)
        {
            // Busca el producto por su ID
            var producto = productos.FirstOrDefault(p => p.Id == id);

            // Si existe, lo elimina de la lista
            if (producto != null)
                productos.Remove(producto);

            // Redirige nuevamente al listado
            return RedirectToAction("Index");
        }
    }
        
         */



    }

}

