using Discount.GrpcApi.Models;

namespace Discount.GrpcApi.Repository
{
    public interface ICouponRepositroy
    {
        Task<Coupon> GetDiscount(string productId);
        Task<bool> CreateDiscount(Coupon coupon);
        Task<bool> UpdateDiscount(Coupon coupon);
        Task<bool> DeleteDiscount(string productId);
    }
}
