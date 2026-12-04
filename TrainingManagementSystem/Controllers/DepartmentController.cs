using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.Repository;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository deptRepo;
        public DepartmentController(IDepartmentRepository _deptRepo)
        {
            deptRepo = _deptRepo;
        }

        #region Read
        public IActionResult Index(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            PagedResult<Department> pagedResult =
                deptRepo.Filter(searchName, sortOrdered, pageNumber);

            return View("Index", pagedResult);
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View("Create");
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult SaveDept(DepartmentFormViewModel deptFromRequest)
        {
            if (ModelState.IsValid)
            {
                Department dept = new Department();
                dept.Name = deptFromRequest.Name.Trim();
                dept.Description = deptFromRequest.Description.Trim();
                deptRepo.Add(dept);
                deptRepo.Save();
                TempData["Success"] = "Department created successfully";
                return RedirectToAction("Index");
            }
            else
            {
                return View("Create", deptFromRequest);
            }
        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Department? deptModel = deptRepo.GetById(id);
            if (deptModel == null) return NotFound("Department Not Found");

            var vm = new DepartmentFormViewModel()
            {
                Id = deptModel.Id,
                Name = deptModel.Name,
                Description = deptModel.Description
            };

            return View(vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult SaveEdit(DepartmentFormViewModel deptFromRequest, int id)
        {
            if (ModelState.IsValid)
            {
                Department? deptFromDB = deptRepo.GetById(id);

                if (deptFromDB == null)
                    return NotFound("Department Not Found");

                deptFromDB.Name = deptFromRequest.Name.Trim();
                deptFromDB.Description = deptFromRequest.Description.Trim();
                deptRepo.Save();
                TempData["Success"] = "Department edited successfully";
                return RedirectToAction("Index");
            }
            return View("Edit", deptFromRequest);
        }
        #endregion

        #region Delete
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Department? deptModel =
                deptRepo.GetById(id);
            if (deptModel != null)
            {
                return View("Delete", deptModel);
            }
            return NotFound("Department Not Found");
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult ConfirmDelete(int id)
        {
            Department? deptFromDB =
                deptRepo.GetById(id);
            if (deptFromDB == null)
                return NotFound("Department Not Found");

            bool hasInstructor = deptRepo.HasInstructors(id);
            bool hasCourse = deptRepo.HasCourses(id);
            if(hasInstructor || hasCourse)
            {
                TempData["Error"] = "Cannot delete: this department has instructors or courses";
                return RedirectToAction("Index");
            }

            deptRepo.Delete(deptFromDB);
            deptRepo.Save();
            TempData["Success"] = "Department deleted successfully";
            return RedirectToAction("Index");
        } 
        #endregion
    }
}
