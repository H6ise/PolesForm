using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PolesForm.Models;
using PolesForm.Services;

namespace PolesForm.Pages.Polls
{
    public class IndexModel : PageModel
    {
        private readonly IPollService _pollService;

        public IndexModel(IPollService pollService)
        {
            _pollService = pollService;
        }

        public IEnumerable<Poll> Polls { get; set; } = new List<Poll>();

        public async Task OnGetAsync()
        {
            Polls = await _pollService.GetActivePollsAsync();
        }
    }
}
