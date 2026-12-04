using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.Repository;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseRepository crsRepo;
        private readonly IInstructorRepository insRepo;
        private readonly IDepartmentRepository deptRepo;
        private readonly ICourseEnrollmentRepository enrollmentRepo;
        public CourseController(ICourseRepository _crsRepo, IInstructorRepository _insRepo, IDepartmentRepository _deptRepo,ICourseEnrollmentRepository _enrollmentRepo)
        {
            crsRepo = _crsRepo;
            insRepo = _insRepo;
            deptRepo = _deptRepo;
            enrollmentRepo = _enrollmentRepo;
        }

        #region Read
        public IActionResult Index(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            PagedResult<Course> pagedResult =
                crsRepo.Filter(searchName, sortOrdered, pageNumber);

            return View(pagedResult);
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            var vm = new CourseFormViewModel()
            {
                Instructors = new SelectList(insRepo.GetAll(), "Id", "Name"),
                Departments = new SelectList(deptRepo.GetAll(), "Id", "Name")
            };
            return View(vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost, ActionName("Create")]
        public IActionResult ConfirmCreate(CourseFormViewModel crsFromRequest)
        {
            bool existsDept =
                    deptRepo.Exists(crsFromRequest.DeptId);
            bool existsIns =
                insRepo.Exists(crsFromRequest.InsId);
            if (!existsDept)
                ModelState.AddModelError("DeptId", "Please select a valid department");
            if (!existsIns)
                ModelState.AddModelError("InsId", "Please select a valid instructor");
            if (ModelState.IsValid)
            {
                Course newCourse = new Course()
                {
                    Id = crsFromRequest.Id,
                    Name = crsFromRequest.Name.Trim(),
                    Description = crsFromRequest.Description.Trim(),
                    Degree = crsFromRequest.Degree,
                    MinDegree = crsFromRequest.MinDegree,
                    Hours = crsFromRequest.Hours,
                    DeptId = crsFromRequest.DeptId,
                    InsId = crsFromRequest.InsId,
                };
                crsRepo.Add(newCourse);
                crsRepo.Save();
                TempData["Success"] = "Course created successfully";
                return RedirectToAction("Index");
            }

            crsFromRequest.Departments = new SelectList(deptRepo.GetAll(), "Id", "Name");
            crsFromRequest.Instructors = new SelectList(insRepo.GetAll(), "Id", "Name");
            return View("Create", crsFromRequest);
        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Course? crsModel =
                crsRepo.GetById(id);
            if (crsModel == null)
                return NotFound("Course Not Found");

            var vm = new CourseFormViewModel()
            {
                Id = crsModel.Id,
                Name = crsModel.Name,
                Description = crsModel.Description,
                Degree = crsModel.Degree,
                MinDegree = crsModel.MinDegree,
                Hours = crsModel.Hours,
                DeptId = crsModel.DeptId,
                InsId = crsModel.InsId,
                Departments = new SelectList(deptRepo.GetAll(), "Id", "Name"),
                Instructors = new SelectList(insRepo.GetAll(), "Id", "Name")
            };

            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost, ActionName("Edit")]
        public IActionResult ConfirmEdit(CourseFormViewModel crsFromRequest)
        {
            bool existsDept =
                deptRepo.Exists(crsFromRequest.Id);
            bool existsIns =
                insRepo.Exists(crsFromRequest.Id);
            if (!existsDept)
                ModelState.AddModelError("DeptId", "Please select a valid department");
            if (!existsIns)
                ModelState.AddModelError("InsId", "Please select a valid instructor");

            if (ModelState.IsValid)
            {
                Course? crsdb =
                    crsRepo.GetById(crsFromRequest.Id);

                crsdb.Name = crsFromRequest.Name.Trim();
                crsdb.Description = crsFromRequest.Description.Trim();
                crsdb.Degree = crsFromRequest.Degree;
                crsdb.MinDegree = crsFromRequest.MinDegree;
                crsdb.Hours = crsFromRequest.Hours;
                crsdb.DeptId = crsFromRequest.DeptId;
                crsdb.InsId = crsFromRequest.InsId;
                crsRepo.Save();
                TempData["Success"] = "Course edited successfully";
                return RedirectToAction("Index");
            }

            crsFromRequest.Departments = new SelectList(deptRepo.GetAll(), "Id", "Name");
            crsFromRequest.Instructors = new SelectList(insRepo.GetAll(), "Id", "Name");
            return View("Edit", crsFromRequest);
        }
        #endregion

        #region Delete
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Course? crs = crsRepo.GetById(id);
            if (crs == null)
                return NotFound("Course Not Found");

            bool hasEnrollments =
                enrollmentRepo.HasEnrollments(id);
            if (hasEnrollments)
            {
                TempData["Error"] = "Cannot delete: this course has enrollments";
                return RedirectToAction("Index");
            }

            crsRepo.Delete(crs);
            crsRepo.Save();
            TempData["Success"] = "Course deleted successfully";
            return RedirectToAction("Index");
        } 
        #endregion
    }
}
