using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.Repository;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Controllers
{
    public class CourseEnrollmentController : Controller
    {
        private readonly ICourseEnrollmentRepository enrollmentRepo;
        private readonly ICourseRepository crsRepo;
        private readonly ITraineeRepository traineeRepo;
        private readonly ICourseResultRepository resultRepo;
        public CourseEnrollmentController(ICourseEnrollmentRepository _enrollmentRepo, ICourseRepository _crsRepo, ITraineeRepository _traineeRepo, ICourseResultRepository _resultRepo)
        {
            enrollmentRepo = _enrollmentRepo;
            crsRepo = _crsRepo;
            traineeRepo = _traineeRepo;
            resultRepo = _resultRepo;
        }
        #region Read
        public IActionResult Index(string? searchName, string sortOrdered, int pageNumber = 1)
        {
            PagedResult<CourseEnrollment> pagedResult =
                enrollmentRepo.Filter(searchName, sortOrdered, pageNumber);
            return View(pagedResult);
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            var vm = new CourseEnrollmentFormViewModel()
            {
                Course = new SelectList(crsRepo.GetAll(), "Id", "Name"),
                Trainee = new SelectList(traineeRepo.GetAll(), "Id", "Name")
            };

            return View(vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost, ActionName("Create")]
        public IActionResult ConfirmCreate(CourseEnrollmentFormViewModel enrollmentFromRequest)
        {
            bool existsTrainee =
                traineeRepo.Exists(enrollmentFromRequest.TraineeId);
            bool existsCourse =
                crsRepo.Exists(enrollmentFromRequest.CourseId);
            bool alreadyEnrolled = 
                enrollmentRepo.IsAlreadyEnrolled(enrollmentFromRequest);

            if (!existsCourse)
                ModelState.AddModelError("CourseId", "Please select a valid Course");
            if (!existsTrainee)
                ModelState.AddModelError("TraineeId", "Please select a valid Trainee");
            if (alreadyEnrolled)
                ModelState.AddModelError("", "This trainee is already enrolled in this course");

            if (ModelState.IsValid) 
            {
                CourseEnrollment enrollment = new CourseEnrollment();
                enrollment.EnrollmentDate = enrollmentFromRequest.EnrollmentDate;
                enrollment.Status = enrollmentFromRequest.Status;
                enrollment.CourseId = enrollmentFromRequest.CourseId;
                enrollment.TraineeId = enrollmentFromRequest.TraineeId;
                enrollmentRepo.Add(enrollment);
                enrollmentRepo.Save();
                TempData["Success"] = "CourseEnrollment created successfully";
                return RedirectToAction("Index");                
            }
            enrollmentFromRequest.Course = new SelectList(crsRepo.GetAll(), "Id", "Name");
            enrollmentFromRequest.Trainee = new SelectList(traineeRepo.GetAll(), "Id", "Name");
            return View("Create", enrollmentFromRequest);
        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            CourseEnrollment? courseEnrollment = enrollmentRepo.GetById(id);
            if (courseEnrollment == null)
                return NotFound("CourseEnrollments Not Found");

            var vm = new CourseEnrollmentFormViewModel()
            {
                Id = courseEnrollment.Id,
                EnrollmentDate = courseEnrollment.EnrollmentDate,
                Status = courseEnrollment.Status,
                TraineeId = courseEnrollment.TraineeId,
                CourseId = courseEnrollment.CourseId,
                Course = new SelectList(crsRepo.GetAll(), "Id", "Name"),
                Trainee = new SelectList(traineeRepo.GetAll(), "Id", "Name")
            };

            return View(vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost, ActionName("Edit")]
        public IActionResult ConfirmEdit(CourseEnrollmentFormViewModel enrollmentFromRequest)
        {

            bool existsTrainee =
                traineeRepo.Exists(enrollmentFromRequest.TraineeId);
            bool existsCourse =
                crsRepo.Exists(enrollmentFromRequest.CourseId);
            bool alreadyEnrolled =
                enrollmentRepo.IsAlreadyEnrolled(enrollmentFromRequest);

            if (!existsCourse)
                ModelState.AddModelError("CourseId", "Please select a valid Course");
            if (!existsTrainee)
                ModelState.AddModelError("TraineeId", "Please select a valid Trainee");
            if (alreadyEnrolled)
                ModelState.AddModelError("", "This trainee is already enrolled in this course");

            if (ModelState.IsValid)
            {
                CourseEnrollment? enrollment =
                    enrollmentRepo.GetById(enrollmentFromRequest.Id);

                enrollment.EnrollmentDate = enrollmentFromRequest.EnrollmentDate;
                enrollment.Status = enrollmentFromRequest.Status;
                enrollment.CourseId = enrollmentFromRequest.CourseId;
                enrollment.TraineeId = enrollmentFromRequest.TraineeId;
                enrollmentRepo.Save();
                TempData["Success"] = "CourseEnrollment edited successfully";
                return RedirectToAction("Index");
            }

            enrollmentFromRequest.Course = new SelectList(crsRepo.GetAll(), "Id", "Name");
            enrollmentFromRequest.Trainee = new SelectList(traineeRepo.GetAll(), "Id", "Name");
            return View("Edit", enrollmentFromRequest);
        }
        #endregion

        #region Delete
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            CourseEnrollment? enrollment =
                enrollmentRepo.GetById(id);
            if (enrollment == null)
                return NotFound("CourseEnrollment Not Found");

            bool hasResult =
                resultRepo.ExistsByEnrollmentId(id);
            if (hasResult)
            {
                TempData["Error"] = "Cannot delete: this enrollment has a result. Delete the result first";
                return RedirectToAction("Index");
            }


            enrollmentRepo.Delete(enrollment);
            enrollmentRepo.Save();
            TempData["Success"] = "CourseEnrollment deleted successfully";
            return RedirectToAction("Index");
        } 
        #endregion
    }
}
