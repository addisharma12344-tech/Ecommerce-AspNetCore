using Dapper;
using Ecomm_project_112.DataAccess.Repository.IRepository;
using Ecomm_Project_112.Models;
using Ecomm_Project_112.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecomm_Project_112.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
    public class CoverTypeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public CoverTypeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _unitOfWork.SP_CALL.List<CoverType>(SD.SP_GetCoverTypes) });
            // return Json(new { data = _unitOfWork.CoverType.GetAll() });
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("id", id);
            var coverTypeInDb = _unitOfWork.SP_CALL.OneRecord<CoverType>(SD.SP_GetCoverType, dynamicParameters);
            //var coverTypeInDb = _unitOfWork.CoverType.Get(id);
            if (coverTypeInDb == null)
                return Json(new { success = false, message = "Unable to delete information!" });
            _unitOfWork.SP_CALL.Execute(SD.SP_DeleteCoverType, dynamicParameters);
           // _unitOfWork.CoverType.Remove(coverTypeInDb);
            //_unitOfWork.Save();
            return Json(new { success = true, message = "Data Deleted Sucessfully!!" });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            CoverType coverType = new CoverType();
            if (id == null) return View(coverType);    //Create
                                                       //Edit
                                                       // coverType=_unitOfWork.CoverType.Get(id.GetValueOrDefault());
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("id", id.GetValueOrDefault());
            coverType = _unitOfWork.SP_CALL.OneRecord<CoverType>(SD.SP_GetCoverType);
            if (coverType == null) return NotFound();
            return View(coverType);
        }
        [HttpPost]
        public IActionResult Upsert(CoverType coverType)
        {
            if (coverType == null) return BadRequest();
            if (!ModelState.IsValid) return View(coverType);
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("name", coverType.Name);
            if (coverType.Id == 0)
                //  _unitOfWork.CoverType.Add(coverType);
                _unitOfWork.SP_CALL.Execute(SD.SP_CreateCoverType, dynamicParameters);
            else
            {
                dynamicParameters.Add("id", coverType.Id);
                _unitOfWork.SP_CALL.Execute(SD.SP_UpdateCoverType, dynamicParameters);
            }
            // _unitOfWork.CoverType.Update(coverType);
            //_unitOfWork.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}
    
