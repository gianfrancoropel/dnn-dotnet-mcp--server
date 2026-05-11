using System.ComponentModel;
using System.Text.Json;
using Connect.DNN.Powershell.Common;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Core.Models;
using DnnApiServer.Services;
using ModelContextProtocol.Server;

namespace DnnApiServer.Tools
{
    [McpServerToolType]
    public static class ModuleTools
    {
        #region Module Tools

        [McpServerTool]
        [Description("Add a module to a page. IMPORTANT: Before calling this tool, you MUST first call ListInstalledExtensions to get the list of available modules and let the user choose which one to add. The moduleName parameter must match a 'Name' value from that list.")]
        public static string AddModule(
            ModuleService moduleService,
            //[Description("Portal ID")] int portalId,
            [Description("Module name (must match the 'Name' field from ListInstalledExtensions results)")] string moduleName,
            [Description("Page ID")] int pageId,
            [Description("Pane name")] string? paneName = null,
            [Description("Module title")] string? moduleTitle = null)
        {
            int portalId = moduleService.InitializePortal();
            var data = moduleService.AddModule(portalId, moduleName, pageId, paneName, moduleTitle);
            return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        }

        [McpServerTool]
        [Description("Copy a module to another page")]
        public static string CopyModule(
            ModuleService moduleService,
           // [Description("Portal ID")] int portalId,
            [Description("Module ID")] int moduleId,
            [Description("Source page ID")] int pageId,
            [Description("Target page ID")] int toPageId,
            [Description("Pane name")] string? paneName = null,
            [Description("Include module settings")] bool? includeSettings = null)
        {
            int portalId = moduleService.InitializePortal();
            var data = moduleService.CopyModule(portalId, moduleId, pageId, toPageId, paneName, includeSettings);
            return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        }

        [McpServerTool]
        [Description("Delete a module")]
        public static string DeleteModule(
            ModuleService moduleService,
            //[Description("Portal ID")] int portalId,
            [Description("Module ID")] int moduleId,
            [Description("Page ID")] int pageId)
        {
            int portalId = moduleService.InitializePortal();
            return moduleService.DeleteModule(portalId, moduleId, pageId);
        }

        [McpServerTool]
        [Description("Get module details")]
        public static string GetModule(
            ModuleService moduleService,
            //[Description("Portal ID")] int portalId,
            [Description("Module ID")] int moduleId,
            [Description("Page ID")] int pageId)
        {
            int portalId = moduleService.InitializePortal();
            var data = moduleService.GetModule(portalId, moduleId, pageId);
            return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        }

        [McpServerTool]
        [Description("List modules")]
        public static string ListModules(
            ModuleService moduleService,
            //[Description("Portal ID")] int portalId,
            //[Description("Filter by module name")] string? moduleName = null,
            //[Description("Filter by module title")] string? moduleTitle = null,
            [Description("Filter by page ID")] int? pageId = null
            //[Description("Show deleted modules")] bool? deleted = false,
            //[Description("Page number")] int? page = null,
            //[Description("Maximum results per page")] int? max = null
            )
        {
            string? moduleName = null;
            string? moduleTitle = null;
            bool? deleted = false;
            int? page = 0;
            int? max = 1000;
            int portalId = moduleService.InitializePortal();
            var data = moduleService.ListModules(portalId, moduleName, moduleTitle, pageId, deleted, page, max);
            return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        }

        [McpServerTool]
        [Description("Move a module to another page")]
        public static string MoveModule(
            ModuleService moduleService,
            //[Description("Portal ID")] int portalId,
            [Description("Module ID")] int moduleId,
            [Description("Source page ID")] int pageId,
            [Description("Target page ID")] int toPageId,
            [Description("Pane name")] string? paneName = null)
        {
            int portalId = moduleService.InitializePortal();
            var data = moduleService.MoveModule(portalId, moduleId, pageId, toPageId, paneName.CheckNullString());
            return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        }

        /*
        [McpServerTool]
        [Description("Call module API endpoint")]
        public static string ApiModule(
            ModuleService moduleService,
            [Description("Page ID")] int pageId,
            [Description("Module ID")] int moduleId,
            [Description("Module name")] string moduleName,
            [Description("API controller name")] string controller,
            [Description("API action name")] string action,
            [Description("HTTP method")] string httpMethod,
            [Description("JSON payload")] string? payload = null)
        {
            return moduleService.ApiModule(pageId, moduleId, moduleName, controller, action, httpMethod, payload);
        }
        */
        #endregion
    }
} 