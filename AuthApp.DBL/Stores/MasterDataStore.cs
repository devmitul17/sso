using AuthApp.Api.Models.EmailTemplate;
using AuthApp.Core.Consts;
using AuthApp.Core.Models.ClientAuth;
using AuthApp.Core.Models.EmailTemplate;
using AuthApp.Core.Models.SystemFlag;
using AuthApp.Core.Models.UserApp;
using AuthApp.Core.Models.UserGroup;
using AuthApp.Core.Utilities.Auth;
using AuthApp.DBL.DbContextConfiguration;
using AuthApp.DBL.Entities;
using AuthApp.DBL.Migrations;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Polly;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Transactions;

namespace AuthApp.DBL.Stores
{
    public class MasterDataStore : BaseStore
    {
        public MasterDataStore(SSODbContext dbContext, IMapper mapper, IUserContextAccessor userContextAccessor, IConfiguration configuration) : base(dbContext, mapper, userContextAccessor, configuration) { }

        #region UserApp
        public async Task<int> AddOrUpdateUserApp(UserAppRequestModel model)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.UserApps.FirstOrDefaultAsync(x => x.Id == (model.Id)) ?? new UserApp();
                data.Name = model.Name;
                data.Description = model.Description;
                data.RecordStatus = model.RecordStatus;
                _dbContext.Entry(data).State = (data.Id == 0 ? EntityState.Added : EntityState.Modified);
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return data.Id;
            }

        }
        public async Task<bool> DeleteUserApp(int id)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.UserApps.FirstOrDefaultAsync(x => x.Id == id);
                _dbContext.Remove(data);
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return true;
            }

        }
        public async Task<IEnumerable<UserApp>> GetAllUserAppResponse(UserAppFilterModel filter)
        {
            var query = _dbContext.UserApps.AsQueryable();

            if (filter != null)
            {
                if (!string.IsNullOrEmpty(filter.SearchString))
                {
                    query = query.Where(x =>
                        x.Name.Contains(filter.SearchString) ||
                        x.Description.Contains(filter.SearchString));
                }

                if (filter.Status.HasValue)
                {
                    query = query.Where(x => x.RecordStatus == filter.Status.Value);
                }
            }

            return await query
                .OrderByDescending(x => x.CreatedDateTimeUtc)
                .ThenByDescending(x => x.Id)
                .ToListAsync();

        }
        #endregion UserApp
        #region UserAppGroup
        public async Task<int> AddOrUpdateUserAppGroup(UserAppGroupRequestModel model)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.UserAppGroups.FirstOrDefaultAsync(x => x.Id == (model.Id)) ?? new UserAppGroup();
                data.Name = model.Name;
                data.UserAppId = model.UserAppId;
                data.Description = model.Description;
                data.RecordStatus = model.RecordStatus;
                _dbContext.Entry(data).State = (data.Id == 0 ? EntityState.Added : EntityState.Modified);
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return data.Id;
            }
        }
        public async Task<bool> DeleteUserAppGroup(int id)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.UserAppGroups.FirstOrDefaultAsync(x => x.Id == id);
                _dbContext.Remove(data);
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return true;
            }
        }
        public async Task<IEnumerable<UserAppGroup>> GetAllUserAppGroupResponse(UserAppGroupFilterModel filter)
        {
            return await _dbContext.UserAppGroups.Where(x => (filter == null ? true :
                                                            ((string.IsNullOrEmpty(filter.SearchString) ? true : (x.Name.Contains(filter.SearchString) || x.Description.Contains(filter.SearchString)
                                                                                                         )))))
                                                .OrderByDescending(x => x.CreatedDateTimeUtc).ThenByDescending(x => x.Id).ToListAsync();
        }
        public async Task<IEnumerable<UserAppGroup>> GetAllUserAppGrouplistResponse(UserAppGroupFilterModel filter)
        {
            return await _dbContext.UserAppGroups
                .Include(x => x.UserApp)
                .Where(x =>
                    (filter == null || (
                        (string.IsNullOrEmpty(filter.SearchString) ||
                            x.Name.Contains(filter.SearchString) ||
                            x.Description.Contains(filter.SearchString))
                        &&
                        (!filter.Status.HasValue || x.RecordStatus == filter.Status.Value)
                    ))
                )
                .OrderByDescending(x => x.CreatedDateTimeUtc)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<UserAppGroup> GetUserAppGroupById(int id)
        {
            return await _dbContext.UserAppGroups.FirstOrDefaultAsync(x => x.Id == id);
        }
        #endregion UserAppGroup
        #region EmailTemplate
        public async Task<int> AddOrUpdateEmailTemplate(EmailTemplateRequestModel model)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.EmailTemplates.FirstOrDefaultAsync(x => x.Id == (model.Id)) ?? new EmailTemplate();
                data.Type = model.Type;
                data.Subject = model.Subject;
                data.Body = model.Body;
                data.RecordStatus = model.RecordStatus;
                _dbContext.Entry(data).State = (data.Id == 0 ? EntityState.Added : EntityState.Modified);
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return data.Id;
            }

        }
        public async Task<bool> DeleteEmailTemplate(int id)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.EmailTemplates.FirstOrDefaultAsync(x => x.Id == id);
                _dbContext.Remove(data);
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return true;
            }

        }
        public async Task<IEnumerable<EmailTemplate>> GetAllEmailTemplate(EmailTemplateFilterModel filter)
        {
            return await _dbContext.EmailTemplates
                .Where(x =>
                    (filter == null || (
                        (string.IsNullOrEmpty(filter.SearchString) ||
                            x.Body.Contains(filter.SearchString) ||
                            x.Subject.Contains(filter.SearchString))
                        &&
                        (!filter.Status.HasValue || x.RecordStatus == filter.Status.Value)
                    ))
                )
                .OrderByDescending(x => x.CreatedDateTimeUtc)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }
        public async Task<EmailTemplate> GetEmailTemplateByType(int Type)
        {
            return await _dbContext.EmailTemplates.OrderByDescending(x => x.CreatedDateTimeUtc).ThenByDescending(x => x.Id).FirstOrDefaultAsync(x => x.Type == Type);
        }
        #endregion EmailTemplate
        #region ClientAuthApp
        public async Task<int> AddorUpdateAuthApp(ClientAuthAppRequestModel model)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.ClientAuthApps.FirstOrDefaultAsync(x => x.Id == (model.Id)) ?? new ClientAuthApp();
                data.ClinetId = model.ClientId;
                data.DisplayName = model.DisplayName;
                data.RedirectUri = model.RedirectUri;
                data.PostLogoutRedirectUri = model.PostLogoutRedirectUri;
                data.Description = model.Description;
                data.RecordStatus = model.RecordStatus;
                _dbContext.Entry(data).State = (data.Id == 0 ? EntityState.Added : EntityState.Modified);
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return data.Id;
            }
        }
        public async Task<bool> DeleteAuthApp(int id)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.ClientAuthApps.FirstOrDefaultAsync(x => x.Id == id);
                _dbContext.Remove(data);
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return true;
            }
        }
        public async Task<IEnumerable<ClientAuthApp>> GetAllAuthApp(ClientAuthAppFilterModel filter)
        {
            return await _dbContext.ClientAuthApps.Where(x => (filter == null ? true :
                                                            ((string.IsNullOrEmpty(filter.SearchString) ? true : (x.DisplayName.Contains(filter.SearchString))))))
                                                .OrderByDescending(x => x.CreatedDateTimeUtc).ThenByDescending(x => x.Id).ToListAsync();
        }
        public async Task<ClientAuthApp> GetAuthAppByClient(string Name)
        {
            return await _dbContext.ClientAuthApps.FirstOrDefaultAsync(x => x.ClinetId.ToLower().Contains(Name.ToLower()));
        }
        #endregion ClientAuthApp
        #region SystemFlag
        public async Task<int> AddorUpdateSystemFlag(SystemFlagRequestModel model)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.SystemFlags.FirstOrDefaultAsync(x => x.Id == (model.Id)) ?? new SystemFlag();
                data.FlagName = model.FlagName;
                data.Value = model.Value;
                data.Description = model.Description;
                data.RecordStatus = model.RecordStatus;
                //data.Tags = model.Tags;
                _dbContext.Entry(data).State = (data.Id == 0 ? EntityState.Added : EntityState.Modified);
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return data.Id;
            }
        }
        public async Task<bool> DeleteSystemFlag(int id)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.SystemFlags.FirstOrDefaultAsync(x => x.Id == id);
                _dbContext.Remove(data);
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return true;
            }
        }
        public async Task<bool> StatusChange(int id, bool status)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var data = await _dbContext.SystemFlags.FirstOrDefaultAsync(x => x.Id == id);
                if (data == null)
                {
                    return false;
                }
                data.RecordStatus = (status ? RecordStatus.Active : RecordStatus.InActive);
                _dbContext.Entry(data).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                transaction.Complete();
                return true;
            }
        }
        public async Task<IEnumerable<SystemFlag>> GetAllSystemFlags(SystemFlagFilterModel filter)
        {
            return await _dbContext.SystemFlags.Where(x => (filter == null ? true :
                                                            ((string.IsNullOrEmpty(filter.SearchString) ? true : (x.FlagName.Contains(filter.SearchString) || x.Value.Contains(filter.SearchString)
                                                                                                         || x.Description.Contains(filter.SearchString)))))) // || x.Tags.Contains(filter.SearchString)
                                                .OrderByDescending(x => x.CreatedDateTimeUtc).ThenByDescending(x => x.Id).ToListAsync();
        }
        public async Task<SystemFlag> GetFlagDetailsByName(string flagName)
        {
            return await _dbContext.SystemFlags.OrderByDescending(x => x.CreatedDateTimeUtc).ThenByDescending(x => x.Id).FirstOrDefaultAsync(x => x.FlagName == flagName);
        }
        public async Task<bool> CheckFlagExists(string flagName)
        {
            return await _dbContext.SystemFlags.AnyAsync(x => x.FlagName == flagName);
        }
        public async Task<IEnumerable<SystemFlag>> GetSystemFlagsByTags(IEnumerable<string> tags)
        {
            return await _dbContext.SystemFlags.OrderByDescending(x => x.CreatedDateTimeUtc).ThenByDescending(x => x.Id).Where(x => x.RecordStatus == RecordStatus.Active).ToListAsync(); // && ((tags != null && tags.Count() > 0) ? tags.Contains(x.Tags.ToLower()) : true)
        }
        public async Task<SystemFlag> GetSystemFlagsByTag(string tag)
        {
            return await _dbContext.SystemFlags.OrderByDescending(x => x.CreatedDateTimeUtc).ThenByDescending(x => x.Id).FirstOrDefaultAsync(x => x.RecordStatus == RecordStatus.Active); // && x.Tags.ToLower() == tag.ToLower()
        }
        #endregion SystemFlag
        #region Roles
        public async Task<IEnumerable<object>> RoleTypes(bool onPriority)
        {
            return await _dbContext.Roles.ToListAsync();
        }

        public async Task<string> GetAuthAppReturnURLByClientId(string clientId)
        {
            return await _dbContext.ClientAuthApps.Where(x => x.ClinetId.Equals(clientId, StringComparison.OrdinalIgnoreCase)).Select(x => x.RedirectUri).FirstOrDefaultAsync();
        }
        #endregion Roles
    }
}



