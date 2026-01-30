using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tienda_Inventario_Web.Models;

namespace Tienda_Inventario_Web.Controllers
{
    public class EntradaInventariosController : Controller
    {
        private readonly TiendaInventarioContext _context;

        public EntradaInventariosController(TiendaInventarioContext context)
        {
            _context = context;
        }

        // GET: EntradaInventarios
        public async Task<IActionResult> Index()
        {
            var tiendaInventarioContext = _context.EntradaInventarios.Include(e => e.IdProductoNavigation).Include(e => e.IdProveedorNavigation);
            return View(await tiendaInventarioContext.ToListAsync());
        }

        // GET: EntradaInventarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entradaInventario = await _context.EntradaInventarios
                .Include(e => e.IdProductoNavigation)
                .Include(e => e.IdProveedorNavigation)
                .FirstOrDefaultAsync(m => m.IdEntrada == id);
            if (entradaInventario == null)
            {
                return NotFound();
            }

            return View(entradaInventario);
        }

        // GET: EntradaInventarios/Create
        public IActionResult Create()
        {
            ViewData["IdProducto"] = new SelectList(_context.Productos, "IdProducto", "IdProducto");
            ViewData["IdProveedor"] = new SelectList(_context.Proveedors, "IdProveedor", "IdProveedor");
            return View();
        }

        // POST: EntradaInventarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdEntrada,Fecha,Cantidad,IdProducto,IdProveedor")] EntradaInventario entradaInventario)
        {
            if (ModelState.IsValid)
            {
                _context.Add(entradaInventario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdProducto"] = new SelectList(_context.Productos, "IdProducto", "IdProducto", entradaInventario.IdProducto);
            ViewData["IdProveedor"] = new SelectList(_context.Proveedors, "IdProveedor", "IdProveedor", entradaInventario.IdProveedor);
            return View(entradaInventario);
        }

        // GET: EntradaInventarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entradaInventario = await _context.EntradaInventarios.FindAsync(id);
            if (entradaInventario == null)
            {
                return NotFound();
            }
            ViewData["IdProducto"] = new SelectList(_context.Productos, "IdProducto", "IdProducto", entradaInventario.IdProducto);
            ViewData["IdProveedor"] = new SelectList(_context.Proveedors, "IdProveedor", "IdProveedor", entradaInventario.IdProveedor);
            return View(entradaInventario);
        }

        // POST: EntradaInventarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdEntrada,Fecha,Cantidad,IdProducto,IdProveedor")] EntradaInventario entradaInventario)
        {
            if (id != entradaInventario.IdEntrada)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(entradaInventario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EntradaInventarioExists(entradaInventario.IdEntrada))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdProducto"] = new SelectList(_context.Productos, "IdProducto", "IdProducto", entradaInventario.IdProducto);
            ViewData["IdProveedor"] = new SelectList(_context.Proveedors, "IdProveedor", "IdProveedor", entradaInventario.IdProveedor);
            return View(entradaInventario);
        }

        // GET: EntradaInventarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entradaInventario = await _context.EntradaInventarios
                .Include(e => e.IdProductoNavigation)
                .Include(e => e.IdProveedorNavigation)
                .FirstOrDefaultAsync(m => m.IdEntrada == id);
            if (entradaInventario == null)
            {
                return NotFound();
            }

            return View(entradaInventario);
        }

        // POST: EntradaInventarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entradaInventario = await _context.EntradaInventarios.FindAsync(id);
            if (entradaInventario != null)
            {
                _context.EntradaInventarios.Remove(entradaInventario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EntradaInventarioExists(int id)
        {
            return _context.EntradaInventarios.Any(e => e.IdEntrada == id);
        }
    }
}
