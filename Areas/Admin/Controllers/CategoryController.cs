using Ecomm_project_112.DataAccess.Repository;
using Ecomm_project_112.DataAccess.Repository.IRepository;
using Ecomm_Project_112.Models;
using Ecomm_Project_112.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecomm_Project_112.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =SD.Role_Admin+","+ SD.Role_Employee)]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitofWork;
        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitofWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            var CategoryList = _unitofWork.Category.GetAll();
            return Json(new { data = CategoryList });
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var categoryInDb = _unitofWork.Category.Get(id);
            if (categoryInDb== null)
                return Json(new {success=false,
                    message="Apko Information  Delete krne ke liye kal aana pdega!! Theek!!!"});
            _unitofWork.Category.Remove(categoryInDb);
            _unitofWork.Save();
            return Json(new { success = true, message = "Apka data delete sucessfullyhogya Theeek!!!" });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            Category category=new Category();
            if (id==null) return View(category);    //Create
            //Edit
            category = _unitofWork.Category.Get(id.GetValueOrDefault());
            if (category == null) return NotFound();
            return View(category);
        }
        [HttpPost]
        public IActionResult Upsert(Category category)
        {
            if (category == null) return BadRequest();
            if (!ModelState.IsValid) return View(category);
            var duplicatename= _unitofWork.Category.FirstOrDefault(n=>n.Name==category.Name && n.Id!=category.Id);
            if (duplicatename!=null )    
                {
                    ModelState.AddModelError("Name", "Y Nahi chalega");
                    return View(category);
                }
            
            if (category.Id == 0)
                _unitofWork.Category.Add(category);
            else
                _unitofWork.Category.Update(category);
            _unitofWork.Save();
            return RedirectToAction(nameof(Index));
        }

        }
    }


