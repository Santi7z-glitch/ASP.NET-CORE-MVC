using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class ServicosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServicosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var listaServicos2 = await _context.Servicos.ToListAsync();
            var listaServicos = await _context.Servicos.OrderBy(s => s.Nome).ToListAsync();
            return View(listaServicos);
        }

        // public IActionResult Index()
        // {
        //     return View();
        // }


        // GET: /Servicos/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: /Servicos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Servico servico)
        {
            if (ModelState.IsValid)
            {
                _context.Add(servico);


                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servico);
        }


        // GET: /Servicos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var servico = await _context.Servicos.FindAsync(id);
            if (servico == null) return NotFound();
            return View(servico);
        }

        // POST: /Servicos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Servico servico)
        {
            if (id != servico.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(servico);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servico);
        }



        // GET: /Servicos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var servico = await _context.Servicos.FirstOrDefaultAsync(m => m.Id == id);
            if (servico == null) return NotFound();
            return View(servico);
        }
        // POST: /Servicos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servico = await _context.Servicos.FindAsync(id);
            if (servico != null)
            {
                _context.Servicos.Remove(servico);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
