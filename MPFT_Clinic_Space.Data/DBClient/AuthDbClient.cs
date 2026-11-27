using Microsoft.EntityFrameworkCore;
using MPFT_Clinic_Space.Data.Models;

namespace MPFT_Clinic_Space.Data.DBClient
{
    public class AuthDbClient : IAuthDbClient
    {
        private readonly ClinicSpaceDbContext _dbContext;
        public AuthDbClient(ClinicSpaceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
