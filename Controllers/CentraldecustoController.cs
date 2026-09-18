using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AT_SAEP2.Models;

namespace AT_SAEP2.Controllers
{
    public class CentraldecustoController : Controller
    {
        private readonly DbTasksContext _context;

        public CentraldecustoController(DbTasksContext context)
        {
            _context = context;
        }

        // GET: Centraldecusto
        public async Task<IActionResult> Index()
        {
            return View(await _context.Centraldecustos.ToListAsync());
        }

        // GET: Centraldecusto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var centraldecusto = await _context.Centraldecustos
                .FirstOrDefaultAsync(m => m.Codigo == id);
            if (centraldecusto == null)
            {
                return NotFound();
            }

            return View(centraldecusto);
        }

        // GET: Centraldecusto/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Centraldecusto/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Codigo,NomeCentral,ValorMetaAnual")] Centraldecusto centraldecusto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(centraldecusto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(centraldecusto);
        }

        // GET: Centraldecusto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var centraldecusto = await _context.Centraldecustos.FindAsync(id);
            if (centraldecusto == null)
            {
                return NotFound();
            }
            return View(centraldecusto);
        }

        // POST: Centraldecusto/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Codigo,NomeCentral,ValorMetaAnual")] Centraldecusto centraldecusto)
        {
            if (id != centraldecusto.Codigo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(centraldecusto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CentraldecustoExists(centraldecusto.Codigo))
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
            return View(centraldecusto);
        }

        // GET: Centraldecusto/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var centraldecusto = await _context.Centraldecustos
                .FirstOrDefaultAsync(m => m.Codigo == id);
            if (centraldecusto == null)
            {
                return NotFound();
            }

            return View(centraldecusto);
        }

        // POST: Centraldecusto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var centraldecusto = await _context.Centraldecustos.FindAsync(id);
            if (centraldecusto != null)
            {
                _context.Centraldecustos.Remove(centraldecusto);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CentraldecustoExists(int id)
        {
            return _context.Centraldecustos.Any(e => e.Codigo == id);
        }
    }
}
