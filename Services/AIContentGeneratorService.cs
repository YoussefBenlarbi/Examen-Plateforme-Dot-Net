using System.Text.Json;
using isgasoir.Services.ServiceApi;

namespace isgasoir.Services
{
  public class AIContentGeneratorService
    {
        private readonly LLMApi _llmApi;
        private readonly ILogger<AIContentGeneratorService> _logger;

        public AIContentGeneratorService(LLMApi llmApi, ILogger<AIContentGeneratorService> logger)
   {
     _llmApi = llmApi;
            _logger = logger;
     }

        public async Task<List<GeneratedSemestre>> GenerateSemestresAsync(string filiereName, int numberOfSemesters)
 {
   var prompt = $@"Generate {numberOfSemesters} semesters for the academic program '{filiereName}'.
For each semester, provide:
1. Semester name (e.g., 'Semester 1', 'Semester 2')
2. A list of 4-6 relevant modules/courses for that semester

Return ONLY a valid JSON array with this exact structure, no markdown formatting:
[
  {{
    ""name"": ""Semester 1"",
    ""modules"": [
      {{""name"": ""Module Name 1"", ""coiff"": 2.0}},
      {{""name"": ""Module Name 2"", ""coiff"": 3.0}}
    ]
  }}
]

The 'coiff' (coefficient) should be between 1.0 and 4.0 based on the module's importance.
Generate realistic and relevant modules for {filiereName}.";

    try
  {
      var response = await _llmApi.GenerateTextAsync(prompt);
   _logger.LogInformation("AI Response for semesters: {Response}", response);
           
   // Clean the response - remove markdown code blocks if present
          response = response.Trim();
                if (response.StartsWith("```json"))
          {
     response = response.Substring(7);
 }
     if (response.StartsWith("```"))
                {
                response = response.Substring(3);
      }
           if (response.EndsWith("```"))
{
              response = response.Substring(0, response.Length - 3);
                }
           response = response.Trim();

            var semesters = JsonSerializer.Deserialize<List<GeneratedSemestre>>(response, new JsonSerializerOptions
 {
              PropertyNameCaseInsensitive = true
        });

                return semesters ?? new List<GeneratedSemestre>();
  }
   catch (Exception ex)
            {
      _logger.LogError(ex, "Error generating semesters");
                throw;
            }
        }

        public async Task<List<GeneratedChapitre>> GenerateChapitresAsync(string moduleName, int numberOfChapters)
        {
            var prompt = $@"Generate {numberOfChapters} chapters for the academic module '{moduleName}'.
For each chapter, provide:
1. A descriptive title
2. Detailed content (at least 200 words explaining the topic)
3. Duration in hours (between 2 and 8 hours)

Return ONLY a valid JSON array with this exact structure, no markdown formatting:
[
  {{
    ""title"": ""Chapter Title"",
    ""content"": ""Detailed educational content here..."",
    ""duree"": 4.0
  }}
]

Generate academic, educational content appropriate for a university-level course.";

            try
{
           var response = await _llmApi.GenerateTextAsync(prompt);
_logger.LogInformation("AI Response for chapters: {Response}", response);
     
             // Clean the response - remove markdown code blocks if present
   response = response.Trim();
      if (response.StartsWith("```json"))
      {
         response = response.Substring(7);
    }
    if (response.StartsWith("```"))
        {
            response = response.Substring(3);
    }
       if (response.EndsWith("```"))
             {
            response = response.Substring(0, response.Length - 3);
        }
     response = response.Trim();

      var chapters = JsonSerializer.Deserialize<List<GeneratedChapitre>>(response, new JsonSerializerOptions
       {
         PropertyNameCaseInsensitive = true
   });

     return chapters ?? new List<GeneratedChapitre>();
            }
   catch (Exception ex)
            {
        _logger.LogError(ex, "Error generating chapters");
            throw;
     }
        }
    }

    public class GeneratedSemestre
    {
        public string Name { get; set; } = string.Empty;
        public List<GeneratedModule> Modules { get; set; } = new();
    }

    public class GeneratedModule
    {
   public string Name { get; set; } = string.Empty;
   public double Coiff { get; set; }
    }

    public class GeneratedChapitre
    {
     public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    public double Duree { get; set; }
    }
}
