using System.ComponentModel;
using System.Text.Json;
using DnnApiServer.Services;
using ModelContextProtocol.Server;

namespace DnnApiServer.Tools
{
    [McpServerToolType]
    public static class PersonaBarApiTools
    {
        [McpServerTool]
        [Description("List installed extensions/packages in DNN. Valid packageType values: Module, Skin, SkinObject, Container, Provider, Auth_System, CoreLanguagePack, ExtensionLanguagePack")]
        public static string ListInstalledExtensions(
            PersonaBarApiService personaBarApiService,
            [Description("Package type to filter by. Valid values: Module, Skin, SkinObject, Container, Provider, Auth_System, CoreLanguagePack, ExtensionLanguagePack")] string packageType)
        {
            try
            {
                personaBarApiService.InitializePortal();
                var data = personaBarApiService.ListInstalledPackages(packageType);
                return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
}
