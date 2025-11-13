using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Politician_MS.Models;
using Politician_MS.Repositories;
using Politician_MS.ViewModel;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace Politician_MS.Controllers
{
    [Authorize]
    public class PoliticianController : Controller
    {
        private readonly IPoliticianRepository _politicianRepository;
        private readonly ILogger<PoliticianController> _logger;

        
        public PoliticianController(IPoliticianRepository politicianRepository, ILogger<PoliticianController> logger)
        {
            _politicianRepository = politicianRepository;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var politicians = await _politicianRepository.GetAllAsync();
            return View(politicians);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var designations = await _politicianRepository.GetAllDesignations();
            ViewBag.Designations = new SelectList(designations, "DesignationId", "Title");

            // 👇 Add Honorifics dropdown values here
            ViewBag.Honorifics = new List<string>
            {
                "Mr.",
                "Mrs.",
                "Ms.",
                "Dr.",
                "Prof.",
                "Shri",
                "Smt."
            };

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(PoliticianViewModel model)
        {
            // Repopulate dropdowns if validation fails
            var designations = await _politicianRepository.GetAllDesignations();
            ViewBag.Designations = new SelectList(designations, "DesignationId", "Title", model?.DesignationId);

            ViewBag.Honorifics = new List<string>
            {
                "Mr.",
                "Mrs.",
                "Ms.",
                "Dr.",
                "Prof.",
                "Shri",
                "Smt."
            };

            if (!ModelState.IsValid)
                return View(model);

            await _politicianRepository.AddAsync(model);
            return RedirectToAction("Index", "Politician");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var designations = await _politicianRepository.GetAllDesignations();
            ViewBag.Departments = new SelectList(designations, "DesignationId", "Title");

            // 👇 You can also add this if you want the dropdown to appear on Edit page
            ViewBag.Honorifics = new List<string>
            {
                "Mr.",
                "Mrs.",
                "Ms.",
                "Dr.",
                "Prof.",
                "Shri",
                "Smt."
            };

            var politician = await _politicianRepository.GetByIdAsync(id);
            return View(politician);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(PoliticianViewModel politician)
        {
            if (!ModelState.IsValid)
            {
                return View(politician);
            }

            await _politicianRepository.UpdateAsync(politician);
            return RedirectToAction("Index", "Politician");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            await _politicianRepository.DeleteAsync(id);
            return RedirectToAction("Index", "Politician");
        }
    }
}
