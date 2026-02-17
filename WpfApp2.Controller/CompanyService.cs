using System.Collections.Generic;
using System.Linq;
using WpfApp2.Domain.DTOs;
using WpfApp2.Domain.Entities;
using WpfApp2.Infrastructure.Data;
using WpfApp2.Infrastructure.Repositories;

namespace WpfApp2.Controller
{
    public class CompanyService
    {
        public void CreateCompany(CompanyDTO dto)
        {
            using (var context = new AppDbContext())
            {
                var repository = new CompanyRepository(context);
                
                // Map DTO to Entity
                var company = new Company
                {
                    Name = dto.Name,
                    GSTIN = dto.GSTIN,
                    State = dto.State,
                    Country = dto.Country
                };

                repository.Add(company);
            }
        }

        public List<CompanyDTO> GetAllCompanies()
        {
            using (var context = new AppDbContext())
            {
                var repository = new CompanyRepository(context);
                var companies = repository.GetAll();

                // Map Entities to DTOs
                return companies.Select(c => new CompanyDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    GSTIN = c.GSTIN,
                    State = c.State,
                    Country = c.Country
                }).ToList();
            }
        }

        public CompanyDTO GetCompanyById(int id)
        {
            using (var context = new AppDbContext())
            {
                var repository = new CompanyRepository(context);
                var company = repository.GetById(id);
                if (company == null) return null;

                return new CompanyDTO
                {
                    Id = company.Id,
                    Name = company.Name,
                    GSTIN = company.GSTIN,
                    State = company.State,
                    Country = company.Country
                };
            }
        }
    }
}
