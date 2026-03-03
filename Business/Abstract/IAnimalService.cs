using Business.DTOs.Animal;
using Business.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IAnimalService
    {
        Task<PagedResult<AnimalResponseDto>> GetAnimalsAsync(int userId, GetAnimalsDto dto);
        Task<AnimalResponseDto> BuyAnimalAsync(int userId, BuyAnimalDto dto);
        Task SellAnimalAsync(int userId, int animalId);
    }
}
