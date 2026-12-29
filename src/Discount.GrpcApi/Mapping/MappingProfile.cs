using AutoMapper;
using Discount.GrpcApi.Models;
using Discount.GrpcApi.Protos;

namespace Discount.GrpcApi.Mapping
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Coupon, CouponRequest>().ReverseMap();
        }
    }
}
