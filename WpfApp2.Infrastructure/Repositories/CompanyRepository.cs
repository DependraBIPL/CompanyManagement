using System.Collections.Generic;
using System.Linq;
using WpfApp2.Domain.Entities;
using WpfApp2.Infrastructure.Data;

namespace WpfApp2.Infrastructure.Repositories
{
    public class CompanyRepository
    {
        private readonly AppDbContext _context;

        public CompanyRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Company company)
        {
            _context.Companies.Add(company);
            _context.SaveChanges();
        }

        public List<Company> GetAll()
        {
            return _context.Companies.ToList();
        }

        public Company GetById(int id)
        {
            return _context.Companies.Find(id);
        }
    }
}
