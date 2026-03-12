using System.Linq;
using Connect.DNN.Powershell.Common;
using Connect.DNN.Powershell.Core.Models;
using Connect.DNN.Powershell.Framework;
using Connect.DNN.Powershell.Framework.Models;
using Newtonsoft.Json.Linq;

namespace Connect.DNN.Powershell.Core.Commands
{
    public class PortalCommands
    {
        public static Portal GetPortal(Data.Site site)
        {
            return GetPortal(site, -1);
        }
        public static Portal GetPortal(Data.Site site, int portalId)
        {
            var cmd = portalId == -1 ? "get-portal" : string.Format("get-portal --id {0}", portalId);
            var response = DnnPromptController.ProcessCommand(site, 5, cmd);
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<ConsoleResultModel<Portal>>(response.Contents);
            result.AssertValidConsoleResponse();
            return result.Data[0];
        }
        public static PortalBase[] ListPortals(Data.Site site)
        {
            var response = DnnPromptController.ProcessCommand(site, 5, "list-portals");
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<ConsoleResultModel<PortalBase>>(response.Contents);
            result.AssertValidConsoleResponse();
            return result.Data;
        }
        public static string GetDefaultTemplate(Data.Site site)
        {
            var response = DnnPromptController.ProcessPersonaBarApi(site, 5, "Sites/GetPortalTemplates", "GET", null);
            if (response.Status == ServerResponseStatus.Error)
                return "";
            try
            {
                var json = JObject.Parse(response.Contents);
                return json["Results"]?["DefaultTemplate"]?.ToString() ?? "";
            }
            catch { return ""; }
        }

        public static PortalTemplateInfo[] ListPortalTemplates(Data.Site site)
        {
            var response = DnnPromptController.ProcessPersonaBarApi(site, 5, "Sites/GetPortalTemplates", "GET", null);
            if (response.Status == ServerResponseStatus.Error)
                throw new Exception("Failed to retrieve portal templates from DNN.");
            var json = JObject.Parse(response.Contents);
            var defaultTemplate = json["Results"]?["DefaultTemplate"]?.ToString() ?? "";
            var templates = json["Results"]?["Templates"] as JArray;
            if (templates == null || templates.Count == 0)
                return System.Array.Empty<PortalTemplateInfo>();
            return templates.Select(t => new PortalTemplateInfo
            {
                Name = t["Name"]?.ToString() ?? "",
                Value = t["Value"]?.ToString() ?? "",
                IsDefault = (t["Value"]?.ToString() ?? "").StartsWith(defaultTemplate, System.StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(defaultTemplate)
            }).ToArray();
        }

        public static string NewPortal(Data.Site site, string siteName, string siteAlias, string siteTemplate,
            string adminUsername, string adminEmail, string adminPassword, string adminFirstName, string adminLastName,
            string description, bool isChildSite)
        {
            if (string.IsNullOrEmpty(siteTemplate))
                siteTemplate = GetDefaultTemplate(site);

            var payload = new
            {
                SiteTemplate = siteTemplate,
                SiteName = siteName,
                SiteAlias = siteAlias,
                SiteDescription = description ?? "",
                SiteKeywords = "",
                IsChildSite = isChildSite,
                HomeDirectory = "Portals/[PortalID]",
                SiteGroupId = -1,
                UseCurrentUserAsAdmin = false,
                Firstname = adminFirstName ?? "Admin",
                Lastname = adminLastName ?? "User",
                Username = adminUsername,
                Email = adminEmail,
                Password = adminPassword,
                PasswordConfirm = adminPassword
            };
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
            var response = DnnPromptController.ProcessPersonaBarApi(site, 5, "Sites/CreatePortal", "POST", json);
            if (response.Status == ServerResponseStatus.Error && !string.IsNullOrEmpty(response.Contents))
            {
                throw new Exception(ExtractErrorMessage(response.Contents));
            }
            if (response.Status == ServerResponseStatus.Error)
            {
                throw new Exception("Failed to create portal. DNN returned an error with no details.");
            }
            var content = response.Contents?.Trim() ?? "";
            if (string.IsNullOrEmpty(content))
            {
                throw new Exception("DNN returned an empty response. The portal may not have been created.");
            }
            try
            {
                var jsonResponse = JObject.Parse(content);

                var portal = jsonResponse["Portal"] ?? jsonResponse["portal"];
                var errorArray = (jsonResponse["ErrorMessage"] ?? jsonResponse["errorMessage"]) as JArray;
                var warnings = errorArray != null && errorArray.Count > 0
                    ? string.Join("; ", errorArray.Select(e => e.ToString()))
                    : null;

                if (portal != null)
                {
                    var portalId = portal["PortalID"]?.Value<int>() ?? portal["portalID"]?.Value<int>() ?? portal["portalId"]?.Value<int>() ?? -1;
                    var portalName = portal["PortalName"]?.ToString() ?? portal["portalName"]?.ToString() ?? siteName;
                    if (portalId < 0)
                        throw new Exception($"DNN returned PortalId {portalId}, indicating failure. Response: {content}");
                    var result = $"Portal created successfully. PortalId: {portalId}, Name: {portalName}";
                    if (warnings != null)
                        result += $". Warnings: {warnings}";
                    return result;
                }

                if (warnings != null)
                    throw new Exception($"DNN error: {warnings}");

                return $"Unexpected DNN response (no Portal object found): {content}";
            }
            catch (Exception ex) when (ex.Message.StartsWith("DNN") || ex.Message.StartsWith("Unexpected"))
            {
                throw;
            }
            catch { }
            return $"Could not parse DNN response: {content}";
        }

        private static string ExtractErrorMessage(string responseContent)
        {
            try
            {
                var json = JObject.Parse(responseContent);
                var message = json["Message"]?.ToString()
                    ?? json["message"]?.ToString()
                    ?? json["ExceptionMessage"]?.ToString()
                    ?? json["exceptionMessage"]?.ToString();
                if (!string.IsNullOrEmpty(message))
                    return message;
            }
            catch { }
            return responseContent;
        }

        public static Portal ClearLog(Data.Site site)
        {
            return ClearLog(site, -1);
        }
        public static Portal ClearLog(Data.Site site, int portalId)
        {
            var response = DnnPromptController.ProcessCommand(site, portalId, 5, "get-portal");
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<ConsoleResultModel<Portal>>(response.Contents);
            result.AssertValidConsoleResponse();
            return result.Data[0];
        }
    }
}
