using System.Collections.Generic;
using System.Linq;
using WpfApp2.Domain.DTOs;
using WpfApp2.Domain.Entities;
using WpfApp2.Infrastructure.Data;
using WpfApp2.Infrastructure.Repositories;

namespace WpfApp2.Controller
{
    public class UserService
    {
        public void CreateUser(UserDTO dto)
        {
            using (var context = new AppDbContext())
            {
                var repository = new UserRepository(context);
                
                // Map DTO to Entity
                var user = new User
                {
                    Name = dto.Name,
                    Password = dto.Password,
                    CompanyId = dto.CompanyId
                };

                repository.Add(user);
            }
        }

        public UserDTO AuthenticateUser(string name, string password, int companyId)
        {
            using (var context = new AppDbContext())
            {
                var repository = new UserRepository(context);
                var user = repository.GetByCredentials(name, password, companyId);
                if (user == null) return null;

                return new UserDTO
                {
                    Id = user.Id,
                    Name = user.Name,
                    Password = user.Password,
                    CompanyId = user.CompanyId
                };
            }
        }

        public List<UserDTO> GetUsersByCompany(int companyId)
        {
            using (var context = new AppDbContext())
            {
                var repository = new UserRepository(context);
                var users = repository.GetByCompanyId(companyId);

                return users.Select(u => new UserDTO
                {
                    Id = u.Id,
                    Name = u.Name,
                    Password = u.Password,
                    CompanyId = u.CompanyId
                }).ToList();
            }
        }

        public bool HasUsers(int companyId)
        {
            using (var context = new AppDbContext())
            {
                var repository = new UserRepository(context);
                return repository.HasUsers(companyId);
            }
        }

        public List<UserDTO> GetAllUsersByCompany(int companyId)
        {
            return GetUsersByCompany(companyId);
        }
    }
}
