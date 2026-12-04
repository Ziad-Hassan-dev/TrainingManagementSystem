using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.Repository;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Controllers
{
    public class InstructorController : Controller
    {
        private readonly IInstructorRepository insRepo;
        private readonly IDepartmentRepository deptRepo;
        private readonly ICourseRepository crsRepo;
        public InstructorController(IInstructorRepository _insRepo, IDepartmentRepository _deptRepo,ICourseRepository _crsRepo)
        {
            insRepo = _insRepo;
            deptRepo=_deptRepo;
            crsRepo = _crsRepo;
        }
        #region Read
        public IActionResult Index(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            PagedResult<Instructor> pagedResult =
                insRepo.Filter(searchName, sortOrdered, pageNumber);

            return View(pagedResult);
        } 
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            var vm = new InstructorFormViewModel()
            {
                Departments = new SelectList(deptRepo.GetAll(), "Id", "Name")
            };
            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost, ActionName("Create")]
        public IActionResult ConfirmCreate(InstructorFormViewModel insFromRequest)
        {
            if (ModelState.IsValid)
            {
                bool exists =
                    deptRepo.Exists(insFromRequest.DeptId);

                if (exists)
                {
                    Instructor insdb = new Instructor();

                    insdb.Name = insFromRequest.Name;
                    insdb.Email = insFromRequest.Email;
                    insdb.Address = insFromRequest.Address;
                    insdb.DeptId = insFromRequest.DeptId;
                    insdb.Phone = insFromRequest.Phone;
                    insdb.ImageURL = insFromRequest.ImageURL?.Trim() ?? "";
                    insRepo.Add(insdb);
                    insRepo.Save();
                    TempData["Success"] = "Instructor created successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("DeptId", "Please select a valid department");
                }
            }

            insFromRequest.Departments =
                new SelectList(deptRepo.GetAll(), "Id", "Name");
            return View("Create", insFromRequest);
        }

        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Instructor? insModel = insRepo.GetById(id);
            
            if (insModel != null)
            {
                var vm = new InstructorFormViewModel()
                {
                    Id = insModel.Id,
                    Name = insModel.Name,
                    Address = insModel.Address,
                    Email = insModel.Email,
                    Phone = insModel.Phone,
                    ImageURL = insModel.ImageURL,
                    DeptId = insModel.DeptId,
                    Departments = new SelectList(deptRepo.GetAll(), "Id", "Name")
                };
                return View(vm);
            }

            return NotFound();
        }
        [ValidateAntiForgeryToken]
        [HttpPost,ActionName("Edit")]
        public IActionResult ConfirmEdit(InstructorFormViewModel insFromRequest)
        {
            if (ModelState.IsValid)
            {
                bool exists =
                    deptRepo.Exists(insFromRequest.DeptId);
                
                if (exists)
                {
                    Instructor? insdb =
                    insRepo.GetById(insFromRequest.Id);

                    insdb.Name = insFromRequest.Name;
                    insdb.Address = insFromRequest.Address;
                    insdb.Phone = insFromRequest.Phone;
                    insdb.Email = insFromRequest.Email;
                    insdb.ImageURL = insFromRequest.ImageURL?.Trim() ?? "";
                    insdb.DeptId = insFromRequest.DeptId;
                    insRepo.Save();
                    TempData["Success"] = "Instructor edited successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("DeptId", "Please select a valid department");
                }
            }

            insFromRequest.Departments =
                new SelectList(deptRepo.GetAll(), "Id", "Name");
            return View("Edit", insFromRequest);
        }

        #endregion

        #region Delete
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Instructor? insdb =
                insRepo.GetById(id);
            if (insdb == null)
                return NotFound("Instructor Not Found");

            bool teachCourses =
                crsRepo.Exists(id);
            if(teachCourses)
            {
                TempData["Error"] = "Cannot delete: this instructor teaches courses";
                return RedirectToAction("Index");
            }

            insRepo.Delete(insdb);
            insRepo.Save();
            TempData["Success"] = "Instructor deleted successfully";
            return RedirectToAction("Index");
        }


        #endregion
    }
}
