using System.ComponentModel;
using System.Text.Json;
using Connect.DNN.Powershell.Core.Commands;
using DnnApiServer.Services;
using ModelContextProtocol.Server;

namespace DnnApiServer.Tools
{
    [McpServerToolType]
    public static class PortalTools
    {
        [McpServerTool]
        [Description("Get portal details")]
        public static string GetPortal(
            PortalService portalService,
            [Description("Portal ID to get details for")] int portalId)
        {
            try
            {
                var data = portalService.GetPortal(portalId);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("List all portals")]
        public static string ListPortals(
            PortalService portalService)
        {
            try
            {
                var data = portalService.ListPortals();
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Create a new portal (site) in DNN. Before calling this, use ListPortalTemplates to show the user available templates so they can choose one.")]
        public static string NewPortal(
            PortalService portalService,
            [Description("Site name")] string siteName,
            [Description("Site alias (e.g. mysite.example.com)")] string siteAlias,
            [Description("Admin username for the new portal")] string adminUsername,
            [Description("Admin email for the new portal")] string adminEmail,
            [Description("Admin password for the new portal. MUST meet requirements: 8-12 chars, 1+ special char (¡*.#%/,), 1+ uppercase, 1+ lowercase, 1+ number. NO consecutive numbers, dates, or username in password. Example: 'ToninasLas4!'")] string adminPassword,
            [Description("Site template in DNN format: 'TemplateName.template|culture|/', e.g. 'Default Website.template|en-US|/'. Leave empty to use the DNN default template.")] string siteTemplate = "",
            [Description("Admin first name")] string adminFirstName = "Admin",
            [Description("Admin last name")] string adminLastName = "User",
            [Description("Site description")] string description = "",
            [Description("Whether this is a child site (true) or a separate site with its own domain (false)")] bool isChildSite = false)
        {
            try
            {
                portalService.InitializePortal();
                var data = portalService.NewPortal(siteName, siteAlias, siteTemplate,
                    adminUsername, adminEmail, adminPassword, adminFirstName, adminLastName,
                    description, isChildSite);
                return data ?? "Portal created successfully";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("List available portal templates that can be used when creating a new portal with NewPortal. Returns Name (display name), Value (the string to pass as siteTemplate to NewPortal), and IsDefault. Call this first so the user can choose a template before creating a site.")]
        public static string ListPortalTemplates(
            PortalService portalService)
        {
            try
            {
                portalService.InitializePortal();
                var data = portalService.ListPortalTemplates();
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Clear portal logs")]
        public static string ClearPortalLog(
            PortalService portalService,
            [Description("Portal ID to clear logs for, use -1 for current portal")] int portalId = -1)
        {
            try
            {
                var data = portalService.ClearLog(portalId);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
} 