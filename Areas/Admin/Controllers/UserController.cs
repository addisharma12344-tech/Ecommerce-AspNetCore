using Ecomm_project_112.DataAccess.Data;
using Ecomm_project_112.DataAccess.Repository.IRepository;
using Ecomm_Project_112.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecomm_Project_112.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class UserController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;
        public UserController(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _context = context;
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
            var userList = _context.ApplicationUsers.ToList();    //aspnetusers
            var roleList = _context.Roles.ToList();             //aspnetroles
            var userRole = _context.UserRoles.ToList();        //aspnetusrroles
            foreach (var user in userList)
            {
                var roleId = userRole.FirstOrDefault(u => u.UserId == user.Id).RoleId;
                user.role = roleList.FirstOrDefault(r => r.Id == roleId).Name;
                if (user.Company == null)
                {
                    user.Company = new Models.Company()
                    {
                        Name = ""
                    };
                }
                if (user.CompanyId != null)
                {
                    user.Company = new Models.Company()
                    {
                        Name = _unitOfWork.Company.Get(Convert.ToInt32(user.CompanyId)).Name
                    };
                }
            }
            //Remove admin role user
            var adminUser = userList.FirstOrDefault(v => v.role == SD.Role_Admin);
            if (adminUser != null) userList.Remove(adminUser);
            //***
            return Json(new { data = userList });
        }
        [HttpPost]
        public IActionResult LockUnlock([FromBody] string id)
        {
            bool isLocked = false;
            var userInDb = _context.ApplicationUsers.FirstOrDefault(u => u.Id == id);
            if (userInDb == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Something went wrong while lock and unlock user!!!"
                });
            }
            if (userInDb != null && userInDb.LockoutEnd > DateTime.Now)
            {
                userInDb.LockoutEnd = DateTime.Now;
                isLocked = false;
            }
            else
            {
                userInDb.LockoutEnd = DateTime.Now.AddYears(100);
                isLocked = true; 
            }
            _context.SaveChanges();
            return Json(new{ success = true, message = isLocked == true ?
                   "User succesfully locked" : "User successfully Unlocked"
            });
        }
        #endregion
    }
}
