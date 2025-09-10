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
    public class HolyTextsController : Controller
    {
        private readonly ReligionContext _context;

        public HolyTextsController(ReligionContext context)
        {
            _context = context;
        }

        // GET: HolyTexts
        [HttpGet]
        [Route("api/HolyTexts/Index")]
        public async Task<IActionResult> Index()
        {
              return _context.HolyTexts != null ? 
                          Ok(await _context.HolyTexts.ToListAsync()) :
                          Problem("Entity set 'ReligionContext.HolyTexts'  is null.");
        }

        // GET: HolyTexts/Details/5
        [HttpGet]
        [Route("api/HolyTexts/Details/{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.HolyTexts == null)
            {
                return NotFound();
            }

            var holyText = await _context.HolyTexts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (holyText == null)
            {
                return NotFound();
            }

            return Ok(holyText);
        }

        //// GET: HolyTexts/Create
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //// POST: HolyTexts/Create
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,TextTitle,Language,KeyVerses,DateCreated")] HolyText holyText)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(holyText);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(holyText);
        //}

        //// GET: HolyTexts/Edit/5
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null || _context.HolyTexts == null)
        //    {
        //        return NotFound();
        //    }

        //    var holyText = await _context.HolyTexts.FindAsync(id);
        //    if (holyText == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(holyText);
        //}

        //// POST: HolyTexts/Edit/5
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("Id,TextTitle,Language,KeyVerses,DateCreated")] HolyText holyText)
        //{
        //    if (id != holyText.Id)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(holyText);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!HolyTextExists(holyText.Id))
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
        //    return View(holyText);
        //}

        //// GET: HolyTexts/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null || _context.HolyTexts == null)
        //    {
        //        return NotFound();
        //    }

        //    var holyText = await _context.HolyTexts
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (holyText == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(holyText);
        //}

        //// POST: HolyTexts/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    if (_context.HolyTexts == null)
        //    {
        //        return Problem("Entity set 'ReligionContext.HolyTexts'  is null.");
        //    }
        //    var holyText = await _context.HolyTexts.FindAsync(id);
        //    if (holyText != null)
        //    {
        //        _context.HolyTexts.Remove(holyText);
        //    }
            
        //    await _context.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}

        //private bool HolyTextExists(int id)
        //{
        //  return (_context.HolyTexts?.Any(e => e.Id == id)).GetValueOrDefault();
        //}
    }
}
