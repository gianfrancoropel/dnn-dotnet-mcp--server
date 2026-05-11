using Connect.DNN.Powershell.Core.Models;
using Connect.DNN.Powershell.Framework;
using Newtonsoft.Json.Linq;

namespace Connect.DNN.Powershell.Core.Commands
{
    public class PersonaBarApiCommands
    {
        public static PackageInfoModel[] ListInstalledPackages(Data.Site site, string packageType)
        {
            var response = DnnPromptController.ProcessPersonaBarApi(site, 5, $"Extensions/GetInstalledPackages?packageType={packageType}", "GET", null);
            if (response.Status == ServerResponseStatus.Error)
                throw new Exception($"Failed to retrieve installed packages from DNN: {response.Contents}");

            var json = JObject.Parse(response.Contents);
            var results = json["Results"] as JArray;
            if (results == null || results.Count == 0)
                return System.Array.Empty<PackageInfoModel>();

            return results.Select(p => new PackageInfoModel
            {
                PackageId = p["packageId"]?.Value<int>() ?? 0,
                Name = p["name"]?.ToString() ?? "",
                FriendlyName = p["friendlyName"]?.ToString() ?? "",
                Version = p["version"]?.ToString() ?? "",
                Description = p["description"]?.ToString() ?? "",
                InUse = p["inUse"]?.ToString() ?? "",
                Url = p["url"]?.ToString() ?? "",
                CanDelete = p["canDelete"]?.Value<bool>() ?? false
            }).ToArray();
        }
    }
}
