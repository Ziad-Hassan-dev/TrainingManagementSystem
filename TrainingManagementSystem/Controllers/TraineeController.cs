using Microsoft.AspNetCore.Mvc;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.Repository;
using TrainingManagementSystem.ViewModel;

namespace TrainingManagementSystem.Controllers
{
    public class TraineeController : Controller
    {
        private readonly ITraineeRepository traineeRepo;
        public TraineeController(ITraineeRepository _traineeRepo)
        {
            traineeRepo = _traineeRepo;
        }
        #region Read
        public IActionResult Index(string? searchName, string? sortOrdered, int pageNumber = 1)
        {
            PagedResult<Trainee> pagedResult = 
                traineeRepo.Filter(searchName, sortOrdered, pageNumber);

            return View(pagedResult);
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View("Create");
        }
        [ValidateAntiForgeryToken]
        [HttpPost,ActionName("Create")]
        public IActionResult ConfirmCreate(TraineeFormViewModel traineeFromRequest)
        {
            if (ModelState.IsValid)
            {
                Trainee trainee = new Trainee();
                trainee.Name = traineeFromRequest.Name.Trim();
                trainee.Email = traineeFromRequest.Email.Trim();
                trainee.Phone = traineeFromRequest.Phone;
                trainee.Address = traineeFromRequest.Address;
                trainee.ImageURL = traineeFromRequest.ImageURL?.Trim() ?? "";
                traineeRepo.Add(trainee);
                traineeRepo.Save();
                TempData["Success"] = "Trainee created successfully";
                return RedirectToAction("Index");
            }

            return View("Create");
        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Trainee? trainee = 
                traineeRepo.GetById(id);

            if (trainee == null)
                return NotFound("Trainee Not Found");

            var vm = new TraineeFormViewModel()
            {
                Id = trainee.Id,
                Name = trainee.Name,
                Email = trainee.Email,
                Phone = trainee.Phone,
                Address = trainee.Address,
                ImageURL = trainee.ImageURL
            };


            return View(vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost,ActionName("Edit")]
        public IActionResult ConfirmEdit(TraineeFormViewModel traineeFromRequest)
        {
            if(ModelState.IsValid)
            {
                Trainee? traineedb =
                    traineeRepo.GetById(traineeFromRequest.Id);
                traineedb.Name = traineeFromRequest.Name.Trim();
                traineedb.Phone = traineeFromRequest.Phone;
                traineedb.Email = traineeFromRequest.Email.Trim();
                traineedb.Address = traineeFromRequest.Address;
                traineedb.ImageURL = traineeFromRequest.ImageURL?.Trim() ?? "";

                traineeRepo.Save();
                TempData["Success"] = "Trainee edited successfully";
                return RedirectToAction("Index");
            }

            return View("Edit", traineeFromRequest);
        }
        #endregion

        #region Delete
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Trainee? trainee = 
                traineeRepo.GetById(id);
            if (trainee == null)
                return NotFound("Trainee Not Found");

            bool hasEnrollments =
                traineeRepo.HasEnrollments(id);
            if (hasEnrollments)
            {
                TempData["Error"] = "Cannot delete: this trainee has enrollments";
                return RedirectToAction("Index");
            }

            traineeRepo.Delete(trainee);
            traineeRepo.Save();
            TempData["Success"] = "Trainee deleted successfully";
            return RedirectToAction("Index");
        } 
        #endregion

    }
}
