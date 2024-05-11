using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly RestaurantDBContext _dbContext;
        public UserRepository(RestaurantDBContext dbContext)
        {

            _dbContext = dbContext;

        }
        public async Task<UserAuth> GetUserByUsernameAsync(string username)
        {
          return await _dbContext.userAuths.Where(x=>x.UserName.Equals(username)).FirstOrDefaultAsync();
        }
    }
}
