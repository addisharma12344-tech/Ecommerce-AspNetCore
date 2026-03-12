using Ecomm_project_112.DataAccess.Repository.IRepository;
using Ecomm_Project_112.Models;
using Ecomm_Project_112.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecomm_Project_112.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin )]
    public class CompanyController : Controller
    {
        private readonly IUnitOfWork _unitofWork;
        public CompanyController(IUnitOfWork unitOfWork)
        {
            _unitofWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        public IActionResult GetAll()
        {
            return Json(new { data = _unitofWork.Company.GetAll() });
        }
        
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var companyInDb = _unitofWork.Company.Get(id);
            if (companyInDb == null)
                return Json(new { success = false, message = "Apko Information  Delete krne ke liye kal aana pdega!! Theek!!!" });
            _unitofWork.Company.Remove(companyInDb);
            _unitofWork.Save();
            return Json(new { success = true, message = "Apka data delete sucessfullyhogya Theeek!!!" });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            Company company = new Company();
            if (id == null) return View(company);    //Create
            //Edit
            company = _unitofWork.Company.Get(id.GetValueOrDefault());
            if (company == null) return NotFound();
            return View(company);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Company company)
        {
            if (company == null) return BadRequest();
            if (!ModelState.IsValid) return View(company);
            if (company.Id == 0)
                _unitofWork.Company.Add(company);
            else
                _unitofWork.Company.Update(company);
            _unitofWork.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}
