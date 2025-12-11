using AutoMapper;
using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Services
{
    public class DiscountCodeService : IDiscountCodeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DiscountCodeService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DiscountCodeDto>> GetAllDiscountCodesAsync()
        {
            var discountCodes = await _unitOfWork.DiscountCodes.GetAllAsync();
            return _mapper.Map<IEnumerable<DiscountCodeDto>>(discountCodes);
        }

        public async Task<IEnumerable<DiscountCodeDto>> GetActiveDiscountCodesAsync()
        {
            var discountCodes = await _unitOfWork.DiscountCodes.GetActiveDiscountCodesAsync();
            return _mapper.Map<IEnumerable<DiscountCodeDto>>(discountCodes);
        }

        public async Task<DiscountCodeDto?> GetDiscountCodeByIdAsync(int discountCodeId)
        {
            var discountCode = await _unitOfWork.DiscountCodes.GetByIdAsync(discountCodeId);
            return discountCode != null ? _mapper.Map<DiscountCodeDto>(discountCode) : null;
        }

        public async Task<DiscountCodeDto?> GetDiscountCodeByCodeAsync(string code)
        {
            var discountCode = await _unitOfWork.DiscountCodes.GetByCodeAsync(code);
            return discountCode != null ? _mapper.Map<DiscountCodeDto>(discountCode) : null;
        }

        public async Task<bool> ValidateDiscountCodeAsync(string code, decimal orderAmount)
        {
            return await _unitOfWork.DiscountCodes.IsValidDiscountCodeAsync(code, orderAmount);
        }

        public async Task<decimal> CalculateDiscountAsync(string code, decimal orderAmount)
        {
            var discountCode = await _unitOfWork.DiscountCodes.GetByCodeAsync(code);
            if (discountCode == null || !await ValidateDiscountCodeAsync(code, orderAmount))
                return 0;

            decimal discountAmount = 0;

            if (discountCode.DiscountType == "Percentage")
            {
                discountAmount = orderAmount * (discountCode.DiscountValue / 100);
                if (discountCode.MaxDiscountAmount.HasValue && discountAmount > discountCode.MaxDiscountAmount.Value)
                {
                    discountAmount = discountCode.MaxDiscountAmount.Value;
                }
            }
            else // FixedAmount
            {
                discountAmount = discountCode.DiscountValue;
            }

            return discountAmount;
        }

        public async Task<DiscountCodeDto> CreateDiscountCodeAsync(CreateDiscountCodeDto createDiscountCodeDto)
        {
            // Check if code already exists
            var existingCode = await _unitOfWork.DiscountCodes.GetByCodeAsync(createDiscountCodeDto.Code);
            if (existingCode != null)
                throw new Exception("Discount code already exists");

            var discountCode = _mapper.Map<DiscountCode>(createDiscountCodeDto);
            await _unitOfWork.DiscountCodes.AddAsync(discountCode);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<DiscountCodeDto>(discountCode);
        }

        public async Task<bool> UpdateDiscountCodeAsync(int discountCodeId, CreateDiscountCodeDto updateDiscountCodeDto)
        {
            var discountCode = await _unitOfWork.DiscountCodes.GetByIdAsync(discountCodeId);
            if (discountCode == null)
                return false;

            // Check if new code already exists (if code is being changed)
            if (discountCode.Code != updateDiscountCodeDto.Code)
            {
                var existingCode = await _unitOfWork.DiscountCodes.GetByCodeAsync(updateDiscountCodeDto.Code);
                if (existingCode != null)
                    throw new Exception("Discount code already exists");
            }

            discountCode.Code = updateDiscountCodeDto.Code;
            discountCode.Description = updateDiscountCodeDto.Description;
            discountCode.DiscountType = updateDiscountCodeDto.DiscountType;
            discountCode.DiscountValue = updateDiscountCodeDto.DiscountValue;
            discountCode.MaxDiscountAmount = updateDiscountCodeDto.MaxDiscountAmount;
            discountCode.MinimumOrderAmount = updateDiscountCodeDto.MinimumOrderAmount;
            discountCode.UsageLimit = updateDiscountCodeDto.UsageLimit;
            discountCode.ValidFrom = updateDiscountCodeDto.ValidFrom;
            discountCode.ValidTo = updateDiscountCodeDto.ValidTo;

            _unitOfWork.DiscountCodes.Update(discountCode);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeactivateDiscountCodeAsync(int discountCodeId)
        {
            var discountCode = await _unitOfWork.DiscountCodes.GetByIdAsync(discountCodeId);
            if (discountCode == null)
                return false;

            discountCode.IsActive = false;
            _unitOfWork.DiscountCodes.Update(discountCode);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
