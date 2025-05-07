using System.Text.Json;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Core.Models;
using Connect.DNN.Powershell.Data;
using Connect.DNN.Powershell.Framework;
using Microsoft.Extensions.Logging;

namespace DnnApiServer.Services
{
    public class PageService : DnnService
    {
        public PageService(ILogger<DnnService> logger, Config config) : base(logger, config)
        {
        }

        public string DeletePage(int portalId, int? pageId, string pageName, int? parentId)
        {
            try
            {
                var site = GetSite();
                return PageCommands.DeletePage(site, portalId, pageId, pageName, parentId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting page: Portal={PortalId}, PageId={PageId}, PageName={PageName}", portalId, pageId, pageName);
                throw new Exception($"Error deleting page: {ex.Message}");
            }
        }

        public PageModel GetPage(int portalId, int? pageId, string pageName, int? parentId)
        {
            try
            {
                var site = GetSite();
                var page=  PageCommands.GetPage(site, portalId, pageId, pageName, parentId);
                page.Url = PageCommands.GetPageUrl(site, portalId, pageId, pageName, parentId);
                return page;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting page: Portal={PortalId}, PageId={PageId}, PageName={PageName}", portalId, pageId, pageName);
                throw new Exception($"Error getting page: {ex.Message}");
            }
        }

        public string GetPageUrl(int portalId, int? pageId, string pageName, int? parentId)
        {
            try
            {
                var site = GetSite();
                return PageCommands.GetPageUrl(site, portalId, pageId, pageName, parentId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting page URL: Portal={PortalId}, PageId={PageId}, PageName={PageName}", portalId, pageId, pageName);
                throw new Exception($"Error getting page URL: {ex.Message}");
            }
        }

        public PageModelBase[] ListPages(int portalId, int? parentId, bool? deleted, string pageName, string pageTitle, string path, string skin, bool? visible, int? page, int? max)
        {
            try
            {
                var site = GetSite();
                return PageCommands.ListPages(site, portalId, parentId, deleted, pageName, pageTitle, path, skin, visible, page, max);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing pages: Portal={PortalId}", portalId);
                throw new Exception($"Error listing pages: {ex.Message}");
            }
        }

        public PageModel NewPage(int portalId, int? parentId, string pageTitle, string pageName, string url, string description, string keywords, bool? visible)
        {
            try
            {
                var site = GetSite();
                return PageCommands.NewPage(site, portalId, parentId, pageTitle, pageName, url, description, keywords, visible);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating page: Portal={PortalId}, PageName={PageName}", portalId, pageName);
                throw new Exception($"Error creating page: {ex.Message}");
            }
        }

        public PageModel SetPage(int portalId, int pageId, int? parentId, string pageTitle, string pageName, string url, string description, string keywords, bool? visible)
        {
            try
            {
                var site = GetSite();
                return PageCommands.SetPage(site, portalId, pageId, parentId, pageTitle, pageName, url, description, keywords, visible);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating page: Portal={PortalId}, PageId={PageId}", portalId, pageId);
                throw new Exception($"Error updating page: {ex.Message}");
            }
        }
    }
} 