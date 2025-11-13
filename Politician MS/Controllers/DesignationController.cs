using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Politician_MS.Models;
using Politician_MS.Repositories;
using Politician_MS.ViewModel;

namespace Politician_MS.Controllers
{
    [Authorize]
    public class DesignationController : Controller
    {
        private readonly IDesignationRepository _designationRepository;

        public DesignationController(IDesignationRepository designationRepository)
        {
            _designationRepository = designationRepository;
        }
        public async Task<IActionResult> Index()
        {
            //Fetch the data from database
            var departments = await _designationRepository.GetAllAsync();
            return View(departments);

        }

        [HttpGet]
        public IActionResult Add()
        {


            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(DesignationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);//return to the form with validation errors
            }

            //Insert data to DB

            await _designationRepository.AddAsync(model);
            //redirect to all the designation page
            return RedirectToAction("Index", "Designation");
        }

        //GET: /Department/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            //Delete the data from database
            await _designationRepository.DeleteAsync(id);

            // Redirect to List all department page
            return RedirectToAction("Index", "Designation");
        }
    }
}
