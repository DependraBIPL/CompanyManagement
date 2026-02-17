using System.Collections.Generic;
using System.Linq;
using WpfApp2.Domain.DTOs;
using WpfApp2.Domain.Entities;
using WpfApp2.Infrastructure.Data;
using WpfApp2.Infrastructure.Repositories;

namespace WpfApp2.Controller
{
    public class AccountService
    {
        public void CreateAccount(AccountDTO dto)
        {
            using (var context = new AppDbContext())
            {
                var repository = new AccountRepository(context);
                
                // Map DTO to Entity
                var account = new Account
                {
                    Name = dto.Name,
                    Group = dto.Group,
                    Balance = dto.Balance,
                    UserId = dto.UserId,
                    CompanyId = dto.CompanyId
                };

                repository.Add(account);
            }
        }

        public List<AccountDTO> GetAccountsByUser(int userId)
        {
            using (var context = new AppDbContext())
            {
                var repository = new AccountRepository(context);
                var accounts = repository.GetByUserId(userId);

                return accounts.Select(a => new AccountDTO
                {
                    Id = a.Id,
                    Name = a.Name,
                    Group = a.Group,
                    Balance = a.Balance,
                    UserId = a.UserId,
                    CompanyId = a.CompanyId
                }).ToList();
            }
        }

        public List<AccountDTO> GetAccountsByCompany(int companyId)
        {
            using (var context = new AppDbContext())
            {
                var repository = new AccountRepository(context);
                var accounts = repository.GetByCompanyId(companyId);

                return accounts.Select(a => new AccountDTO
                {
                    Id = a.Id,
                    Name = a.Name,
                    Group = a.Group,
                    Balance = a.Balance,
                    UserId = a.UserId,
                    CompanyId = a.CompanyId
                }).ToList();
            }
        }
    }
}
