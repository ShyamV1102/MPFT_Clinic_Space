using MPFT_Clinic_Space.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MPFT_Clinic_Space.Data.DBClient
{
    public interface IAuthDbClient
    {
        Task<User?> GetUserByEmailAsync(string email);
    }
}
