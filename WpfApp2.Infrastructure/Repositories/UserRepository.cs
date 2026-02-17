using System.Collections.Generic;
using System.Linq;
using WpfApp2.Domain.Entities;
using WpfApp2.Infrastructure.Data;

namespace WpfApp2.Infrastructure.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public List<User> GetByCompanyId(int companyId)
        {
            return _context.Users.Where(u => u.CompanyId == companyId).ToList();
        }

        public User GetByCredentials(string name, string password, int companyId)
        {
            return _context.Users.FirstOrDefault(u => 
                u.Name == name && 
                u.Password == password && 
                u.CompanyId == companyId);
        }

        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public bool HasUsers(int companyId)
        {
            return _context.Users.Any(u => u.CompanyId == companyId);
        }
    }
}
