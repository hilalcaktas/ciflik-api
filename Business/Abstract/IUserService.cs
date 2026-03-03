using Business.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IUserService
    {
        Task<UserResponseDto> GetProfileAsync(int userId);
        Task<UserResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto dto);
    }
}
