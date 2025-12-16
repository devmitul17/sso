using AuthApp.Core.Consts;
using AuthApp.Core.Exstensions;
using AuthApp.Core.Models.User;
using AuthApp.Core.Utilities.Auth;
using AuthApp.Core.Utilities.General;
using AuthApp.DBL.DbContextConfiguration;
using AuthApp.DBL.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace AuthApp.DBL.Stores;
/// <summary>
/// UserStore class for managing user-related operations.
/// </summary>
public class UserStore : BaseStore
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly IEmailSender _emailSender;
    private readonly IGeneralUtilities _generalUtilities;

    public UserStore(SSODbContext dbContext, IMapper mapper,
            IEmailSender emailService, IUserContextAccessor userContextAccessor, IConfiguration configuration,
            UserManager<User> userManager, RoleManager<Role> roleManager, IGeneralUtilities generalUtilities
    ) : base(dbContext, mapper, userContextAccessor, configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _emailSender = emailService;
        _generalUtilities = generalUtilities;
    }
    /// <summary>
    /// Updates the password for a user given their user ID, password hash, and password salt.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="passwordHash"></param>
    /// <param name="passwordSalt"></param>
    /// <returns></returns>
    public async Task UpdatePasswordAsync(int userId, string passwordHash, byte[] passwordSalt)
    {
        var currentUser = await _dbContext.Users.FirstOrDefaultAsync();
        if (currentUser != null)
        {
            _dbContext.Users.Update(currentUser);
            await _dbContext.SaveChangesAsync();
        }
    }
    /// <summary>
    /// Gets the user by their user ID.
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public async Task<User> GetUserByUserId(string userId)
    {
        return await _dbContext.Users.Include(x => x.UserDetails).FirstOrDefaultAsync(x => x.Id == userId);
    }
    /// <summary>
    /// Gets the user by their email address.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public async Task<User> GetUserByEmailAddress(string email)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == email);
    }
    /// <summary>
    /// Checks if a user with the given email exists.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public async Task<bool> HasUser(string email)
    {
        return await _dbContext.Users.AnyAsync(x => x.Email == email);
    }
    /// <summary>
    /// Adds or updates a user registration. If the user exists, it updates their details; otherwise, it creates a new user.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public async Task<Guid?> AddorUpdateUserRegistration(UserRegistrationModel model)
    {
        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            Guid? returnId = null;
            var userDetails = _mapper.Map<UserDetail>(model);
            var identityUser = _mapper.Map<User>(model);

            var existingUser = await _userManager.FindByIdAsync(model.Id.ToString());
            var role = await _roleManager.FindByIdAsync(model.RoleId);

            var appIds = model.UserAppId?.Distinct().ToList() ?? new();
            var groupIds = model.UserAppGroupId?.Distinct().ToList() ?? new();

            if (existingUser != null)
            {
                // Update User
                _mapper.Map(model, existingUser);
                await _userManager.UpdateAsync(existingUser);
                returnId = Guid.Parse(existingUser.Id);

                // Update or Add UserDetail
                var existingDetail = await _dbContext.UserDetails.FirstOrDefaultAsync(d => d.UserId == existingUser.Id);
                if (existingDetail != null)
                {
                    _mapper.Map(model, existingDetail);
                    _dbContext.UserDetails.Update(existingDetail);
                }
                else
                {
                    userDetails.Id = Guid.NewGuid();
                    userDetails.UserId = existingUser.Id;
                    await _dbContext.UserDetails.AddAsync(userDetails);
                }

                // Update Roles
                var currentRoles = await _userManager.GetRolesAsync(existingUser);
                await _userManager.RemoveFromRolesAsync(existingUser, currentRoles);
                if (role != null)
                    await _userManager.AddToRoleAsync(existingUser, role.Name);

                // Sync UserInApps
                await SyncUserApps(existingUser.Id, appIds);
                // Sync UserInGroups
                await SyncUserGroups(existingUser.Id, groupIds);
            }
            else
            {
                // Create New User
                identityUser.Id = Guid.NewGuid().ToString();
                string password = _generalUtilities.GenerateRandomString(12);
                var createResult = await _userManager.CreateAsync(identityUser, password);
                if (!createResult.Succeeded)
                    return null;

                if (role != null)
                    await _userManager.AddToRoleAsync(identityUser, role.Name);

                // Add UserDetail
                userDetails.Id = Guid.NewGuid();
                userDetails.UserId = identityUser.Id;
                await _dbContext.UserDetails.AddAsync(userDetails);

                if (role.Name != RoleTypes.Admin.GetEnumDescriptionAttribute())
                {
                    // Add UserInApps
                    var newApps = appIds.Select(id => new UserInApp { UserId = identityUser.Id, UserAppId = id });
                    await _dbContext.UserInApps.AddRangeAsync(newApps);

                    // Add UserInGroups
                    var newGroups = groupIds.Select(id => new UserInGroup { UserId = identityUser.Id, UserAppGroupId = id });
                    await _dbContext.UserInGroups.AddRangeAsync(newGroups);
                }

                returnId = Guid.Parse(userDetails.UserId);
            }

            await _dbContext.SaveChangesAsync();
            transaction.Complete();

            return returnId;
        }
    }
    /// <summary>
    /// Synchronizes the user's applications by adding new ones and removing those that are no longer associated.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="newAppIds"></param>
    /// <returns></returns>
    private async Task SyncUserApps(string userId, List<int> newAppIds)
    {
        var existingApps = await _dbContext.UserInApps.Where(x => x.UserId == userId).ToListAsync();

        if (existingApps != null && existingApps.Count > 0)
        {
            var toRemove = existingApps.Where(x => !newAppIds.Contains(x.UserAppId)).ToList();
            if (toRemove.Any()) _dbContext.UserInApps.RemoveRange(toRemove);
        }

        var toAdd = newAppIds.Where(id => !existingApps.Any(x => x.UserAppId == id))
                             .Select(id => new UserInApp { UserId = userId, UserAppId = id });
        if (toAdd.Any()) await _dbContext.UserInApps.AddRangeAsync(toAdd);
    }
    /// <summary>
    /// Synchronizes the user's groups by adding new ones and removing those that are no longer associated.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="newGroupIds"></param>
    /// <returns></returns>
    private async Task SyncUserGroups(string userId, List<int> newGroupIds)
    {
        var existingGroups = await _dbContext.UserInGroups.Where(x => x.UserId == userId).ToListAsync();
        if (existingGroups != null && existingGroups.Count > 0)
        {
            var toRemove = existingGroups.Where(x => !newGroupIds.Contains(x.UserAppGroupId)).ToList();
            if (toRemove.Any()) _dbContext.UserInGroups.RemoveRange(toRemove);
        }

        var toAdd = newGroupIds.Where(id => !existingGroups.Any(x => x.UserAppGroupId == id))
                               .Select(id => new UserInGroup { UserId = userId, UserAppGroupId = id });
        if (toAdd.Any()) await _dbContext.UserInGroups.AddRangeAsync(toAdd);
    }
    /// <summary>
    /// Soft deletes a user detail by setting its RecordStatus to InActive.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<bool> DeleteUserDetail(Guid id)
    {
        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            var userDetail = await _dbContext.UserDetails.FirstOrDefaultAsync(ud => ud.UserId == id.ToString());

            if (userDetail == null)
                return false;

            userDetail.RecordStatus = RecordStatus.InActive;
            _dbContext.UserDetails.Update(userDetail);

            await _dbContext.SaveChangesAsync();
            transaction.Complete();
            return true;
        }

    }
    /// <summary>
    /// Removes a user and all associated data from the system.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<bool> RemoveUserDetail(Guid id)
    {
        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return false;

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Any())
                await _userManager.RemoveFromRolesAsync(user, roles);

            var claims = await _userManager.GetClaimsAsync(user);
            foreach (var claim in claims)
                await _userManager.RemoveClaimAsync(user, claim);

            var logins = await _userManager.GetLoginsAsync(user);
            foreach (var login in logins)
                await _userManager.RemoveLoginAsync(user, login.LoginProvider, login.ProviderKey);

            if (user.UserDetails != null)
                _dbContext.UserDetails.Remove(user.UserDetails);
            if (user.UserInApps.Any())
                _dbContext.UserInApps.RemoveRange(user.UserInApps);
            if (user.UserInGroups.Any())
                _dbContext.UserInGroups.RemoveRange(user.UserInGroups);
            await _dbContext.SaveChangesAsync();

            await _userManager.DeleteAsync(user);

            transaction.Complete();
            return true;
        }
    }
    /// <summary>
    /// Gets a single user detail based on the provided ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<User> GetUserDetails(Guid id)
    {
        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            var user = await _dbContext.Users
                                        .Include(u => u.UserDetails)
                                        .Include(u => u.UserInApps)
                                        .Include(u => u.UserInGroups)
                                        .Include(u => u.UserRoles).ThenInclude(x => x.Role)
                                .FirstOrDefaultAsync(u => u.Id == id.ToString());
            transaction.Complete();
            return user;
        }
    }
    /// <summary>
    /// Gets all user details based on the provided filter criteria.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    public async Task<IEnumerable<User>> GetAllUserDetails(UserDetailFilterModel filter)
    {
        var query = _dbContext.Users.AsNoTracking()
                            .Include(u => u.UserDetails)
                            .Include(x => x.UserRoles).ThenInclude(x => x.Role)
                            .Include(x => x.UserInApps).ThenInclude(x => x.UserApps)
                            .Include(x => x.UserInGroups).ThenInclude(ug => ug.UserAppGroups)
                            .AsQueryable();

        var id = _userContextAccessor.UserId;
        var roles = _userContextAccessor?.UserRole?.GetEnumDescriptionAttribute();

        string search = string.IsNullOrWhiteSpace(filter?.SearchString) ? string.Empty : filter.SearchString.Trim();

        query = query.Where(x => !filter.Status.HasValue || x.UserDetails.RecordStatus == filter.Status);
        // EmailConfirm filter
        if (filter.EmailConfirm != EmailConfirm.All)
        {
            bool isConfirmed = filter.EmailConfirm == EmailConfirm.Confirmed;
            query = query.Where(x => x.EmailConfirmed == isConfirmed);
        }
        // Apply role-based filtering
        if (roles.Contains(RoleTypes.SuperAdmin.GetEnumDescriptionAttribute()))
        {
            // SuperAdmin can see all users
            query = query.Where(x => x.Id != id && (string.IsNullOrWhiteSpace(search) || x.UserName.Contains(search) || x.Email.Contains(search) || x.UserDetails.FullName.Contains(search)));
        }
        else if (roles.Contains(RoleTypes.Admin.GetEnumDescriptionAttribute()))
        {
            // Admin can see users but not system-wide configurations
            query = query.Where(x => x.UserRoles.Any(r => r.Role.Name != RoleTypes.SuperAdmin.GetEnumDescriptionAttribute())
                                        && x.Id != id
                                        && (string.IsNullOrWhiteSpace(search)
                                            || x.UserName.Contains(search)
                                            || x.Email.Contains(search)));
        }
        else
        {
            // Users can only see their own data
            query = query.Where(x => x.Id == id);
        }

        return await query.OrderByDescending(x => x.Id).ToListAsync();
    }
    /// <summary>
    /// Gets the application groups associated with a user by their ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<IEnumerable<UserAppGroup>> GetUserAppGroupsAsync(string id)
    {
        return await _dbContext.UserAppGroups.Include(x => x.UserInGroups).Where((g => g.UserInGroups.Any(ug => ug.UserId == id))).ToListAsync();
    }
    /// <summary>
    /// Gets the application names associated with a user by their ID.
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public async Task<IEnumerable<string>> GetUseAppsByUserId(string userId)
    {
        return await _dbContext.UserInApps.Include(x => x.UserApps).Where(x => x.UserId == userId).Select(x => x.UserApps.Name).ToListAsync();
    }
}
