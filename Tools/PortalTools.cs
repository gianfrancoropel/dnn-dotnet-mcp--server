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