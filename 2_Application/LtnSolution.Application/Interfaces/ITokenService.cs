using System.Collections.Generic;
using LtnSolution.Domain.Entities;

namespace LtnSolution.Application.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}
