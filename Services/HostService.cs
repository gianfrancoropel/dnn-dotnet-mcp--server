using System.Text.Json;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Core.Models;
using Connect.DNN.Powershell.Data;
using Connect.DNN.Powershell.Framework;
using Microsoft.Extensions.Logging;

namespace DnnApiServer.Services
{
    public class HostService : DnnService
    {
        public HostService(ILogger<DnnService> logger, Config config) : base(logger, config)
        {
        }

        public HostModel GetHost()
        {
            try
            {
                var site = GetSite();
                return HostCommands.GetHost(site);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting host settings");
                throw new Exception($"Error getting host settings: {ex.Message}");
            }
        }

        public bool ClearCache()
        {
            try
            {
                var site = GetSite();
                return HostCommands.ClearCache(site);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing cache");
                throw new Exception($"Error clearing cache: {ex.Message}");
            }
        }
    }
}