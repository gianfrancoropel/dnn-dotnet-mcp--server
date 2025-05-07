using System.ComponentModel;
using System.Text.Json;
using Connect.DNN.Powershell.Core.Commands;
using DnnApiServer.Services;
using ModelContextProtocol.Server;

namespace DnnApiServer.Tools
{
    [McpServerToolType]
    public static class HostTools
    {
        [McpServerTool]
        [Description("Get DNN host settings")]
        public static string GetHost(
            HostService hostService)
        {
            try
            {
                var data = hostService.GetHost();
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Clear DNN cache")]
        public static string ClearCache(
            HostService hostService)
        {
            try
            {
                var success = hostService.ClearCache();
                return success ? "Cache cleared successfully" : "Failed to clear cache";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
} 