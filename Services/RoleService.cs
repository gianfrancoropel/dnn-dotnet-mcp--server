using System.Text.Json;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Core.Models;
using Connect.DNN.Powershell.Data;
using Connect.DNN.Powershell.Framework;
using Microsoft.Extensions.Logging;
using static Connect.DNN.Powershell.Core.Commands.RoleCommands;

namespace DnnApiServer.Services
{
    public class RoleService : DnnService
    {
        public RoleService(ILogger<DnnService> logger, Config config) : base(logger, config)
        {
        }

        public string DeleteRole(int portalId, int roleId)
        {
            try
            {
                var site = GetSite();
                return RoleCommands.DeleteRole(site, portalId, roleId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting role: Portal={PortalId}, RoleId={RoleId}", portalId, roleId);
                throw new Exception($"Error deleting role: {ex.Message}");
            }
        }

        public RoleModel GetRole(int portalId, int roleId)
        {
            try
            {
                var site = GetSite();
                return RoleCommands.GetRole(site, portalId, roleId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting role: Portal={PortalId}, RoleId={RoleId}", portalId, roleId);
                throw new Exception($"Error getting role: {ex.Message}");
            }
        }

        public RoleModelBase[] ListRoles(int portalId)
        {
            try
            {
                var site = GetSite();
                return RoleCommands.ListRoles(site, portalId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing roles: Portal={PortalId}", portalId);
                throw new Exception($"Error listing roles: {ex.Message}");
            }
        }

        public RoleModel NewRole(int portalId, string roleName, string description, bool? isPublic, bool? autoAssign, RoleStatus? status)
        {
            try
            {
                var site = GetSite();
                return RoleCommands.NewRole(site, portalId, roleName, description, isPublic, autoAssign, status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating role: Portal={PortalId}, RoleName={RoleName}", portalId, roleName);
                throw new Exception($"Error creating role: {ex.Message}");
            }
        }

        public RoleModel SetRole(int portalId, int roleId, string roleName, string description, bool? isPublic, bool? autoAssign, RoleStatus? status)
        {
            try
            {
                var site = GetSite();
                return RoleCommands.SetRole(site, portalId, roleId, roleName, description, isPublic, autoAssign, status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating role: Portal={PortalId}, RoleId={RoleId}", portalId, roleId);
                throw new Exception($"Error updating role: {ex.Message}");
            }
        }
    }
} 