using System.ComponentModel;
using System.Text.Json;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Framework;
using DnnApiServer.Services;
using ModelContextProtocol.Server;
using static Connect.DNN.Powershell.Core.Commands.RoleCommands;

namespace DnnApiServer.Tools
{
    [McpServerToolType]
    public static class RoleTools
    {
        [McpServerTool]
        [Description("Delete a role")]
        public static string DeleteRole(
            RoleService roleService,
            // [Description("Portal ID")] int portalId,
            [Description("Role ID")] int roleId)
        {
            
            try
            {
                int portalId = roleService.InitializePortal();
                var data = roleService.DeleteRole(portalId, roleId);
                return data;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Get role details")]
        public static string GetRole(
            RoleService roleService,
            // [Description("Portal ID")] int portalId,
            [Description("Role ID")] int roleId)
        {            
            try
            {
                int portalId = roleService.InitializePortal();
                var data = roleService.GetRole(portalId, roleId);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("List all roles in a portal")]
        public static string ListRoles(
            RoleService roleService
            // [Description("Portal ID")] int portalId
            )
        {
            
            try
            {
                int portalId = roleService.InitializePortal();
                var data = roleService.ListRoles(portalId);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Create a new role")]
        public static string NewRole(
            RoleService roleService,
            // [Description("Portal ID")] int portalId,
            [Description("Role name")] string roleName,
            [Description("Role description")] string description = null,
            [Description("Role is public")] bool? isPublic = null,
            [Description("Auto assign role to new users")] bool? autoAssign = null,
            [Description("Role status (-1: Pending, 0: Disabled, 1: Approved)")] RoleStatus? status = null)
        {
            
            try
            {
                int portalId = roleService.InitializePortal();
                var data = roleService.NewRole(portalId, roleName, description, isPublic, autoAssign, status);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Update role settings")]
        public static string SetRole(
            RoleService roleService,
            //[Description("Portal ID")] int portalId,
            [Description("Role ID")] int roleId,
            [Description("Role name")] string roleName = null,
            [Description("Role description")] string description = null,
            [Description("Role is public")] bool? isPublic = null,
            [Description("Auto assign role to new users")] bool? autoAssign = null,
            [Description("Role status (-1: Pending, 0: Disabled, 1: Approved)")] RoleStatus? status = null)
        {
            
            try
            {
                int portalId = roleService.InitializePortal();
                var data = roleService.SetRole(portalId, roleId, roleName, description, isPublic, autoAssign, status);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
} 