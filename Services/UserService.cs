using System.Text.Json;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Core.Models;
using Connect.DNN.Powershell.Data;
using Connect.DNN.Powershell.Framework;
using Microsoft.Extensions.Logging;

namespace DnnApiServer.Services
{
    public class UserService : DnnService
    {
        public UserService(ILogger<DnnService> logger, Config config) : base(logger, config)
        {
        }

        public UserRoleModel[] AddRoles(int portalId, int userId, string roles, DateTime? start = null, DateTime? end = null)
        {
            try
            {
                var site = GetSite();
                return UserCommands.AddRoles(site, portalId, userId, roles, start, end);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding roles to user: Portal={PortalId}, UserId={UserId}, Roles={Roles}", portalId, userId, roles);
                throw new Exception($"Error adding roles to user: {ex.Message}");
            }
        }

        public UserModel DeleteUser(int portalId, int userId, bool? notify = null)
        {
            try
            {
                var site = GetSite();
                return UserCommands.DeleteUser(site, portalId, userId, notify);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user: Portal={PortalId}, UserId={UserId}", portalId, userId);
                throw new Exception($"Error deleting user: {ex.Message}");
            }
        }

        public UserModel GetUser(int portalId, int? userId = null, string email = null, string username = null)
        {
            try
            {
                var site = GetSite();
                return UserCommands.GetUser(site, portalId, userId, email, username);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user: Portal={PortalId}, UserId={UserId}, Email={Email}, Username={Username}", 
                    portalId, userId, email, username);
                throw new Exception($"Error getting user: {ex.Message}");
            }
        }

        public UserModelBase[] ListUsers(int portalId, string email = null, string username = null, string role = null, int? page = null, int? max = null)
        {
            try
            {
                var site = GetSite();
                return UserCommands.ListUsers(site, portalId, email, username, role, page, max);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing users: Portal={PortalId}", portalId);
                throw new Exception($"Error listing users: {ex.Message}");
            }
        }

        public UserModel NewUser(int portalId, string email, string username, string firstname, string lastname, string password = null, bool? approved = null, bool? notify = null)
        {
            try
            {
                var site = GetSite();
                return UserCommands.NewUser(site, portalId, email, username, firstname, lastname, password, approved, notify);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user: Portal={PortalId}, Email={Email}, Username={Username}", portalId, email, username);
                throw new Exception($"Error creating user: {ex.Message}");
            }
        }

        public string ResetPassword(int portalId, int userId, bool? notify = null)
        {
            try
            {
                var site = GetSite();
                return UserCommands.ResetPassword(site, portalId, userId, notify);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password: Portal={PortalId}, UserId={UserId}", portalId, userId);
                throw new Exception($"Error resetting password: {ex.Message}");
            }
        }

        public UserModel SetUser(int portalId, int userId, string firstname, string lastname, 
            string email = null, string username = null, string displayname = null, string password = null, bool? approved = null)
        {
            try
            {
                var site = GetSite();
                return UserCommands.SetUser(site, portalId, userId, email, username, displayname, firstname, lastname, password, approved);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user: Portal={PortalId}, UserId={UserId}", portalId, userId);
                throw new Exception($"Error updating user: {ex.Message}");
            }
        }
    }
} 