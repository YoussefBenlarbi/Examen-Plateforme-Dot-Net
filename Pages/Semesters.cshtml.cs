using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace isgasoir.Pages;

public class SemestersModel : PageModel
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SemestersModel> _logger;

    public SemestersModel(IUnitOfWork unitOfWork, ILogger<SemestersModel> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public List<SemestreWithModules> Semesters { get; set; } = new();

    public async Task OnGetAsync()
    {
     await LoadSemestersAsync();
    }

    private async Task LoadSemestersAsync()
    {
        try
        {
var semesters = await _unitOfWork.SemestreRepository.GetAllAsync();
      
      Semesters = new List<SemestreWithModules>();
   
        foreach (var sem in semesters)
            {
 // Use repository instead of direct context access
   var modules = _unitOfWork.moduleRepository
         .findByCretiria(m => m.Sem != null && m.Sem.Id == sem.Id)
               .ToList();
          
     var modulesWithChapters = new List<ModuleWithChapters>();
      
         foreach (var mod in modules)
    {
        var chapters = _unitOfWork.chapitreRepository
            .findByCretiria(c => c.Module != null && c.Module.Id == mod.Id)
  .ToList();
             
           modulesWithChapters.Add(new ModuleWithChapters
        {
  Module = mod,
   Chapters = chapters
         });
           }
     
        Semesters.Add(new SemestreWithModules
           {
             Semester = sem,
       Modules = modulesWithChapters
  });
   }
      }
        catch (Exception ex)
        {
  _logger.LogError(ex, "Error loading semesters");
       Semesters = new List<SemestreWithModules>();
        }
    }

public class SemestreWithModules
    {
        public Semestre Semester { get; set; } = new();
        public List<ModuleWithChapters> Modules { get; set; } = new();
    }

    public class ModuleWithChapters
    {
        public Module Module { get; set; } = new();
        public List<Chapitre> Chapters { get; set; } = new();
    }
}
