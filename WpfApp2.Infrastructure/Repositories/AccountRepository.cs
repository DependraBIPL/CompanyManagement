using System.Collections.Generic;
using System.Linq;
using WpfApp2.Domain.Entities;
using WpfApp2.Infrastructure.Data;

namespace WpfApp2.Infrastructure.Repositories
{
    public class AccountRepository
    {
        private readonly AppDbContext _context;

        public AccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Account account)
        {
            _context.Accounts.Add(account);
            _context.SaveChanges();
        }

        public List<Account> GetByUserId(int userId)
        {
            return _context.Accounts.Where(a => a.UserId == userId).ToList();
        }

        public List<Account> GetByCompanyId(int companyId)
        {
            return _context.Accounts.Where(a => a.CompanyId == companyId).ToList();
        }

        public List<Account> GetAll()
        {
            return _context.Accounts.ToList();
        }
    }
}
