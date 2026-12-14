using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.Repository;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Controllers
{
    public class CourseResultController : Controller
    {
        private readonly ICourseResultRepository resultRepo;
        private readonly ICourseEnrollmentRepository enrollmentRepo;
        public CourseResultController(ICourseResultRepository _resultRepo, ICourseEnrollmentRepository _enrollmentRepo)
        {
            resultRepo = _resultRepo;
            enrollmentRepo = _enrollmentRepo;
        }
        #region Read
        public IActionResult Index(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            PagedResult<CourseResult> pagedResult =
                resultRepo.Filter(searchName, sortOrdered, pageNumber);

            return View(pagedResult);
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            var enrollment = resultRepo.GetEnrollmentsForDropdown();

            var vm = new CourseResultFormViewModel()
            {
                Enrollments = new SelectList(enrollment, "Id", "Text")
            };
            return View("Create", vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost, ActionName("Create")]
        public IActionResult ConfirmCreate(CourseResultFormViewModel resultFromRequest)
        {
            bool validEnrollment =
                enrollmentRepo.HasValidEnrollment(resultFromRequest);
            bool resultExists =
                resultRepo.Exists(resultFromRequest.EnrollmentId);
            if (!validEnrollment)
                ModelState.AddModelError("EnrollmentId", "Please select a valid enrollment (not cancelled)");
            else if (resultExists)
                ModelState.AddModelError("EnrollmentId", "This enrollment already has a result");

            if (ModelState.IsValid)
            {
                CourseResult courseResult = new CourseResult();
                courseResult.EnrollmentId = resultFromRequest.EnrollmentId;
                courseResult.Degree = resultFromRequest.Degree;
                courseResult.ResultDate = resultFromRequest.ResultDate;
                resultRepo.Add(courseResult);
                resultRepo.Save();
                TempData["Success"] = "CourseResult created successfully";
                return RedirectToAction("Index");
            }
            var enrollments = resultRepo.GetEnrollmentsForDropdown();
            resultFromRequest.Enrollments = new SelectList(enrollments, "Id", "Text");
            return View("Create", resultFromRequest);
        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            CourseResult? courseResult = 
                resultRepo.GetById(id);
            if (courseResult == null)
                return NotFound("CourseResult Not Found");

            var enrollments = resultRepo.GetEnrollmentsForDropdown();
            var vm = new CourseResultFormViewModel()
            {
                EnrollmentId = courseResult.EnrollmentId,
                Degree = courseResult.Degree,
                ResultDate = courseResult.ResultDate,
                Enrollments = new SelectList(enrollments, "Id", "Text")
            };
            return View(vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost, ActionName("Edit")]
        public IActionResult ConfirmEdit(CourseResultFormViewModel resultFromRequest)
        {
            bool validEnrollment =
                enrollmentRepo.HasValidEnrollment(resultFromRequest);

            if (!validEnrollment)
                ModelState.AddModelError("EnrollmentId", "Please select a valid enrollment (not cancelled)");
            if (ModelState.IsValid)
            {
                CourseResult? courseResult =
                    resultRepo.GetById(resultFromRequest.EnrollmentId);

                courseResult.Degree = resultFromRequest.Degree;
                courseResult.ResultDate = resultFromRequest.ResultDate;
                resultRepo.Save();
                TempData["Success"] = "CourseResult edited successfully";
                return RedirectToAction("Index");
            }
            var enrollments = resultRepo.GetEnrollmentsForDropdown();
            resultFromRequest.Enrollments = new SelectList(enrollments, "Id", "Text");
            return View("Edit", resultFromRequest);
        }

        #endregion

        #region Delete
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            CourseResult courseResult =
                resultRepo.GetById(id);
            if (courseResult == null)
                return NotFound("Course Result Not Found");

            resultRepo.Delete(courseResult);
            resultRepo.Save();
            TempData["Success"] = "CourseResult deleted successfully";
            return RedirectToAction("Index");
        } 
        #endregion
    }
}
