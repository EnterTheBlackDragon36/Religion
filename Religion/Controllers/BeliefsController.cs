using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Religion.Models;

namespace Religion.Controllers
{
    [ApiController]
    public class BeliefsController : Controller
    {
        private readonly ReligionContext _context;

        public BeliefsController(ReligionContext context)
        {
            _context = context;
        }

        // GET: Beliefs
        [HttpGet]
        [Route("api/Beliefs/Index")]
        public async Task<IActionResult> Index()
        {
              return _context.Beliefs != null ? 
                          Ok(await _context.Beliefs.ToListAsync()) :
                          Problem("Entity set 'ReligionContext.Beliefs'  is null.");
        }

        // GET: Beliefs/Details/5
        [HttpGet]
        [Route("api/Beliefs/Details/{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Beliefs == null)
            {
                return NotFound();
            }

            var belief = await _context.Beliefs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (belief == null)
            {
                return NotFound();
            }

            return Ok(belief);
        }

        //// GET: Beliefs/Create
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //// POST: Beliefs/Create
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,ReligiousGroupId,BeliefStatement,Description,DateCreated")] Belief belief)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(belief);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(belief);
        //}

        //// GET: Beliefs/Edit/5
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null || _context.Beliefs == null)
        //    {
        //        return NotFound();
        //    }

        //    var belief = await _context.Beliefs.FindAsync(id);
        //    if (belief == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(belief);
        //}

        //// POST: Beliefs/Edit/5
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("Id,ReligiousGroupId,BeliefStatement,Description,DateCreated")] Belief belief)
        //{
        //    if (id != belief.Id)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(belief);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!BeliefExists(belief.Id))
        //            {
        //                return NotFound();
        //            }
        //            else
        //            {
        //                throw;
        //            }
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(belief);
        //}

        //// GET: Beliefs/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null || _context.Beliefs == null)
        //    {
        //        return NotFound();
        //    }

        //    var belief = await _context.Beliefs
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (belief == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(belief);
        //}

        //// POST: Beliefs/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    if (_context.Beliefs == null)
        //    {
        //        return Problem("Entity set 'ReligionContext.Beliefs'  is null.");
        //    }
        //    var belief = await _context.Beliefs.FindAsync(id);
        //    if (belief != null)
        //    {
        //        _context.Beliefs.Remove(belief);
        //    }
            
        //    await _context.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}

        //private bool BeliefExists(int id)
        //{
        //  return (_context.Beliefs?.Any(e => e.Id == id)).GetValueOrDefault();
        //}
    }
}
