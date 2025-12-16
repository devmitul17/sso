using AuthApp.Api.Models.EmailTemplate;
using AuthApp.Core.Consts;
using AuthApp.Core.Models.ClientAuth;
using AuthApp.Core.Models.SystemFlag;
using AuthApp.Core.Models.User;
using AuthApp.Core.Models.UserApp;
using AuthApp.Core.Models.UserGroup;
using AuthApp.DBL.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AuthApp.Services.Mapper
{
    public class ServicesMapperProfile : Profile
    {
        public ServicesMapperProfile()
        {
            CreateCommonMapping();
            CreateUserMapping();
        }
        private void CreateUserMapping()
        {
            CreateMap<ResetPasswordModel, User>();
            CreateMap<UserRegistrationModel, UserInApp>()
                    .ForMember(dest => dest.Id, opt => opt.Ignore())
                    .ForMember(dest => dest.Users, opt => opt.Ignore())
                    .ForMember(dest => dest.UserApps, opt => opt.Ignore());
            CreateMap<UserRegistrationModel, UserInGroup>()
                    .ForMember(dest => dest.Id, opt => opt.Ignore())
                    .ForMember(dest => dest.Users, opt => opt.Ignore())
                    .ForMember(dest => dest.UserAppGroups, opt => opt.Ignore());
            CreateMap<UserResponseModel, User>()
                    .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));
            CreateMap<UserRegistrationModel, UserDetail>()
                    .BeforeMap((src, dest) =>
                    {
                        var parts = src.UserName?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();
                        dest.FirstName = parts.Length > 0 ? parts[0] : null;
                        dest.MiddleName = parts.Length > 2 ? string.Join(" ", parts.Skip(1).Take(parts.Length - 2)) : null;
                        dest.LastName = parts.Length > 1 ? parts[^1] : null;
                    })
                    .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.UserName))
                    .ForMember(dest => dest.FirstName, opt => opt.Ignore())
                    .ForMember(dest => dest.MiddleName, opt => opt.Ignore())
                    .ForMember(dest => dest.LastName, opt => opt.Ignore())
                    .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<UserRegistrationModel, User>()
                    .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email)).ReverseMap();
            CreateMap<User, UserResponseModel>()
                    .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                    .ForMember(dest => dest.RecordStatus, opt => opt.MapFrom(src => src.UserDetails.RecordStatus))
                    .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.UserRoles!.FirstOrDefault()!.Role))
                    .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.UserDetails!.FullName))
                    .ForMember(dest => dest.UserAppIds, opt => opt.MapFrom(src => src.UserInApps.Any() ? src.UserInApps.Select(ua => ua.UserAppId) : null))
                    .ForMember(dest => dest.UserAppGroupIds, opt => opt.MapFrom(src => src.UserInGroups.Any() ? src.UserInGroups.Select(ug => ug.UserAppGroupId) : null))
                    .ForMember(dest => dest.Apps, opt => opt.MapFrom(src =>
                        (src.UserInApps != null && src.UserInApps.Any() && src.UserInGroups != null)
                            ? src.UserInApps
                                .Where(ua => ua.UserApps != null)
                                .GroupBy(ua => new { ua.UserApps.Id, ua.UserApps.Name })
                                .Select(g => new UserAppModel
                                {
                                    App = g.Key.Name,
                                    Groups = src.UserInGroups
                                        .Where(ug => ug.UserAppGroups != null && ug.UserAppGroups.UserAppId == g.Key.Id)
                                        .Select(ug => ug.UserAppGroups.Name)
                                        .Distinct()
                                        .ToList()
                                }).ToList()
                            : new List<UserAppModel>()
                    ));
            #region Import mapping
            CreateMap<UserRegistrationCsvModel, UserRegistrationModel>()
                    .ForMember(dest => dest.UserAppId,
                        opt => opt.MapFrom(src =>
                            string.IsNullOrWhiteSpace(src.UserAppId)
                                ? Enumerable.Empty<int>()
                                : src.UserAppId.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                 .Select(s => int.Parse(s.Trim()))))
                    .ForMember(dest => dest.UserAppGroupId,
                        opt => opt.MapFrom(src =>
                            string.IsNullOrWhiteSpace(src.UserAppGroupId)
                                ? Enumerable.Empty<int>()
                                : src.UserAppGroupId.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                    .Select(s => int.Parse(s.Trim()))))
                    .ForMember(dest => dest.RecordStatus,
                        opt => opt.MapFrom(src => RecordStatus.Active));
            #endregion Import mapping
        }
        private void CreateCommonMapping()
        {
            CreateMap<UserAppRequestModel, UserApp>().ReverseMap();
            CreateMap<UserAppGroupRequestModel, UserAppGroup>().ReverseMap();
            CreateMap<UserAppGroup, UserAppGroupResponseModel>()
                    .ForMember(dest => dest.UserApps, opt => opt.MapFrom(src => src.UserApp));
            CreateMap<EmailTemplateRequestModel, EmailTemplate>().ReverseMap();
            CreateMap<SystemFlagRequestModel, SystemFlag>().ReverseMap();
            CreateMap<IdentityRole, RoleModel>();
            CreateMap<Role, RoleModel>().ReverseMap();
            CreateMap<ClientAuthApp, ClientAuthAppRequestModel>().ReverseMap();
        }

    }
}
