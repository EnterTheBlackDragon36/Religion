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
    public class ReligousGroupsController : Controller
    {
        private readonly ReligionContext _context;

        public ReligousGroupsController(ReligionContext context)
        {
            _context = context;
        }

        // GET: ReligousGroups
        [HttpGet]
        [Route("api/ReligousGroups/Index")]
        public async Task<IActionResult> Index()
        {
              return _context.ReligousGroups != null ? 
                          Ok(await _context.ReligousGroups.ToListAsync()) :
                          Problem("Entity set 'ReligionContext.ReligousGroups'  is null.");
        }

        // GET: ReligousGroups/Details/5
        [HttpGet]
        [Route("api/ReligousGroups/Details/{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.ReligousGroups == null)
            {
                return NotFound();
            }

            var religousGroup = await _context.ReligousGroups
                .FirstOrDefaultAsync(m => m.Id == id);
            if (religousGroup == null)
            {
                return NotFound();
            }

            return Ok(religousGroup);
        }

        //// GET: ReligousGroups/Create
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //// POST: ReligousGroups/Create
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,Name,Origin,FounderId,DateCreated")] ReligousGroup religousGroup)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(religousGroup);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(religousGroup);
        //}

        //// GET: ReligousGroups/Edit/5
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null || _context.ReligousGroups == null)
        //    {
        //        return NotFound();
        //    }

        //    var religousGroup = await _context.ReligousGroups.FindAsync(id);
        //    if (religousGroup == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(religousGroup);
        //}

        //// POST: ReligousGroups/Edit/5
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Origin,FounderId,DateCreated")] ReligousGroup religousGroup)
        //{
        //    if (id != religousGroup.Id)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(religousGroup);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!ReligousGroupExists(religousGroup.Id))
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
        //    return View(religousGroup);
        //}

        //// GET: ReligousGroups/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null || _context.ReligousGroups == null)
        //    {
        //        return NotFound();
        //    }

        //    var religousGroup = await _context.ReligousGroups
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (religousGroup == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(religousGroup);
        //}

        //// POST: ReligousGroups/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    if (_context.ReligousGroups == null)
        //    {
        //        return Problem("Entity set 'ReligionContext.ReligousGroups'  is null.");
        //    }
        //    var religousGroup = await _context.ReligousGroups.FindAsync(id);
        //    if (religousGroup != null)
        //    {
        //        _context.ReligousGroups.Remove(religousGroup);
        //    }
            
        //    await _context.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}

        //private bool ReligousGroupExists(int id)
        //{
        //  return (_context.ReligousGroups?.Any(e => e.Id == id)).GetValueOrDefault();
        //}
    }
}
