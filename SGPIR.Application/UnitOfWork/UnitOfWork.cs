using MassTransit.Transports;
using SGPIR.Application.Repositories;
using SGPIR.Domain.Entities;

namespace SGPIR.Application.UnitOfWork
{
    public class UnitOfWork : IDisposable
    {
        private readonly  ApplicationDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new Dictionary<Type, object>();

        public IRepository<User> CustomerRepository => GetRepository<User>();
        public IRepository<SMS> smsRepo => GetRepository<SMS>();
        public IRepository<SmsMessage> smsMessageRepo => GetRepository<SmsMessage>();
        public IRepository<Channel> channelRepo => GetRepository<Channel>();
        public IRepository<DispatchResult> dispatchRepo => GetRepository<DispatchResult>();
        public IRepository<ChannelRuntimeState> channelRuntimeStatRepo => GetRepository<ChannelRuntimeState>();

        //public UnitOfWork(ApplicationDbContext context)
        //{
        //    _context = context;
        //}

        public void Commit()
        {
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        private IRepository<T> GetRepository<T>() where T : class
        {
            if (_repositories.ContainsKey(typeof(T)))
            {
                return (IRepository<T>)_repositories[typeof(T)];
            }

            var repository = new Repository<T>(_context.Set<T>());
            _repositories.Add(typeof(T), repository);
            return repository;
        }
    }
}
