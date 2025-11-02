using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace isgasoir.Pages
{
    public class ModulesManagementModel : PageModel
    {
  private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ModulesManagementModel> _logger;

        public ModulesManagementModel(IUnitOfWork unitOfWork, ILogger<ModulesManagementModel> logger)
    {
   _unitOfWork = unitOfWork;
  _logger = logger;
      }

        public List<Module> Modules { get; set; } = new();
        public string? SearchTerm { get; set; }

        public async Task OnGetAsync(string? searchTerm)
    {
     try
{
      SearchTerm = searchTerm;

     if (!string.IsNullOrWhiteSpace(searchTerm))
     {
             Modules = _unitOfWork.moduleRepository
               .findByCretiria(m => m.Name.ToLower().Contains(searchTerm.ToLower()))
.ToList();
        }
        else
 {
        Modules = await _unitOfWork.moduleRepository.GetAllAsync();
             }

   // Load related data
      foreach (var module in Modules)
       {
         if (module.Sem != null)
 {
     var sem = await _unitOfWork.semestreRepository.GetByIdAsync(module.Sem.Id);
            module.Sem = sem;
                    }
    
    var chapters = _unitOfWork.chapitreRepository
             .findByCretiria(c => c.Module != null && c.Module.Id == module.Id)
  .ToList();
        module.Chapitres = chapters;
  }
            }
            catch (Exception ex)
     {
     _logger.LogError(ex, "Error loading modules");
     Modules = new List<Module>();
  }
        }

        public async Task<IActionResult> OnPostDeleteAsync(long id)
        {
       try
          {
                var module = await _unitOfWork.moduleRepository.GetByIdAsync(id);
  if (module == null)
    {
         TempData["ErrorMessage"] = "Module not found.";
        return RedirectToPage();
           }

                // Delete associated chapters first
       var chapters = _unitOfWork.chapitreRepository
   .findByCretiria(c => c.Module != null && c.Module.Id == id)
          .ToList();

    foreach (var chapter in chapters)
             {
        _unitOfWork.chapitreRepository.remove(chapter);
    }

        _unitOfWork.moduleRepository.remove(module);
await _unitOfWork.SaveAsync();

                TempData["SuccessMessage"] = $"Module '{module.Name}' and its chapters deleted successfully!";
             _logger.LogInformation("Deleted module: {Id}", id);
            }
  catch (Exception ex)
            {
   _logger.LogError(ex, "Error deleting module");
       TempData["ErrorMessage"] = "Failed to delete module. Please try again.";
          }

   return RedirectToPage();
        }
    }
}
