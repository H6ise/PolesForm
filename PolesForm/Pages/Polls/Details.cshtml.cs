using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PolesForm.Models;
using PolesForm.Services;

namespace PolesForm.Pages.Polls
{
    public class DetailsModel : PageModel
    {
        private readonly IPollService _pollService;

        public DetailsModel(IPollService pollService)
        {
            _pollService = pollService;
        }

        public Poll? Poll { get; set; }
        public IEnumerable<Question>? Questions { get; set; }
        public Dictionary<int, int> AnswerVoteCounts { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Poll = await _pollService.GetPollByIdAsync(id);
            if (Poll == null)
            {
                return NotFound();
            }

            Questions = await _pollService.GetPollQuestionsAsync(id);

            if (Questions != null)
            {
                foreach (var question in Questions)
                {
                    if (question.Answers != null)
                    {
                        foreach (var answer in question.Answers)
                        {
                            AnswerVoteCounts[answer.Id] = await _pollService.GetAnswerVoteCountAsync(answer.Id);
                        }
                    }
                }
            }

            return Page();
        }
    }
}
