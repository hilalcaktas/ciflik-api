using Business.DTOs.Farm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IFarmService
    {
        Task<FarmResponseDto> GetFarmAsync(int userId);
        Task<FarmResponseDto> CreateFarmAsync(int userId, CreateFarmDto dto);
        Task<FarmResponseDto> UpdateFarmAsync(int userId, UpdateFarmDto dto);
    }
}
