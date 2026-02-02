using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Client.Library.Entities
{
    public abstract class EntityModel<TModel, TViewModel> : EntityClass
        where TModel : class
        where TViewModel : EntityClass
    {
        //public static TModel MaptoModel(TViewModel vm)
        //{
        //    Mapper.CreateMap<TViewModel, TModel>();
        //    return Mapper.Map<TViewModel, TModel>(vm);
        //}
        //public static TViewModel MaptoViewModel(TModel m)
        //{
        //    Mapper.CreateMap<TModel, TViewModel>();
        //    return Mapper.Map<TModel, TViewModel>(m);
        //}
        //public static TModel MaptoExistModel(TViewModel vm, TModel m)
        //{
        //    Mapper.CreateMap<TViewModel, TModel>();
        //    return Mapper.Map<TViewModel, TModel>(vm,m);
        //}
        //public static TViewModel MaptoExistViewModel(TModel m,TViewModel vm)
        //{
        //    Mapper.CreateMap<TModel, TViewModel>();
        //    return Mapper.Map<TModel, TViewModel>(m,vm);
        //}
        //public static IEnumerable<TViewModel> MaptoExistsModel(IEnumerable<TModel> vm)
        //{
        //    Mapper.CreateMap<IEnumerable<TModel>, IEnumerable<TViewModel>>();
        //    return Mapper.Map<IEnumerable<TModel>, IEnumerable<TViewModel>>(vm);
        //}
        //public static IEnumerable<RegisterViewModel> MapToStoredProc(IEnumerable<sp_Get_Users> vm)
        //{
        //    Mapper.CreateMap<sp_Get_Users, RegisterViewModel>()
        //    //.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
        //    //.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
        //    .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
        //    .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
        //    .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.EmailAddress))
        //    .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate))
        //    .ForMember(dest => dest.IsDisabled, opt => opt.MapFrom(src => src.IsDisabled));
        //    return Mapper.Map<IEnumerable<sp_Get_Users>, IEnumerable<RegisterViewModel>>(vm);
        //}
    }
}

