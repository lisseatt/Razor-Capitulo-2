using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Razor2_19881837.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public string fecha { get; set; }
        public string Visitante = "Liss Menendez"; 
        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            fecha = DateTime.Now.ToString();
            Visitante = "Liss Menendez"; 
        }
    }
}
