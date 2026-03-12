using System.Text.Json;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Core.Models;
using Connect.DNN.Powershell.Data;
using Connect.DNN.Powershell.Framework;
using Microsoft.Extensions.Logging;

namespace DnnApiServer.Services
{
    public class PortalService : DnnService
    {
        public PortalService(ILogger<DnnService> logger, Config config) : base(logger, config)
        {
        }

        public Connect.DNN.Powershell.Core.Models.Portal GetPortal(int portalId)
        {
            try
            {
                var site = GetSite();
                return PortalCommands.GetPortal(site, portalId);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error getting portal: {PortalId}", portalId);
                throw new Exception($"Error getting portal: {ex.Message}");
            }
        }

        public PortalBase[] ListPortals()
        {
            try
            {
                var site = GetSite();
                return PortalCommands.ListPortals(site);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error listing portals");
                throw new Exception($"Error listing portals: {ex.Message}");
            }
        }

        public string NewPortal(string siteName, string siteAlias, string siteTemplate,
            string adminUsername, string adminEmail, string adminPassword,
            string adminFirstName, string adminLastName, string description, bool isChildSite)
        {
            try
            {
                var site = GetSite();
                return PortalCommands.NewPortal(site, siteName, siteAlias, siteTemplate,
                    adminUsername, adminEmail, adminPassword, adminFirstName, adminLastName,
                    description, isChildSite);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating portal: {ex.Message}");
            }
        }

        public Connect.DNN.Powershell.Core.Models.PortalTemplateInfo[] ListPortalTemplates()
        {
            try
            {
                var site = GetSite();
                return PortalCommands.ListPortalTemplates(site);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error listing portal templates: {ex.Message}");
            }
        }

        public Connect.DNN.Powershell.Core.Models.Portal ClearLog(int portalId = -1)
        {
            try
            {
                var site = GetSite();
                return PortalCommands.ClearLog(site, portalId);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error clearing log for portal: {PortalId}", portalId);
                throw new Exception($"Error clearing log: {ex.Message}");
            }
        }
    }
} 