using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace isgasoir.Pages;

public class AIGeneratorModel : PageModel
{
    private readonly IUnitOfWork _unitOfWork;
  private readonly ILogger<AIGeneratorModel> _logger;

    public AIGeneratorModel(IUnitOfWork unitOfWork, ILogger<AIGeneratorModel> logger)
    {
      _unitOfWork = unitOfWork;
     _logger = logger;
    }

    public List<SelectListItem> Filieres { get; set; } = new();
    public List<SelectListItem> Modules { get; set; } = new();

    public async Task OnGetAsync()
    {
      await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            var filieres = await _unitOfWork.FiliereRepository.GetAllAsync();
     Filieres = filieres.Select(f => new SelectListItem
            {
                Value = f.Id.ToString(),
          Text = f.Name
     }).ToList();

  var modules = await _unitOfWork.ModuleRepository.GetAllAsync();
   Modules = modules.Select(m => new SelectListItem
  {
     Value = m.Id.ToString(),
      Text = m.Name
 }).ToList();
        }
        catch (Exception ex)
    {
      _logger.LogError(ex, "Error loading data");
        }
    }
}
