using System.ComponentModel;
using System.Text.Json;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Framework;
using DnnApiServer.Services;
using ModelContextProtocol.Server;

namespace DnnApiServer.Tools
{
    [McpServerToolType]
    public static class PageTools
    {
        [McpServerTool]
        [Description("Delete a page")]
        public static string DeletePage(
            PageService pageService,
            //[Description("Portal ID")] int portalId,
            [Description("Page ID")] int? pageId = null
            //[Description("Page name")] string pageName = null,
            //[Description("Parent page ID")] int? parentId = null
            )
        {
            
            string pageName = null;
            int? parentId = null;
            try
            {
                int portalId = pageService.InitializePortal();
                var data = pageService.DeletePage(portalId, pageId, pageName, parentId);
                return data;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Get page details")]
        public static string GetPage(
            PageService pageService,
            //[Description("Portal ID")] int portalId,
            [Description("Page ID")] int? pageId = null
            //[Description("Page name")] string pageName = null,
            // [Description("Parent page ID")] int? parentId = null
            )
        {
            string pageName = null;
            int? parentId = null;
            try
            {
                int portalId = pageService.InitializePortal();
                var data = pageService.GetPage(portalId, pageId, pageName, parentId);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Get page URL")]
        public static string GetPageUrl(
            PageService pageService,
            // [Description("Portal ID")] int portalId,
            [Description("Page ID")] int? pageId = null
            // [Description("Page name")] string pageName = null,
            // [Description("Parent page ID")] int? parentId = null
            )
        {            
            string pageName = null;
            int? parentId = null;
            try
            {
                int portalId = pageService.InitializePortal();
                var data = pageService.GetPageUrl(portalId, pageId, pageName, parentId);
                return data;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("List all pages in a portal")]
        public static string ListPages(
            PageService pageService
            // [Description("Portal ID")] int portalId
            //[Description("Parent page ID")] int? parentId = null,
            //[Description("Show deleted pages")] bool? deleted = false,
            //[Description("Filter by page name")] string pageName = null
            //[Description("Filter by page title")] string pageTitle = null,
            //[Description("Filter by page path")] string path = null,
            //[Description("Filter by skin")] string skin = null,
            //[Description("Filter by visibility")] bool? visible = null,
            //[Description("Page number")] int? page = null,
            //[Description("Maximum results per page")] int? max = null
            )
        {
            
            bool? deleted = false;
            string pageName = null;
            int? parentId = null;
            string pageTitle = null;
            string path = null;
            string skin = null;
            bool? visible = null;
            int? page = null;
            int? max = null;
            try
            {
                int portalId = pageService.InitializePortal();
                var data = pageService.ListPages(portalId, parentId, deleted, pageName, pageTitle, path, skin, visible, page, max);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Create a new page")]
        public static string NewPage(
            PageService pageService,
            // [Description("Portal ID")] int portalId,
            [Description("Page name")] string pageName,
            [Description("Parent page ID")] int? parentId = null,
            [Description("Page title")] string pageTitle = null,
            //[Description("Page URL")] string url = null,
            [Description("Page description")] string description = null,
            [Description("Page keywords")] string keywords = null,
            [Description("Page visibility")] bool? visible = null
            )
        {
            
            string url = null;
            
            try
            {
                int portalId = pageService.InitializePortal();
                var data = pageService.NewPage(portalId, parentId, pageTitle, pageName, url, description, keywords, visible);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Update page settings")]
        public static string SetPage(
            PageService pageService,
            // [Description("Portal ID")] int portalId,
            [Description("Page ID")] int pageId,
            [Description("Parent page ID")] int? parentId = null,
            [Description("Page title")] string pageTitle = null,
            [Description("Page name")] string pageName = null,
            // [Description("Page URL")] string url = null,
            [Description("Page description")] string description = null,
            [Description("Page keywords")] string keywords = null,
            [Description("Page visibility")] bool? visible = null)
        {
            
            string url = null;
            try
            {
                int portalId = DnnPromptController.CurrentPortal.PortalId;
                var data = pageService.SetPage(portalId, pageId, parentId, pageTitle, pageName, url, description, keywords, visible);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
} 