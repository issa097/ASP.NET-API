using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ConsumeApiProject.Data;
using ConsumeApiProject.Models;

namespace ConsumeApiProject.Controllers
{
    public class ShowProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ShowProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: ShowProducts
        public async Task<IActionResult> Index()
        {
            return View(await _context.ShowProduct.ToListAsync());
        }

        // GET: ShowProducts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var showProduct = await _context.ShowProduct
                .FirstOrDefaultAsync(m => m.Id == id);
            if (showProduct == null)
            {
                return NotFound();
            }

            return View(showProduct);
        }

        // GET: ShowProducts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ShowProducts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Price,Quantity,PhoneNumber")] ShowProduct showProduct)
        {
            if (ModelState.IsValid)
            {
                _context.Add(showProduct);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(showProduct);
        }

        // GET: ShowProducts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var showProduct = await _context.ShowProduct.FindAsync(id);
            if (showProduct == null)
            {
                return NotFound();
            }
            return View(showProduct);
        }

        // POST: ShowProducts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,Quantity,PhoneNumber")] ShowProduct showProduct)
        {
            if (id != showProduct.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(showProduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShowProductExists(showProduct.Id))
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
            return View(showProduct);
        }

        // GET: ShowProducts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var showProduct = await _context.ShowProduct
                .FirstOrDefaultAsync(m => m.Id == id);
            if (showProduct == null)
            {
                return NotFound();
            }

            return View(showProduct);
        }

        // POST: ShowProducts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var showProduct = await _context.ShowProduct.FindAsync(id);
            if (showProduct != null)
            {
                _context.ShowProduct.Remove(showProduct);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ShowProductExists(int id)
        {
            return _context.ShowProduct.Any(e => e.Id == id);
        }
    }
}
