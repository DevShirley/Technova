using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechNova.Data;
using TechNova.Models;

namespace TechNova.Controllers
{
    [Authorize]
    public class VentasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTADO DE VENTAS
        public async Task<IActionResult> Index(string buscarCliente, DateTime? fecha)
        {
            var ventas = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                .ThenInclude(d => d.Producto)
                .AsQueryable();

            if (!string.IsNullOrEmpty(buscarCliente))
            {
                ventas = ventas.Where(v =>
                    v.Cliente.NombreCompleto.Contains(buscarCliente));
            }

            if (fecha.HasValue)
            {
                ventas = ventas.Where(v =>
                    v.Fecha.Date == fecha.Value.Date);
            }

            return View(await ventas.ToListAsync());
        }

        // FORMULARIO
        public IActionResult Create()
        {
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Productos = _context.Productos.ToList();
            return View();
        }

        // GUARDAR VENTA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int ClienteId,
            int[] ProductoId,
            int[] Cantidad)
        {
            var cliente = await _context.Clientes.FindAsync(ClienteId);
            if (cliente == null)
            {
                ModelState.AddModelError("", "Cliente no encontrado");
                ViewBag.Clientes = _context.Clientes.ToList();
                ViewBag.Productos = _context.Productos.ToList();
                return View();
            }

            var venta = new Venta
            {
                ClienteId = ClienteId,
                Cliente = cliente,
                Fecha = DateTime.Now
            };

            decimal total = 0;

            for (int i = 0; i < ProductoId.Length; i++)
            {
                var producto = await _context.Productos.FindAsync(ProductoId[i]);

                if (producto == null)
                {
                    ModelState.AddModelError("", "Producto no encontrado");
                    ViewBag.Clientes = _context.Clientes.ToList();
                    ViewBag.Productos = _context.Productos.ToList();
                    return View();
                }

                if (producto.Stock < Cantidad[i])
                {
                    ModelState.AddModelError("", $"Stock insuficiente para {producto.Nombre}");
                    ViewBag.Clientes = _context.Clientes.ToList();
                    ViewBag.Productos = _context.Productos.ToList();
                    return View();
                }

                producto.Stock -= Cantidad[i];

                var detalle = new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Producto = producto,
                    Venta = venta,
                    Cantidad = Cantidad[i],
                    PrecioUnitario = producto.Precio
                };

                total += detalle.Subtotal;
                venta.Detalles.Add(detalle);
            }

            venta.Total = total;

            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // VER DETALLES DE VENTA
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        // API PARA OBTENER PRECIO DE PRODUCTO (AJAX)
        [HttpGet]
        public async Task<IActionResult> ObtenerPrecioProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return Json(new { success = false });
            }

            return Json(new
            {
                success = true,
                precio = producto.Precio,
                stock = producto.Stock,
                nombre = producto.Nombre
            });
        }
    }
}
