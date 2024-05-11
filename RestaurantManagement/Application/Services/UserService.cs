using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        public UserService(IUserRepository repository)
        {

            _repository = repository;

        }
        public async Task<UserAuth> GetUserByUsernameAsync(string username)
        {
           return await _repository.GetUserByUsernameAsync(username);
        }
    }
}
