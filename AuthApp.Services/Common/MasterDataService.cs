using AuthApp.Api.Models.EmailTemplate;
using AuthApp.Core.Consts;
using AuthApp.Core.Models.ClientAuth;
using AuthApp.Core.Models.EmailTemplate;
using AuthApp.Core.Models.SystemFlag;
using AuthApp.Core.Models.User;
using AuthApp.Core.Models.UserApp;
using AuthApp.Core.Models.UserGroup;
using AuthApp.Core.Utilities.General;
using AuthApp.DBL.Stores;
using AuthApp.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Utilities.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuthApp.Services.Common
{
    public class MasterDataService : IMasterDataService
    {
        private readonly MasterDataStore _masterDataStore;
        private readonly IMapper _mapper;
        private readonly IGeneralUtilities _generalUtilities;

        public MasterDataService(MasterDataStore masterDataStore, IMapper mapper, IGeneralUtilities generalUtilities)
        {
            _masterDataStore = masterDataStore;
            _mapper = mapper;
            _generalUtilities = generalUtilities;
        }

        #region UserApps
        public async Task<int> AddOrUpdateUserApp(UserAppRequestModel model)
        {
            return await _masterDataStore.AddOrUpdateUserApp(model);
        }
        public async Task<bool> DeleteUserApp(int id)
        {
            return await _masterDataStore.DeleteUserApp(id);
        }
        public async Task<UserAppListModel> GetAllUserAppResponse(UserAppFilterModel filter)
        {
            var data = await _masterDataStore.GetAllUserAppResponse(filter);
            var totalRecords = 0;
            if (filter.Pagination != null && filter.Pagination.PageNumber > 0 && filter.Pagination.PageSize > 0)
            {
                totalRecords = data?.Count() ?? 0;
                data = data?.Skip((filter.Pagination.PageNumber - 1) * filter.Pagination.PageSize).Take(filter.Pagination.PageSize);
            }

            return new UserAppListModel
            {
                UserAppRecords = data.Select(x => _mapper.Map<UserAppRequestModel>(x)),
                TotalRecords = totalRecords
            };


        }
        public async Task<int> AddOrUpdateUserAppGroup(UserAppGroupRequestModel model)
        {
            return await _masterDataStore.AddOrUpdateUserAppGroup(model);
        }
        public async Task<bool> DeleteUserAppGroup(int id)
        {
            return await _masterDataStore.DeleteUserAppGroup(id);
        }
        public async Task<UserAppGroupListModel> GetAllUserAppGroupResponse(UserAppGroupFilterModel filter)
        {
            var data = await _masterDataStore.GetAllUserAppGroupResponse(filter);
            var totalRecords = 0;
            if (filter.Pagination != null && filter.Pagination.PageNumber > 0 && filter.Pagination.PageSize > 0)
            {
                totalRecords = data?.Count() ?? 0;
                data = data?.Skip((filter.Pagination.PageNumber - 1) * filter.Pagination.PageSize).Take(filter.Pagination.PageSize);
            }

            return new UserAppGroupListModel
            {
                UserAppGroupRecords = data.Select(x => _mapper.Map<UserAppGroupRequestModel>(x)),
                TotalRecords = totalRecords
            };

        }
        public async Task<UserAppGroupByAppListModel> GetAllUserAppGrouplistResponse(UserAppGroupFilterModel filter)
        {
            var data = await _masterDataStore.GetAllUserAppGrouplistResponse(filter);
            var totalRecords = 0;

            if (filter.Pagination != null && filter.Pagination.PageNumber > 0 && filter.Pagination.PageSize > 0)
            {
                totalRecords = data?.Count() ?? 0;
                data = data?.Skip((filter.Pagination.PageNumber - 1) * filter.Pagination.PageSize).Take(filter.Pagination.PageSize);
            }

            var groupedData = new List<UserAppGroupByAppViewModel>();

            if (data != null && data.Any())
            {
                var validData = data.Where(x => x.UserApp != null).ToList();
                groupedData = validData
                    .GroupBy(x => new { x.UserApp.Id, x.UserApp.Name })
                    .Select(group => new UserAppGroupByAppViewModel
                    {
                        Id = group.Key.Id,
                        Label = group.Key.Name,
                        Options = group.Select(item => new UserAppGroupByAppRequestModel
                        {
                            value = item.Id,
                            label = item.Name
                        }).ToList()
                    }).ToList();
            }

            return new UserAppGroupByAppListModel
            {
                UserAppGroupGroupedRecords = groupedData,
                TotalRecords = totalRecords
            };

        }
        public async Task<UserAppGroupRequestModel> GetUserAppGroupById(int id)
        {
            var data = await _masterDataStore.GetUserAppGroupById(id);
            return _mapper.Map<UserAppGroupRequestModel>(data);
        }
        #endregion UserApps
        #region Email Templates
        public async Task<int> AddOrUpdateEmailTemplate(EmailTemplateRequestModel model)
        {
            return await _masterDataStore.AddOrUpdateEmailTemplate(model);
        }
        public async Task<bool> DeleteEmailTemplate(int id)
        {
            return await _masterDataStore.DeleteEmailTemplate(id);
        }
        public async Task<EmailTemplateListModel> GetAllEmailTemplate(EmailTemplateFilterModel filter)
        {
            var data = await _masterDataStore.GetAllEmailTemplate(filter);
            var totalRecords = 0;
            if (filter.Pagination != null && filter.Pagination.PageNumber > 0 && filter.Pagination.PageSize > 0)
            {
                totalRecords = data?.Count() ?? 0;
                data = data?.Skip((filter.Pagination.PageNumber - 1) * filter.Pagination.PageSize).Take(filter.Pagination.PageSize);
            }

            return new EmailTemplateListModel
            {
                EmailTemplateRecords = data.Select(x => _mapper.Map<EmailTemplateRequestModel>(x)),
                TotalRecords = totalRecords
            };
        }
        #endregion Email Templates
        #region Auth App
        public async Task<int> AddorUpdateAuthApp(ClientAuthAppRequestModel model)
        {
            return await _masterDataStore.AddorUpdateAuthApp(model);
        }
        public async Task<bool> DeleteAuthApp(int id)
        {
            return await _masterDataStore.DeleteAuthApp(id);
        }
        public async Task<ClientAuthAppListModel> GetAllAuthApp(ClientAuthAppFilterModel filter)
        {
            var data = await _masterDataStore.GetAllAuthApp(filter);
            var totalRecords = 0;
            if (filter.Pagination != null && filter.Pagination.PageNumber > 0 && filter.Pagination.PageSize > 0)
            {
                totalRecords = data?.Count() ?? 0;
                data = data?.Skip((filter.Pagination.PageNumber - 1) * filter.Pagination.PageSize).Take(filter.Pagination.PageSize);
            }

            return new ClientAuthAppListModel
            {
                ClientAuthAppRecords = data.Select(x => _mapper.Map<ClientAuthAppRequestModel>(x)),
                TotalRecords = totalRecords
            };
        }
        
        public async Task<string> GetAuthAppByClientId(string clientId)
        {
            return await _masterDataStore.GetAuthAppReturnURLByClientId(clientId);
        }
        #endregion Auth App
        #region System Flags
        public async Task<int> AddorUpdateSystemFlag(SystemFlagRequestModel model)
        {
            return await _masterDataStore.AddorUpdateSystemFlag(model);
        }
        public async Task<bool> DeleteSystemFlag(int id)
        {
            return await _masterDataStore.DeleteSystemFlag(id);
        }
        public async Task<SystemFlagListModel> GetAllSystemFlags(SystemFlagFilterModel filter)
        {
            var data = await _masterDataStore.GetAllSystemFlags(filter);
            var totalRecords = 0;
            if (filter.Pagination != null && filter.Pagination.PageNumber > 0 && filter.Pagination.PageSize > 0)
            {
                totalRecords = data?.Count() ?? 0;
                data = data?.Skip((filter.Pagination.PageNumber - 1) * filter.Pagination.PageSize).Take(filter.Pagination.PageSize);
            }

            return new SystemFlagListModel
            {
                SystemFlagRecords = data.Select(x => _mapper.Map<SystemFlagRequestModel>(x)),
                TotalRecords = totalRecords
            };
        }
        public async Task<SystemFlagRequestModel> GetFlagDetailsByName(string flagName)
        {
            var data = await _masterDataStore.GetFlagDetailsByName(flagName);
            return _mapper.Map<SystemFlagRequestModel>(data);
        }
        public async Task<bool> CheckFlagExists(string flagName)
        {
            return await _masterDataStore.CheckFlagExists(flagName);
        }
        public async Task<bool> StatusChange(int id, bool status)
        {
            return await _masterDataStore.StatusChange(id, status);
        }
        public async Task<IEnumerable<SystemFlagRequestModel>> GetSystemFlagsByTags(IEnumerable<string> Tag)
        {
            var data = await _masterDataStore.GetSystemFlagsByTags(Tag);
            return data.Select(x => _mapper.Map<SystemFlagRequestModel>(x));
        }
        public async Task<SystemFlagRequestModel> GetSystemFlagsByTag(IEnumerable<string> Tag)
        {
            var data = await _masterDataStore.GetSystemFlagsByTags(Tag);
            return _mapper.Map<SystemFlagRequestModel>(data);
        }
        public async Task<SystemFlagRequestModel> GetSystemFlagsByTag(string Tag)
        {
            var data = await _masterDataStore.GetSystemFlagsByTag(Tag);
            return _mapper.Map<SystemFlagRequestModel>(data);
        }
        #endregion System Flags
        public async Task<IEnumerable<RoleModel>> GetRoles(bool onPriority = false)
        {
            var data = await _masterDataStore.RoleTypes(onPriority);
            return data.Select(x => _mapper.Map<RoleModel>(x));
        }
    }
}

