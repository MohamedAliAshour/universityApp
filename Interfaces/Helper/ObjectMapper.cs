using AutoMapper;
using Entities.Models;
using Interfaces.ViewModels.FilesVM;
using Interfaces.ViewModels.GradVM;
using Interfaces.ViewModels.MaterialVM;
using Interfaces.ViewModels.SemesterVM;
using Interfaces.ViewModels.SpecializationVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Helpers
{
    public class ObjectMapper
    {
        private static readonly Lazy<IMapper> Lazy = new Lazy<IMapper>(() =>
        {
            var config = new MapperConfiguration(cfg =>
            {
                // This line ensures that internal properties are also mapped over.
                cfg.ShouldMapProperty = p => p.GetMethod.IsPublic || p.GetMethod.IsAssembly;
                cfg.AddProfile<mapperProfile>();
            });
            var mapper = config.CreateMapper();
            return mapper;
        });

        public static IMapper Mapper => Lazy.Value;
    }

    public class mapperProfile : Profile
    {

        public mapperProfile()
        {

            //CreateMap<decimal, decimal>().ConvertUsing(x => Math.Round(x, 5));

            #region Files
            CreateMap<Files, GetFilesViewModel>()
                 .ForMember(dest => dest.Material, opt => opt.MapFrom(src => src.Material))
                .ReverseMap();
            CreateMap<Files, GetFilessWithPaginationViewModel>().ReverseMap();
            CreateMap<Files, SaveFilesViewModel>().ReverseMap();
            #endregion

            #region Grad
            CreateMap<Grad, GetGradViewModel>()
                 .ForMember(dest => dest.Materials, opt => opt.MapFrom(src => src.Material))
                .ReverseMap();
            CreateMap<Grad, GetGradsWithPaginationViewModel>().ReverseMap();
            CreateMap<Grad, SaveGradViewModel>().ReverseMap();
            #endregion

            #region Material
            CreateMap<Material, GetMaterialViewModel>()
                 .ForMember(dest => dest.Files, opt => opt.MapFrom(src => src.Files))
                 .ForMember(dest => dest.Grad, opt => opt.MapFrom(src => src.Grad))
                 .ForMember(dest => dest.Semester, opt => opt.MapFrom(src => src.Semester))
                 .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Specialization))
                .ReverseMap();
            CreateMap<Material, GetMaterialsWithPaginationViewModel>().ReverseMap();
            CreateMap<Material, SaveMaterialViewModel>().ReverseMap();
            #endregion

            #region Semester
            CreateMap<Semester, GetSemesterViewModel>()
                 .ForMember(dest => dest.Materials, opt => opt.MapFrom(src => src.Material))
                .ReverseMap();
            CreateMap<Semester, GetSemestersWithPaginationViewModel>().ReverseMap();
            CreateMap<Semester, SaveSemesterViewModel>().ReverseMap();
            #endregion

            #region Specialization
            CreateMap<Specialization, GetSpecializationViewModel>()
                 .ForMember(dest => dest.Materials, opt => opt.MapFrom(src => src.Material))
                .ReverseMap();
            CreateMap<Specialization, GetSpecializationsWithPaginationViewModel>().ReverseMap();
            CreateMap<Specialization, SaveSpecializationViewModel>().ReverseMap();
            #endregion

           
        }
    }
}
