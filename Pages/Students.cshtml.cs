using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace isgasoir.Pages
{
    public class StudentsModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;
     private readonly ILogger<StudentsModel> _logger;

        public StudentsModel(IUnitOfWork unitOfWork, ILogger<StudentsModel> logger)
        {
      _unitOfWork = unitOfWork;
  _logger = logger;
        }

        public List<Studant> Students { get; set; } = new();

        public async Task OnGetAsync()
    {
      try
            {
    Students = await _unitOfWork.studantRepository.GetAllAsync();
    }
            catch (Exception ex)
            {
     _logger.LogError(ex, "Error loading students");
            Students = new List<Studant>();
            }
        }

        public async Task<IActionResult> OnPostCreateAsync(string firstName, string lastName, string email)
        {
    try
      {
      if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
       {
 TempData["ErrorMessage"] = "First name and last name are required.";
         return RedirectToPage();
         }

          var student = new Studant
       {
   Prenom = firstName,
             Nom = lastName,
             Email = email
       };

     await _unitOfWork.studantRepository.AddAsync(student);
       await _unitOfWork.SaveAsync();

   TempData["SuccessMessage"] = $"Student '{firstName} {lastName}' created successfully!";
          _logger.LogInformation("Created student: {FirstName} {LastName}", firstName, lastName);
            }
  catch (Exception ex)
  {
 _logger.LogError(ex, "Error creating student");
           TempData["ErrorMessage"] = "Failed to create student. Please try again.";
       }

    return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(long id)
        {
            try
     {
           var student = await _unitOfWork.studantRepository.GetByIdAsync(id);
       if (student == null)
              {
        TempData["ErrorMessage"] = "Student not found.";
          return RedirectToPage();
            }

       _unitOfWork.studantRepository.remove(student);
    await _unitOfWork.SaveAsync();

       TempData["SuccessMessage"] = $"Student '{student.Prenom} {student.Nom}' deleted successfully!";
       _logger.LogInformation("Deleted student: {Id}", id);
            }
     catch (Exception ex)
            {
      _logger.LogError(ex, "Error deleting student");
    TempData["ErrorMessage"] = "Failed to delete student. Please try again.";
            }

        return RedirectToPage();
        }
    }
}
