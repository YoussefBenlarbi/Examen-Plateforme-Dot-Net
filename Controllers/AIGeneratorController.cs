using Microsoft.AspNetCore.Mvc;
using isgasoir.Services;

namespace isgasoir.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIGeneratorController : ControllerBase
    {
   private readonly AIContentGeneratorService _aiService;
        private readonly IUnitOfWork _unitOfWork;
     private readonly ILogger<AIGeneratorController> _logger;

        public AIGeneratorController(
         AIContentGeneratorService aiService, 
         IUnitOfWork unitOfWork,
         ILogger<AIGeneratorController> logger)
    {
            _aiService = aiService;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        /// <summary>
    /// Generate semesters with modules using AI for a specific program
        /// </summary>
        /// <param name="filiereName">Name of the academic program/field</param>
   /// <param name="numberOfSemesters">Number of semesters to generate (default: 4)</param>
   [HttpPost("generate-semesters")]
        public async Task<ActionResult<GeneratedSemestresResponse>> GenerateSemesters(
   [FromQuery] string filiereName, 
            [FromQuery] int numberOfSemesters = 4)
        {
      try
   {
    if (string.IsNullOrWhiteSpace(filiereName))
 {
           return BadRequest("Filiere name is required");
    }

       if (numberOfSemesters < 1 || numberOfSemesters > 8)
     {
            return BadRequest("Number of semesters must be between 1 and 8");
                }

  _logger.LogInformation("Generating {Count} semesters for {Filiere}", numberOfSemesters, filiereName);

     var generatedSemesters = await _aiService.GenerateSemestresAsync(filiereName, numberOfSemesters);

         return Ok(new GeneratedSemestresResponse
     {
 Success = true,
       Message = $"Successfully generated {generatedSemesters.Count} semesters",
  Semesters = generatedSemesters
    });
      }
       catch (Exception ex)
    {
            _logger.LogError(ex, "Error generating semesters");
            return StatusCode(500, new { success = false, message = ex.Message });
      }
      }

     /// <summary>
/// Generate semesters and save them to the database
        /// </summary>
    /// <param name="request">Request containing filiere ID and number of semesters</param>
    [HttpPost("create-semesters")]
        public async Task<ActionResult<CreateSemestresResponse>> CreateSemesters([FromBody] CreateSemestresRequest request)
        {
      try
            {
    if (request.FiliereId <= 0)
       {
     return BadRequest("Valid Filiere ID is required");
       }

      // Get the filiere
        var filiere = await _unitOfWork.FiliereRepository.GetByIdAsync(request.FiliereId);
      if (filiere == null)
 {
        return NotFound($"Filiere with ID {request.FiliereId} not found");
           }

            _logger.LogInformation("Creating {Count} semesters for filiere: {Filiere}", 
       request.NumberOfSemesters, filiere.Name);

           // Generate semesters using AI
        var generatedSemesters = await _aiService.GenerateSemestresAsync(filiere.Name, request.NumberOfSemesters);

      var createdSemesters = new List<Semestre>();

         foreach (var genSem in generatedSemesters)
      {
       var semestre = new Semestre
          {
       Name = genSem.Name
           };

    await _unitOfWork.SemestreRepository.AddAsync(semestre);
                    await _unitOfWork.SaveAsync();

      // Create modules for this semester
            foreach (var genMod in genSem.Modules)
           {
        var module = new Module
               {
   Name = genMod.Name,
  Coiff = genMod.Coiff,
            Sem = semestre
         };

      await _unitOfWork.ModuleRepository.AddAsync(module);
              }

                    await _unitOfWork.SaveAsync();
 createdSemesters.Add(semestre);
     }

     return Ok(new CreateSemestresResponse
    {
             Success = true,
            Message = $"Successfully created {createdSemesters.Count} semesters with modules",
   SemestreIds = createdSemesters.Select(s => s.Id).ToList()
       });
            }
            catch (Exception ex)
            {
          _logger.LogError(ex, "Error creating semesters");
                return StatusCode(500, new { success = false, message = ex.Message });
        }
        }

  /// <summary>
    /// Generate chapters for a specific module using AI
        /// </summary>
 /// <param name="moduleName">Name of the module</param>
        /// <param name="numberOfChapters">Number of chapters to generate (default: 5)</param>
   [HttpPost("generate-chapters")]
        public async Task<ActionResult<GeneratedChaptersResponse>> GenerateChapters(
            [FromQuery] string moduleName, 
       [FromQuery] int numberOfChapters = 5)
        {
  try
   {
     if (string.IsNullOrWhiteSpace(moduleName))
      {
       return BadRequest("Module name is required");
      }

                if (numberOfChapters < 1 || numberOfChapters > 20)
       {
             return BadRequest("Number of chapters must be between 1 and 20");
 }

         _logger.LogInformation("Generating {Count} chapters for module: {Module}", numberOfChapters, moduleName);

   var generatedChapters = await _aiService.GenerateChapitresAsync(moduleName, numberOfChapters);

    return Ok(new GeneratedChaptersResponse
                {
            Success = true,
             Message = $"Successfully generated {generatedChapters.Count} chapters",
        Chapters = generatedChapters
     });
    }
        catch (Exception ex)
            {
    _logger.LogError(ex, "Error generating chapters");
         return StatusCode(500, new { success = false, message = ex.Message });
       }
   }

        /// <summary>
  /// Generate chapters and save them to the database
        /// </summary>
    /// <param name="request">Request containing module ID and number of chapters</param>
        [HttpPost("create-chapters")]
  public async Task<ActionResult<CreateChaptersResponse>> CreateChapters([FromBody] CreateChaptersRequest request)
        {
  try
     {
          if (request.ModuleId <= 0)
      {
        return BadRequest("Valid Module ID is required");
    }

        // Get the module
      var module = await _unitOfWork.ModuleRepository.GetByIdAsync(request.ModuleId);
         if (module == null)
{
return NotFound($"Module with ID {request.ModuleId} not found");
 }

      _logger.LogInformation("Creating {Count} chapters for module: {Module}", 
          request.NumberOfChapters, module.Name);

      // Generate chapters using AI
   var generatedChapters = await _aiService.GenerateChapitresAsync(module.Name, request.NumberOfChapters);

    var createdChapters = new List<Chapitre>();

           foreach (var genChap in generatedChapters)
                {
           var chapitre = new Chapitre
      {
 Title = genChap.Title,
       Content = genChap.Content,
        Duree = genChap.Duree,
   Module = module
      };

await _unitOfWork.ChapitreRepository.AddAsync(chapitre);
         createdChapters.Add(chapitre);
  }

         await _unitOfWork.SaveAsync();

    return Ok(new CreateChaptersResponse
     {
        Success = true,
           Message = $"Successfully created {createdChapters.Count} chapters",
   ChapterIds = createdChapters.Select(c => c.Id).ToList()
 });
      }
            catch (Exception ex)
    {
          _logger.LogError(ex, "Error creating chapters");
                return StatusCode(500, new { success = false, message = ex.Message });
     }
    }
    }

    // Request/Response DTOs
 public class CreateSemestresRequest
    {
        public long FiliereId { get; set; }
        public int NumberOfSemesters { get; set; } = 4;
    }

    public class CreateSemestresResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<long> SemestreIds { get; set; } = new();
    }

    public class GeneratedSemestresResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<GeneratedSemestre> Semesters { get; set; } = new();
    }

    public class CreateChaptersRequest
    {
        public long ModuleId { get; set; }
        public int NumberOfChapters { get; set; } = 5;
    }

    public class CreateChaptersResponse
    {
        public bool Success { get; set; }
 public string Message { get; set; } = string.Empty;
    public List<long> ChapterIds { get; set; } = new();
    }

    public class GeneratedChaptersResponse
    {
        public bool Success { get; set; }
     public string Message { get; set; } = string.Empty;
        public List<GeneratedChapitre> Chapters { get; set; } = new();
    }
}
