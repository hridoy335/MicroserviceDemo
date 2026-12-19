using Discount.GrpcApi.Protos;

namespace Basket.API.GrpcServices
{
    public class DiscountGrpcService
    {
        public readonly DiscountProtoService.DiscountProtoServiceClient _discountProtoServiceClient;

        public DiscountGrpcService(DiscountProtoService.DiscountProtoServiceClient discountProtoServiceClient)
        {
            _discountProtoServiceClient = discountProtoServiceClient;
        }

        public async Task<CouponRequest> GetDiscount(string productId)
        {
            var request = new GetDiscountRequest { ProductId = productId };
            return await _discountProtoServiceClient.GetDiscountAsync(request);
        }
    }
}
