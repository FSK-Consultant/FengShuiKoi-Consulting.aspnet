using Feng_Shui_Koi.Domain.Models;
using Feng_Shui_Koi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.API.Payload.Response.Element;
using Feng_Shui_Koi.API.Payload.Request.Element;
namespace Feng_Shui_Koi.API.Services.Implements
{
    public class ElementService :  IElementService
    {
        private readonly IUnitOfWork<FskContext> _unitOfWork;

        
        public async Task<ElementRespond> GetElementByBirthDate(DateOnly birthDate)
        {
            int lifePathNumber = UserService.SumDigits(birthDate.Year) + UserService.SumDigits(birthDate.Month) + UserService.SumDigits(birthDate.Day);
            while (lifePathNumber > 9)
            {
                lifePathNumber = UserService.SumDigits(lifePathNumber);
            }

            LifePath lifePath = await _unitOfWork.GetRepository<LifePath>().SingleOrDefaultAsync(predicate: x => x.LifePathNumber == lifePathNumber);

            if (lifePath == null)
            {
                throw new Exception("LifePath not found");
            }

            FengShui fengShui = await _unitOfWork.GetRepository<FengShui>().SingleOrDefaultAsync(predicate: fs => fs.Id == lifePath.FengShuiId);

            if (fengShui == null)
            {
                throw new Exception("FengShui not found");
            }

            return new ElementRespond
            {
                Element = fengShui.Element
            };
        }
    }
}
