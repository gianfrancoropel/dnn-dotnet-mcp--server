using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Core.Models;
using Microsoft.Extensions.Logging;

namespace DnnApiServer.Services
{
    public class PersonaBarApiService : DnnService
    {
        public PersonaBarApiService(ILogger<DnnService> logger, Config config) : base(logger, config)
        {
        }

        public PackageInfoModel[] ListInstalledPackages(string packageType)
        {
            try
            {
                var site = GetSite();
                return PersonaBarApiCommands.ListInstalledPackages(site, packageType);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error listing installed packages: {ex.Message}");
            }
        }
    }
}
