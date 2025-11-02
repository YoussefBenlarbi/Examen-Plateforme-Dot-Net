using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace isgasoir.Pages;

public class FilieresModel : PageModel
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<FilieresModel> _logger;

    public FilieresModel(IUnitOfWork unitOfWork, ILogger<FilieresModel> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public List<Filiere> Filieres { get; set; } = new();

    [BindProperty]
  public string Name { get; set; } = string.Empty;

    [BindProperty]
    public string Description { get; set; } = string.Empty;

    public async Task OnGetAsync()
    {
 await LoadFilieresAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadFilieresAsync();
    return Page();
        }

        try
        {
            var filiere = new Filiere
  {
                Name = Name,
     Description = Description
   };

        await _unitOfWork.FiliereRepository.AddAsync(filiere);
            await _unitOfWork.SaveAsync();

            TempData["Success"] = "Program created successfully!";
    return RedirectToPage();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating filiere");
            TempData["Error"] = "Error creating program: " + ex.Message;
            await LoadFilieresAsync();
  return Page();
        }
    }

    private async Task LoadFilieresAsync()
    {
        try
        {
Filieres = await _unitOfWork.FiliereRepository.GetAllAsync();
     }
        catch (Exception ex)
        {
 _logger.LogError(ex, "Error loading filieres");
       Filieres = new List<Filiere>();
        }
    }
}
