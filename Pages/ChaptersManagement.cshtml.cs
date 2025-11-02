using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace isgasoir.Pages
{
    public class ChaptersManagementModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ChaptersManagementModel> _logger;

        public ChaptersManagementModel(IUnitOfWork unitOfWork, ILogger<ChaptersManagementModel> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public List<Chapitre> Chapters { get; set; } = new();
        public List<Module> AllModules { get; set; } = new();
        public Module? CurrentModule { get; set; }
      public long? ModuleId { get; set; }

public async Task OnGetAsync(long? moduleId)
        {
         try
            {
             ModuleId = moduleId;

                // Load all modules for the dropdown
          AllModules = await _unitOfWork.moduleRepository.GetAllAsync();

             // Load chapters
 if (moduleId.HasValue)
    {
    CurrentModule = await _unitOfWork.moduleRepository.GetByIdAsync(moduleId.Value);
        Chapters = _unitOfWork.chapitreRepository
     .findByCretiria(c => c.Module != null && c.Module.Id == moduleId.Value)
       .ToList();
     }
        else
           {
          Chapters = await _unitOfWork.chapitreRepository.GetAllAsync();
         }

                // Load module info for each chapter
     foreach (var chapter in Chapters)
        {
         if (chapter.Module != null)
            {
         var module = await _unitOfWork.moduleRepository.GetByIdAsync(chapter.Module.Id);
      chapter.Module = module;
         }
      }
     }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading chapters");
         Chapters = new List<Chapitre>();
      AllModules = new List<Module>();
       }
        }

        public async Task<IActionResult> OnPostUpdateAsync(long id, string title, double duree, string content)
        {
      try
  {
    var chapter = await _unitOfWork.chapitreRepository.GetByIdAsync(id);
                if (chapter == null)
  {
      TempData["ErrorMessage"] = "Chapter not found.";
  return RedirectToPage();
                }

       chapter.Title = title;
            chapter.Duree = duree;
   chapter.Content = content;

     _unitOfWork.chapitreRepository.update(chapter);
                await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"Chapter '{title}' updated successfully!";
   _logger.LogInformation("Updated chapter: {Id}", id);
            }
            catch (Exception ex)
  {
         _logger.LogError(ex, "Error updating chapter");
       TempData["ErrorMessage"] = "Failed to update chapter. Please try again.";
            }

     return RedirectToPage(new { moduleId = ModuleId });
        }

        public async Task<IActionResult> OnPostDeleteAsync(long id)
 {
       try
            {
              var chapter = await _unitOfWork.chapitreRepository.GetByIdAsync(id);
    if (chapter == null)
     {
   TempData["ErrorMessage"] = "Chapter not found.";
             return RedirectToPage();
        }

            long? moduleId = chapter.Module?.Id;

              _unitOfWork.chapitreRepository.remove(chapter);
         await _unitOfWork.SaveAsync();

          TempData["SuccessMessage"] = $"Chapter '{chapter.Title}' deleted successfully!";
 _logger.LogInformation("Deleted chapter: {Id}", id);

        return RedirectToPage(new { moduleId = moduleId });
            }
   catch (Exception ex)
            {
    _logger.LogError(ex, "Error deleting chapter");
    TempData["ErrorMessage"] = "Failed to delete chapter. Please try again.";
      return RedirectToPage();
       }
        }
    }
}
