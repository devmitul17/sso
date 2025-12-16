
using AuthApp.Api.Models.EmailTemplate;
using AuthApp.Core.Models.ClientAuth;
using AuthApp.Core.Models.EmailTemplate;
using AuthApp.Core.Models.SystemFlag;
using AuthApp.Core.Models.User;
using AuthApp.Core.Models.UserApp;
using AuthApp.Core.Models.UserGroup;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AuthApp.Services.Interfaces;
public interface IMasterDataService
{
    #region UserApps
    #region Apps
    Task<int> AddOrUpdateUserApp(UserAppRequestModel model);
    Task<bool> DeleteUserApp(int id);
    Task<UserAppListModel> GetAllUserAppResponse(UserAppFilterModel model);
    #endregion Apps
    #region User Groups
    Task<int> AddOrUpdateUserAppGroup(UserAppGroupRequestModel model);
    Task<bool> DeleteUserAppGroup(int id);
    Task<UserAppGroupListModel> GetAllUserAppGroupResponse(UserAppGroupFilterModel model);
    Task<UserAppGroupByAppListModel> GetAllUserAppGrouplistResponse(UserAppGroupFilterModel model);
    Task<UserAppGroupRequestModel> GetUserAppGroupById(int id);
    #endregion User Groups
    #endregion UserApps
    #region Email Templates
    Task<int> AddOrUpdateEmailTemplate(EmailTemplateRequestModel model);
    Task<bool> DeleteEmailTemplate(int id);
    Task<EmailTemplateListModel> GetAllEmailTemplate(EmailTemplateFilterModel model);
    #endregion Email Templates
    #region Auth App
    Task<int> AddorUpdateAuthApp(ClientAuthAppRequestModel model);
    Task<bool> DeleteAuthApp(int id);
    Task<ClientAuthAppListModel> GetAllAuthApp(ClientAuthAppFilterModel model);
    Task<string> GetAuthAppByClientId(string clientId);
    #endregion Auth App
    #region System Flags
    Task<int> AddorUpdateSystemFlag(SystemFlagRequestModel model);
    Task<bool> DeleteSystemFlag(int id);
    Task<SystemFlagListModel> GetAllSystemFlags(SystemFlagFilterModel model);
    Task<bool> StatusChange(int id, bool status);
    Task<SystemFlagRequestModel> GetFlagDetailsByName(string flagName);
    Task<bool> CheckFlagExists(string flagName);
    Task<IEnumerable<SystemFlagRequestModel>> GetSystemFlagsByTags(IEnumerable<string> Tag);
    Task<SystemFlagRequestModel> GetSystemFlagsByTag(IEnumerable<string> Tag);
    Task<SystemFlagRequestModel> GetSystemFlagsByTag(string Tag);
    Task<IEnumerable<RoleModel>> GetRoles(bool onPriority = false);
    #endregion System Flags
}
