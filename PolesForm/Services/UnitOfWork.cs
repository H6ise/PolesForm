using PolesForm.Data;
using PolesForm.Models;
using PolesForm.Repositories;

namespace PolesForm.Services
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Poll> Polls { get; }
        IRepository<Question> Questions { get; }
        IRepository<Answer> Answers { get; }
        IRepository<Vote> Votes { get; }
        Task SaveChangesAsync();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IRepository<Poll>? _pollRepository;
        private IRepository<Question>? _questionRepository;
        private IRepository<Answer>? _answerRepository;
        private IRepository<Vote>? _voteRepository;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IRepository<Poll> Polls => _pollRepository ??= new Repository<Poll>(_context);

        public IRepository<Question> Questions => _questionRepository ??= new Repository<Question>(_context);

        public IRepository<Answer> Answers => _answerRepository ??= new Repository<Answer>(_context);

        public IRepository<Vote> Votes => _voteRepository ??= new Repository<Vote>(_context);

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
