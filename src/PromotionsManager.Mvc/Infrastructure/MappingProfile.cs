using AutoMapper;
using PromotionsManager.BL.Models;
using PromotionsManager.Mvc.Models;

namespace PromotionsManager.Mvc.Infrastructure;

/// <summary>
/// Відповідності між DTO бізнес-логіки (<c>PromotionInfo</c> тощо) і моделями представлення (View Models).
/// </summary>
public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<PromotionInfo, PromotionListItemViewModel>()
            .ForMember(d => d.StatusText, o => o.MapFrom(s => StatusPresentation.Text(s.Status)))
            .ForMember(d => d.StatusCss, o => o.MapFrom(s => StatusPresentation.Css(s.Status)));

        CreateMap<PromotionInfo, PromotionFormViewModel>();

        CreateMap<PromotionProductInfo, PromotionProductViewModel>();

        CreateMap<ProductInfo, ProductOptionViewModel>();
    }
}
