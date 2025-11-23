using Microsoft.EntityFrameworkCore;
using PolesForm.Data;
using PolesForm.Models;

namespace PolesForm.Services
{
    public interface IPollService
    {
        Task<Poll?> GetPollByIdAsync(int id);
        Task<IEnumerable<Poll>> GetActivePollsAsync();
        Task<IEnumerable<Poll>> GetUserPollsAsync(string userId);
        Task<Poll> CreatePollAsync(Poll poll);
        Task<bool> UpdatePollAsync(Poll poll);
        Task<bool> DeletePollAsync(int id);
        Task<IEnumerable<Question>> GetPollQuestionsAsync(int pollId);
        Task<IEnumerable<Vote>> GetPollVotesAsync(int pollId);
        Task<bool> CanUserVoteAsync(int pollId, string? userId);
        Task<Vote> RecordVoteAsync(Vote vote);
        Task<int> GetAnswerVoteCountAsync(int answerId);
    }

    public class PollService : IPollService
    {
        private readonly ApplicationDbContext _context;

        public PollService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Poll?> GetPollByIdAsync(int id)
        {
            return await _context.Polls
                .Include(p => p.Creator)
                .Include(p => p.Questions)
                .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Poll>> GetActivePollsAsync()
        {
            return await _context.Polls
                .Where(p => p.IsActive && p.EndDate > DateTime.UtcNow)
                .Include(p => p.Creator)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Poll>> GetUserPollsAsync(string userId)
        {
            return await _context.Polls
                .Where(p => p.CreatorId == userId)
                .Include(p => p.Questions)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Poll> CreatePollAsync(Poll poll)
        {
            poll.CreatedAt = DateTime.UtcNow;
            _context.Polls.Add(poll);
            await _context.SaveChangesAsync();
            return poll;
        }

        public async Task<bool> UpdatePollAsync(Poll poll)
        {
            try
            {
                _context.Polls.Update(poll);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeletePollAsync(int id)
        {
            try
            {
                var poll = await _context.Polls.FindAsync(id);
                if (poll != null)
                {
                    _context.Polls.Remove(poll);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<Question>> GetPollQuestionsAsync(int pollId)
        {
            return await _context.Questions
                .Where(q => q.PollId == pollId)
                .Include(q => q.Answers)
                .OrderBy(q => q.DisplayOrder)
                .ToListAsync();
        }

        public async Task<IEnumerable<Vote>> GetPollVotesAsync(int pollId)
        {
            return await _context.Votes
                .Where(v => v.PollId == pollId)
                .Include(v => v.Answer)
                .Include(v => v.Voter)
                .ToListAsync();
        }

        public async Task<bool> CanUserVoteAsync(int pollId, string? userId)
        {
            var poll = await _context.Polls.FindAsync(pollId);
            if (poll == null || !poll.IsActive || poll.EndDate <= DateTime.UtcNow)
            {
                return false;
            }

            if (!poll.AllowAnonymous && string.IsNullOrEmpty(userId))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(userId))
            {
                var existingVote = await _context.Votes
                    .FirstOrDefaultAsync(v => v.PollId == pollId && v.VoterId == userId);
                
                if (existingVote != null && !poll.AllowMultipleAnswers)
                {
                    return false;
                }
            }

            return true;
        }

        public async Task<Vote> RecordVoteAsync(Vote vote)
        {
            vote.VotedAt = DateTime.UtcNow;
            _context.Votes.Add(vote);
            await _context.SaveChangesAsync();
            return vote;
        }

        public async Task<int> GetAnswerVoteCountAsync(int answerId)
        {
            return await _context.Votes
                .CountAsync(v => v.AnswerId == answerId);
        }
    }
}
