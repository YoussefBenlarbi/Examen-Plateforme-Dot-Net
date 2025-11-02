using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace isgasoir.Pages
{
    public class ProgramDetailsModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ProgramDetailsModel> _logger;

        public ProgramDetailsModel(IUnitOfWork unitOfWork, ILogger<ProgramDetailsModel> logger)
        {
            _unitOfWork = unitOfWork;
     _logger = logger;
        }

        public Filiere? Program { get; set; }
     public List<Semestre> Semesters { get; set; } = new();
        public int TotalModules { get; set; }
        public int TotalChapters { get; set; }
        public double TotalHours { get; set; }

        public async Task<IActionResult> OnGetAsync(long id)
        {
       try
        {
            // Load the program
       Program = await _unitOfWork.FiliereRepository.GetByIdAsync(id);
      
   if (Program == null)
            {
           return NotFound();
    }

        // Load all semesters
   var allSemesters = await _unitOfWork.semestreRepository.GetAllAsync();
        
        // Filter semesters that belong to this program (comparing by filiere reference or ID)
 Semesters = allSemesters
    .Where(s => s.Filiere != null && s.Filiere.Id == id)
      .ToList();

        // Load modules and chapters for each semester
         foreach (var semester in Semesters)
   {
              var modules = _unitOfWork.moduleRepository
              .findByCretiria(m => m.Sem != null && m.Sem.Id == semester.Id)
   .ToList();

    foreach (var module in modules)
  {
      var chapters = _unitOfWork.chapitreRepository
     .findByCretiria(c => c.Module != null && c.Module.Id == module.Id)
            .ToList();
            
           module.Chapitres = chapters;
        TotalChapters += chapters.Count;
   TotalHours += chapters.Sum(c => c.Duree);
         }

              semester.Modules = modules;
             TotalModules += modules.Count;
     }

        return Page();
    }
          catch (Exception ex)
    {
    _logger.LogError(ex, "Error loading program details for ID: {Id}", id);
       return NotFound();
 }
        }
    }
}
