using System.ComponentModel;
using System.Text.Json;
using Connect.DNN.Powershell.Common;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Framework;
using DnnApiServer.Services;
using ModelContextProtocol.Server;

namespace DnnApiServer.Tools
{
    [McpServerToolType]
    public static class UserTools
    {
        [McpServerTool]
        [Description("Add roles to a user")]
        public static string AddRoles(
            UserService userService,
            // [Description("Portal ID")] int portalId,
            [Description("User ID")] int userId,
            [Description("Comma-separated list of roles")] string roles,
            [Description("Role start date (YYYY-MM-DD)")] string start = null,
            [Description("Role end date (YYYY-MM-DD)")] string end = null)
        {
            
            try
            {
                int portalId = userService.InitializePortal();
                DateTime? startDate = string.IsNullOrEmpty(start.CheckNullString()) ? null : DateTime.Parse(start);
                DateTime? endDate = string.IsNullOrEmpty(end.CheckNullString()) ? null : DateTime.Parse(end);
                
                var data = userService.AddRoles(portalId, userId, roles, startDate, endDate);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Delete a user")]
        public static string DeleteUser(
            UserService userService,
            //[Description("Portal ID")] int portalId,
            [Description("User ID")] int userId,
            [Description("Send notification email")] bool? notify = null)
        {
            
            try
            {
                int portalId = userService.InitializePortal();
                var data = userService.DeleteUser(portalId, userId, notify);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Get user details")]
        public static string GetUser(
            UserService userService,
            // [Description("Portal ID")] int portalId,
            [Description("User ID")] int? userId = null,
            [Description("User email")] string email = null,
            [Description("Username")] string username = null)
        {            
            try
            {
                int portalId = userService.InitializePortal();
                var data = userService.GetUser(portalId, userId, email, username);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("List users in a portal")]
        public static string ListUsers(
            UserService userService,
            // [Description("Portal ID")] int portalId,
            [Description("Filter by email")] string email = null,
            [Description("Filter by username")] string username = null,
            [Description("Filter by role")] string role = null,
            [Description("Page number")] int? page = null,
            [Description("Maximum results per page")] int? max = null)
        {
            
            try
            {
                int portalId = userService.InitializePortal();
                var data = userService.ListUsers(portalId, email.CheckNullString(), username.CheckNullString(), role.CheckNullString(), page, max);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Create a new user")]
        public static string NewUser(
            UserService userService,
            //[Description("Portal ID")] int portalId,
            [Description("User email")] string email,
            [Description("Username")] string username,
            [Description("First name")] string firstname,
            [Description("Last name")] string lastname,
            [Description("Password")] string password = null,
            [Description("User is approved")] bool? approved = null,
            [Description("Send notification email")] bool? notify = null)
        {
            
            try
            {
                int portalId = userService.InitializePortal();
                var data = userService.NewUser(portalId, email, username, firstname, lastname, password.CheckNullString(), approved, notify);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Reset user password")]
        public static string ResetPassword(
            UserService userService,
            //[Description("Portal ID")] int portalId,
            [Description("User ID")] int userId,
            [Description("Send notification email")] bool? notify = null)
        {
            
            try
            {
                int portalId = userService.InitializePortal();
                var data = userService.ResetPassword(portalId, userId, notify);
                return data;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Update user settings")]
        public static string SetUser(
            UserService userService,
            // [Description("Portal ID")] int portalId,
            [Description("User ID")] int userId,
            [Description("First name")] string firstname,
            [Description("Last name")] string lastname,
            [Description("User email")] string email = null,
            [Description("Username")] string username = null,
            [Description("Display name")] string displayname = null,
            [Description("Password")] string password = null,
            [Description("User is approved")] bool? approved = null)
        {
            
            try
            {
                int portalId = userService.InitializePortal();
                var data = userService.SetUser(portalId, userId, firstname, lastname, email, username, displayname, password.CheckNullString(), approved);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
} 