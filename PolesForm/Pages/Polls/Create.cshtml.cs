using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PolesForm.Models;
using PolesForm.Services;
using System.Security.Claims;

namespace PolesForm.Pages.Polls
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly IPollService _pollService;

        public CreateModel(IPollService pollService)
        {
            _pollService = pollService;
        }

        [BindProperty]
        public Poll Poll { get; set; } = new();

        [BindProperty]
        public List<string> QuestionTexts { get; set; } = new();

        [BindProperty]
        public List<List<string>> AnswerTexts { get; set; } = new();

        public void OnGet()
        {
            // Initialize with one question and two answers
            QuestionTexts.Add("");
            AnswerTexts.Add(new List<string> { "", "" });
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                ModelState.AddModelError("", "User not authenticated");
                return Page();
            }

            Poll.CreatorId = userId;
            Poll.CreatedAt = DateTime.UtcNow;

            if (Poll.EndDate <= DateTime.UtcNow)
            {
                ModelState.AddModelError("Poll.EndDate", "End date must be in the future");
                return Page();
            }

            var createdPoll = await _pollService.CreatePollAsync(Poll);

            // Create questions and answers
            for (int i = 0; i < QuestionTexts.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(QuestionTexts[i]))
                    continue;

                var question = new Question
                {
                    PollId = createdPoll.Id,
                    Text = QuestionTexts[i],
                    DisplayOrder = i,
                    QuestionType = QuestionType.SingleChoice
                };

                // This should be saved through the service
                // For now, we'll need to enhance the service
            }

            return RedirectToPage("/Polls/Index");
        }
    }
}
