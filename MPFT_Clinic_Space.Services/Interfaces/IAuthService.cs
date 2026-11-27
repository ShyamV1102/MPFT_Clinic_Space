using MPFT_Clinic_Space.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MPFT_Clinic_Space.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ResultModel<string>> ValidateLogin(string username, string password);
    }
}
