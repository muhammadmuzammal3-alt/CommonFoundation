
using AutoMapper;
using CF.Auth.Api.Helpers;
using CF.Auth.Api.Models;
using CF.Auth.Api.Services.VerifyUser;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models.Privileges;
using CF.Shared.Mvc.Extensions;
using CF.Shared.Mvc.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.impl
{
    /// <summary>
    /// The auth service implementation
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;
        private readonly SignInManager<UserAuthEntity> _signInManager;
        private readonly UserManager<UserAuthEntity> _userManager;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthService> _logger;
        private readonly IRepository<UserEntity> _userRepository;
        private readonly IRepository<UserRoleEntity> _userRoleRepository;
        private readonly IRepository<UserGroupUserEntity> _userGroupUserRepository;
        private readonly CFDbContext _context;
        private readonly string _userName;
        private readonly IUserVerificationService _verifyUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthService"/> class.
        /// </summary>
        /// <param name="config">The config object to be Injected via IOC</param>
        /// <param name="signInManager">User sign in manager</param>
        /// <param name="userManager">The identity user manager.</param>
        /// <param name="context">The authorization database context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="sender">The Event Sender.</param>
        /// <param name="httpContext">The current Http context.</param>
        /// <param name="logger">Logs information and errors.</param>
        /// <param name="verifyUser">User verification service.</param>
        public AuthService(IConfiguration config,
            SignInManager<UserAuthEntity> signInManager,
            UserManager<UserAuthEntity> userManager,
            CFDbContext context,
            IMapper mapper,
            IEventSender sender,
            IHttpContextAccessor httpContext,
            ILogger<AuthService> logger,
            IUserVerificationService verifyUser)
        {
            _config = config;
            _signInManager = signInManager;
            _mapper = mapper;
            _logger = logger;
            _userManager = userManager;

            _userRepository = new GenericRepository<UserEntity>(context);
            _userRoleRepository = new GenericRepository<UserRoleEntity>(context);
            _userGroupUserRepository = new GenericRepository<UserGroupUserEntity>(context);

            ((GenericRepository<UserGroupUserEntity>)_userGroupUserRepository).AfterSave =
            ((GenericRepository<UserRoleEntity>)_userRoleRepository).AfterSave =
            ((GenericRepository<UserEntity>)_userRepository).AfterSave = 
                (logs) => sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _context = context;
            _userName = httpContext.HttpContext.GetUserName();
            _verifyUser = verifyUser;
        }

        /// <summary>
        /// Validates the user in the identity store
        /// </summary>
        /// <param name="loginModel">The loginModel.</param>
        /// <returns>Identity User</returns>
        public async Task<UserLoginResultModel> ValidateUser(LoginModel loginModel)
        {
            var loginResult = new UserLoginResultModel() { IdentityResult = IdentityResult.Failed() };
            try
            {
                // Check if user exists in active directory
                if (IsUserInActiveDirectory(loginModel.UserName)) return ValidateActiveDirectoryUser(loginModel);

                // Finding user by username from the identity store.
                var identityUser = await _userManager.FindByNameAsync(loginModel.UserName);

                // If user not found username is incorrect.
                if (identityUser == null)
                {
                    loginResult.Message = MsgKeys.InvalidLoginCredentials;
                    _logger.LogError("Unable to Login with Username {UserName} because Username is invalid", loginModel.UserName);
                }
                else
                {
                    // Check if email is confirmed
                    if (await _userManager.IsEmailConfirmedAsync(identityUser))
                    {
                        // Check if password is correct
                        var result = await _signInManager.PasswordSignInAsync(identityUser, loginModel.Password, false, lockoutOnFailure: true);
                        var user = await _userRepository.GetById(identityUser.UserId);
                        var resetPassword = user.PasswordResetTime.AddDays(_config.GetValue<int>("PasswordAuthentication:ChangePasswordAfterDays"));
                        if (result.Succeeded)
                        {
                            // Check if user is active
                            if (user.IsActive == true && user.IsLocked == false)
                            {
                               if(DateTime.UtcNow >= resetPassword)
                               {
                                    loginResult.Message = MsgKeys.PasswordResetSent;
                                    await _verifyUser.SendPasswordResetLink(user.Email);
                                    _logger.LogError("Unable to Login with Username: {UserName} because password has to be reset", loginModel.UserName);
                               }
                               else
                               {
                                    loginResult.IdentityResult = IdentityResult.Success;
                                    loginResult.User = user;
                               }
                          
                            }
                            else
                            {
                                loginResult.Message = MsgKeys.UserDeactivated;
                                _logger.LogError("Unable to Login with Username: {UserName} because user is deactivated", loginModel.UserName);
                            }
                            
                        }
                        else if (result.IsLockedOut)
                        {
                            user.IsLocked = true;
                            _userRepository.Update(user);
                            _userRepository.SaveChanges(_userName);
                            loginResult.Message = MsgKeys.UserLocked;
                            _logger.LogError("Unable to Login with Username: {UserName} because user is locked", loginModel.UserName);
                        }
                        else
                        {
                            loginResult.Message = MsgKeys.InvalidLoginCredentials;
                            _logger.LogError("Unable to Login with Username: {UserName} because of invalid password", loginModel.UserName);
                        }
                    }
                    else
                    {
                        loginResult.Message = MsgKeys.EmailNotVerified;
                        _logger.LogError("Unable to Login with Username: {UserName} because email is not verified", loginModel.UserName);
                    }
                }
            }
            catch (Exception ex)
            {
                loginResult.Message = ex.Message;
                loginResult.Error = ex;
            }
            return loginResult;
        }

        /// <summary>
        /// Validates the active directory user.
        /// </summary>
        /// <param name="loginModel">The login model.</param>
        /// <returns>An UserLoginResult.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "Will be used on windows machine")]
        private UserLoginResultModel ValidateActiveDirectoryUser(LoginModel loginModel)
        {
            var loginResult = new UserLoginResultModel() { IdentityResult = IdentityResult.Failed() };

            var contextType = GetContextType();
            var domainName = GetDomainName();

            using var adContext = new PrincipalContext(contextType, domainName);
            var result = adContext.ValidateCredentials(loginModel.UserName, loginModel.Password);
            if (result)
            {
                var userPrincipal = UserPrincipal.FindByIdentity(adContext, loginModel.UserName);
                if (userPrincipal.Enabled != null && !userPrincipal.Enabled.Value)
                {
                    loginResult.Message = MsgKeys.UserDeactivated;
                }
                else if (userPrincipal.IsAccountLockedOut())
                {
                    loginResult.Message = MsgKeys.UserLoginFailed;
                }
                else
                {
                    loginResult.IdentityResult = IdentityResult.Success;
                    loginResult.User = GetActiveDirectoryUserFromDatabase(loginModel.UserName, userPrincipal.EmailAddress);
                }
            }
            else
            {
                loginResult.Message = MsgKeys.PasswordIsIncorrect;
            }
            return loginResult;
        }

        /// <summary>
        /// Gets the active directory integration enabled or not.
        /// </summary>
        /// <returns>A bool.</returns>
        private bool GetADIntegrationEnabled()
        {
            var enabled = _config["ADIntegration"];

            if (string.IsNullOrWhiteSpace(enabled))
                return false;

            return string.Compare(enabled, "On", true) == 0;
        }

        /// <summary>
        /// Gets the active directory user from database.
        /// </summary>
        /// <param name="userName">The user name.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>A Domain.Core.Entities.User.</returns>
        private UserEntity GetActiveDirectoryUserFromDatabase(string userName, string emailAddress)
        {
            var query = _userRepository.Query(x => x.UserName.ToUpper() == userName.ToUpper());
            var result = _userRepository.Get(query);

            if (result.Count > 0) return result.List[0];

            // If user not found, create it.
            var user = new UserEntity
            {
                UserName = userName,
                Email = emailAddress
            };

            _userRepository.Insert(user);
            _userRepository.SaveChanges(_userName);

            return user;
        }

        /// <summary>
        /// Checks if the user is in active directory.
        /// </summary>
        /// <param name="userName">The user name.</param>
        /// <returns>Returns true if user is in active directory or returns false.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "Will be used on windows machine")]
        private bool IsUserInActiveDirectory(string userName)
        {
            if (!GetADIntegrationEnabled()) return false;

            var contextType = GetContextType();
            var domainName = GetDomainName();

            using var adContext = new PrincipalContext(contextType, domainName);

            var user = UserPrincipal.FindByIdentity(adContext, userName);

            return user != null;
        }

        /// <summary>
        /// Gets the domain name.
        /// </summary>
        /// <returns>A string.</returns>
        private string GetDomainName()
        {
            var domainName = _config["DomainName"];

            if (string.IsNullOrWhiteSpace(domainName))
                return Environment.UserDomainName;

            return domainName;
        }

        /// <summary>
        /// Gets the directory services context type.
        /// </summary>
        /// <returns>A ContextType.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "Will be used on windows machine")]
        private ContextType GetContextType()
        {
            var contextType = _config["DirectoryContextType"];

            if (string.IsNullOrWhiteSpace(contextType))
                return ContextType.Machine;

            return string.Compare(contextType, "Machine", true) == 0 ? ContextType.Machine : ContextType.Domain;
        }

        /// <summary>
        /// Registers the user in the identity store.
        /// </summary>
        /// <param name="registrationModel">The registrationModel to encapsulate username, password, email.</param>
        /// <returns>Identity result created by the user manager.</returns>
        public async Task<UserRegistrationResultModel> RegisterUser(UserReadModel registrationModel)
        {
            var result = new UserRegistrationResultModel() { IdentityResult = IdentityResult.Failed() };

            using (var transaction = _userRepository.GetTransaction())
            {
                try
                {
                    // Check if user with same name already exists in active directory.
                    if (IsUserInActiveDirectory(registrationModel.UserName))
                        throw new Exception(MsgKeys.UserAlreadyExists);

                    var user = _mapper.Map<UserEntity>(registrationModel);
                    _userRepository.Insert(user);
                    _userRepository.SaveChanges(_userName);
                    result.User = user;

                    // creating empty identity object to be passed to usermanager
                    var identityUser = new UserAuthEntity()
                    {
                        UserName = registrationModel.UserName,
                        Email = registrationModel.Email,
                        UserId = user.Id
                    };

                    string password = PasswordGenerator.GenerateRandomPassword();
                    result.IdentityResult = await _userManager.CreateAsync(identityUser, password);

                    if (result.IdentityResult.Succeeded)
                    {
                        // Add user roles
                        AddUserRolesAndGroups(user.Id, registrationModel.RoleIds, registrationModel.UserGroupIds);

                        // Set Default Preferences
                        await new PreferencesHelper(_context).SetDefaultAsync(user.Id, _userName);

                        // Commit transaction
                        transaction.Commit();

                        // Send Confirmation email
                        await _verifyUser.SendEmailConfirmation(identityUser);
                    }
                    else
                    {
                        transaction.Rollback();
                    }
                }
                catch (DbUpdateException)
                {
                    result.Error = new Exception(MsgKeys.UserAlreadyExists);
                    transaction.Rollback();
                }
                catch (Exception ex)
                {
                    result.Error = ex;
                    transaction.Rollback();
                }
            }

            // Create the user in the identity store
            return result;
        }

        /// <summary>
        /// Adds the user roles and user groups after removing existing roles and groups.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="roleIds">The role ids.</param>
        /// <param name="userGroupIds">The user group ids.</param>
        private void AddUserRolesAndGroups(int userId, List<int> roleIds, List<int> userGroupIds)
        {
            // Add Roles
            _userRoleRepository.Delete(x => x.UserId == userId);

            if (roleIds != null && roleIds.Count > 0)
                foreach (int roleId in roleIds.Distinct().OrderBy(x => x))
                    _userRoleRepository.Insert(new UserRoleEntity { UserId = userId, RoleId = roleId });

            _userRoleRepository.SaveChanges(_userName);

            // Add Groups
            _userGroupUserRepository.Delete(x => x.UserId == userId);

            if (userGroupIds != null && userGroupIds.Count > 0)
                foreach (int userGroupId in userGroupIds.Distinct().OrderBy(x => x))
                    _userGroupUserRepository.Insert(new UserGroupUserEntity { UserId = userId, UserGroupId = userGroupId });

            _userGroupUserRepository.SaveChanges(_userName);
        }

        /// <summary>
        /// Registers the user in the identity store.
        /// </summary>
        /// <param name="model">The user read model to update user.</param>
        /// <returns>Identity result created by the user manager.</returns>
        public async Task<UserRegistrationResultModel> UpdateUser(UserReadModel model)
        {
            var result = new UserRegistrationResultModel() { IdentityResult = IdentityResult.Failed() };
            using (var transaction = _userRepository.GetTransaction())
            {
                try
                {
                    string oldEmail;

                    var identityUser = await _context.UserAuth.FirstOrDefaultAsync(_ => _.UserId == model.Id);
                    if (identityUser != null)
                    {
                        // Save old email to check if email is changed or not
                        oldEmail = identityUser.Email;

                        // Change username
                        identityUser.UserName = model.UserName;

                        // Check if email changed and needs to be confirmed
                        if (string.Compare(oldEmail, model.Email, true) != 0)
                        {
                            // Change email
                            identityUser.Email = model.Email;

                            // If email changed force re-confirmation
                            identityUser.EmailConfirmed = false;
                        }

                        // Update identity user
                        result.IdentityResult = await _userManager.UpdateAsync(identityUser);
                    }
                    else if (IsUserInActiveDirectory(model.UserName))
                    {
                        result.IdentityResult = IdentityResult.Success;
                        oldEmail = model.Email;
                    }
                    else
                        throw new Exception(MsgKeys.ObjectNotExists);

                    if (result.IdentityResult.Succeeded)
                    {
                        var user = _mapper.Map<Domain.Core.Entities.UserEntity>(model);
                        _userRepository.Update(user);
                        _userRepository.SaveChanges(_userName);
                        result.User = user;

                        // Add user roles
                        AddUserRolesAndGroups(user.Id, model.RoleIds, model.UserGroupIds);

                        // commit transaction
                        transaction.Commit();

                        // Check if email changed and needs to be confirmed
                        if (string.Compare(oldEmail, model.Email, true) != 0)
                            await _verifyUser.SendEmailConfirmation(identityUser);
                    }
                    else
                    {
                        // rollback transaction
                        transaction.Rollback();
                    }
                }
                catch (DbUpdateException)
                {
                    result.Error = new Exception(MsgKeys.UserAlreadyExists);
                    transaction.Rollback();
                }
                catch (Exception e)
                {
                    result.Error = e;
                    transaction.Rollback();
                }
            }
            return result;
        }

        /// <summary>
        /// Updates the user credentials.
        /// </summary>
        /// <param name="model">The user credentials model.</param>
        /// <returns>User registration result.</returns>
        public async Task<UserRegistrationResultModel> UpdateUserCredentials(UserCredentialsModel model)
        {
            var result = new UserRegistrationResultModel() { IdentityResult = IdentityResult.Failed() };
            try
            {
                var identityUser = await _context.UserAuth.FirstOrDefaultAsync(_ => _.UserId == model.Id && 
                                                                                    _.NormalizedUserName == model.UserName.ToUpper());

                if (identityUser != null)
                {
                    // Validate password
                    var pwdValidator = _userManager.PasswordValidators.FirstOrDefault();
                    if (pwdValidator != null)
                    {
                        result.IdentityResult = await pwdValidator.ValidateAsync(_userManager, identityUser, model.Password);
                        if (result.IdentityResult.Succeeded)
                        {
                            // Change password
                            identityUser.PasswordHash = _userManager.PasswordHasher.HashPassword(identityUser, model.Password);

                            // Update identity user
                            result.IdentityResult = await _userManager.UpdateAsync(identityUser);

                            var user = _userRepository.Query(x => x.Id == model.Id).FirstOrDefault();
                            user.PasswordResetTime = DateTime.UtcNow;
                            _userRepository.SaveChanges(_userName);
                        }
                    }
                }
                else
                {
                    throw new Exception(MsgKeys.ObjectNotExists);
                }
            }
            catch (Exception e)
            {
                result.Error = e;
            }
            return result;
        }
    }
}
