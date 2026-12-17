using AutoMapper;
using Discount.GrpcApi.Models;
using Discount.GrpcApi.Protos;
using Discount.GrpcApi.Repository;
using Grpc.Core;

namespace Discount.GrpcApi.Services
{
    public class DiscountService: DiscountProtoService.DiscountProtoServiceBase
    {
        ICouponRepositroy _couponRepository;
        ILogger<DiscountService> _logger;
        IMapper _mapper;

        public DiscountService(ICouponRepositroy couponRepository,
            ILogger<DiscountService> logger, IMapper mapper)
        {
            _couponRepository = couponRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public override async Task<CouponRequest> GetDiscount(GetDiscountRequest request, ServerCallContext context)
        {
            var coupon = await _couponRepository.GetDiscount(request.ProductId);
            if(coupon==null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Discount with ProductId={request.ProductId} is not found."));
            }
           // _logger.LogInformation("Discount is retrieved for ProductId : {productId}, Amount : {amount}", coupon.ProductId, coupon.Amount);
            return _mapper.Map<CouponRequest>(coupon);
           // return new CouponRequest { ProductId = coupon.ProductId, ProductName = coupon.ProductName, Description = coupon.Description, Amount = coupon.Amount };
        }


        public override async Task<CouponRequest> CreateDiscount(CouponRequest request, ServerCallContext context)
        {
            var coupon = _mapper.Map<Coupon>(request);
            bool isSaved = await _couponRepository.CreateDiscount(coupon);
            if(isSaved)
            {
                // _logger.LogInformation("Discount is successfully created. ProductId : {productId}", coupon.ProductId);
            }
            else
            {
                throw new RpcException(new Status(StatusCode.Internal, $"Discount with ProductId={request.ProductId} is not created."));
            }
            return _mapper.Map<CouponRequest>(coupon);
        }

        public override async Task<CouponRequest> UpdateDiscount(CouponRequest request, ServerCallContext context)
        {
            var coupon = _mapper.Map<Coupon>(request);
            bool isUpdated = await _couponRepository.UpdateDiscount(coupon);
            if(isUpdated)
            {
              //  _logger.LogInformation("Discount is successfully updated. ProductId : {productId}", coupon.ProductId);
            }
            else
            {
                throw new RpcException(new Status(StatusCode.Internal, $"Discount with ProductId={request.ProductId} is not updated."));
            }
            return _mapper.Map<CouponRequest>(coupon);
        }

        public override async Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
        {
            bool isDeleted = await _couponRepository.DeleteDiscount(request.ProductId);
            if(isDeleted)
            {
                // _logger.LogInformation("Discount is successfully deleted. ProductId : {productId}", request.ProductId);
            }
            else
            {
                throw new RpcException(new Status(StatusCode.Internal, $"Discount with ProductId={request.ProductId} is not deleted."));
            }
            return new DeleteDiscountResponse()
            {
                Success = isDeleted
            };
        }

    }
}
