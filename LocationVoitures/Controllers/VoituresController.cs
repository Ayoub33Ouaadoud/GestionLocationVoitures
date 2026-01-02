using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestLocationVoiture.Models;
using LocationVoitures.Data;
// AJOUTEZ CETTE LIGNE
using Microsoft.AspNetCore.Authorization;

namespace LocationVoitures.Controllers
{
    // AJOUTEZ CET ATTRIBUT : Seuls les utilisateurs connectés peuvent accéder aux actions par défaut
    [Authorize]
    public class VoituresController : Controller
    {
        private readonly LocationVoituresContext _context;

        public VoituresController(LocationVoituresContext context)
        {
            _context = context;
        }

        // GET: Voitures
        // AJOUTEZ CECI : Permet aux visiteurs non-connectés de voir la liste
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Voiture.ToListAsync());
        }

        // GET: Voitures/Details/5
        // AJOUTEZ CECI : Permet aux visiteurs de voir les détails techniques d'une voiture
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var voiture = await _context.Voiture
                .FirstOrDefaultAsync(m => m.IdVoiture == id);
            if (voiture == null)
            {
                return NotFound();
            }

            return View(voiture);
        }

        // --- À partir d'ici, tout est protégé par [Authorize] au niveau de la classe ---

        // GET: Voitures/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdVoiture,Marque,Modele,Immatriculation,Disponible,PrixParJour")] Voiture voiture)
        {
            if (ModelState.IsValid)
            {
                _context.Add(voiture);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(voiture);
        }

        // GET: Voitures/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var voiture = await _context.Voiture.FindAsync(id);
            if (voiture == null)
            {
                return NotFound();
            }
            return View(voiture);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdVoiture,Marque,Modele,Immatriculation,Disponible,PrixParJour")] Voiture voiture)
        {
            if (id != voiture.IdVoiture)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(voiture);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VoitureExists(voiture.IdVoiture))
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
            return View(voiture);
        }

        // GET: Voitures/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var voiture = await _context.Voiture
                .FirstOrDefaultAsync(m => m.IdVoiture == id);
            if (voiture == null)
            {
                return NotFound();
            }

            return View(voiture);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var voiture = await _context.Voiture.FindAsync(id);
            if (voiture != null)
            {
                _context.Voiture.Remove(voiture);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VoitureExists(int id)
        {
            return _context.Voiture.Any(e => e.IdVoiture == id);
        }
    }
}