using System.Text.Json;
using System.Text.Json.Nodes;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Core.Models;
using Connect.DNN.Powershell.Data;
using Connect.DNN.Powershell.Framework;
using Microsoft.Extensions.Logging;

namespace DnnApiServer.Services
{
    public class ModuleService : DnnService
    {
        public ModuleService(ILogger<DnnService> logger, Config config) : base(logger,config)
        {
        }

        public ModuleInstanceModel[] AddModule(int portalId, string moduleName, int pageId, string paneName = null, string moduleTitle = null)
        {
            try
            {
                var site = GetSite();
                return ModuleCommands.AddModule(site, portalId, moduleName, pageId, paneName, moduleTitle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding module: {ModuleName} to page: {PageId}", moduleName, pageId);
                throw new Exception($"Error adding module: {ex.Message}");
            }
        }

        public ModuleInfoModel CopyModule(int portalId, int moduleId, int pageId, int toPageId, string paneName = null, bool? includeSettings = null)
        {
            try
            {
                var site = GetSite();
                return ModuleCommands.CopyModule(site, portalId, moduleId, pageId, toPageId, paneName, includeSettings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error copying module: {ModuleId} from page: {PageId} to page: {ToPageId}", moduleId, pageId, toPageId);
                throw new Exception($"Error copying module: {ex.Message}");
            }
        }

        public string DeleteModule(int portalId, int moduleId, int pageId)
        {
            try
            {
                var site = GetSite();
                return ModuleCommands.DeleteModule(site, portalId, moduleId, pageId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting module: {ModuleId} from page: {PageId}", moduleId, pageId);
                throw new Exception($"Error deleting module: {ex.Message}");
            }
        }

        public ModuleInfoModel GetModule(int portalId, int moduleId, int pageId)
        {
            try
            {
                var site = GetSite();
                return ModuleCommands.GetModule(site, portalId, moduleId, pageId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting module: {ModuleId} from page: {PageId}", moduleId, pageId);
                throw new Exception($"Error getting module: {ex.Message}");
            }
        }

        public ModuleInfoModel[] ListModules(int portalId, string moduleName = null, string moduleTitle = null, int? pageId = null, bool? deleted = null, int? page = null, int? max = null)
        {
            try
            {
                var site = GetSite();
                return ModuleCommands.ListModules(site, portalId, moduleName, moduleTitle, pageId, deleted, page, max);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing modules for portal: {PortalId}", portalId);
                throw new Exception($"Error listing modules: {ex.Message}");
            }
        }

        public ModuleInfoModel MoveModule(int portalId, int moduleId, int pageId, int toPageId, string paneName = null)
        {
            try
            {
                var site = GetSite();
                return ModuleCommands.MoveModule(site, portalId, moduleId, pageId, toPageId, paneName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moving module: {ModuleId} from page: {PageId} to page: {ToPageId}", moduleId, pageId, toPageId);
                throw new Exception($"Error moving module: {ex.Message}");
            }
        }

        public string ApiModule(int pageId, int moduleId, string moduleName, string controller, string action, string httpMethod, string payload = null)
        {
            try
            {
                var site = GetSite();
                return ModuleCommands.ApiModule(site, pageId, moduleId, moduleName, controller, action, httpMethod, payload);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling module API: {ModuleName}/{Controller}/{Action}", moduleName, controller, action);
                throw new Exception($"Error calling module API: {ex.Message}");
            }
        }
    }
} 