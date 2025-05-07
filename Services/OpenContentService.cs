using System.Net;
using System.Text;
using System.Text.Json;
using Connect.DNN.Powershell.Common;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Core.Models;
using Connect.DNN.Powershell.Data;
using Connect.DNN.Powershell.Framework;
using Connect.DNN.Powershell.Framework.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace DnnApiServer.Services
{
    public class OpenContentService : DnnService
    {
        private readonly HttpClient _httpClient;

        public OpenContentService(ILogger<DnnService> logger, Config config, HttpClient httpClient) : base(logger, config)
        {
            _httpClient = httpClient;
        }

        public string GetOpenContent(int pageId, int moduleId)
        {
            try
            {
                var site = GetSite();
                var token = JsonConvert.DeserializeObject<JwtToken>(site.Token.Decrypt());
                
                var url = $"{site.Url}/DesktopModules/OpenContent/API/OpenContentAPI/Edit";
                var request = WebRequest.Create(url);
                request.Method = WebRequestMethods.Http.Get;
                request.Headers.Add("Authorization", "Bearer " + token.accessToken);
                request.Headers.Add("Tabid", pageId.ToString());
                request.Headers.Add("Moduleid", moduleId.ToString());

                HttpWebResponse response;
                try
                {
                    response = (HttpWebResponse)request.GetResponse();
                    using (var sr = new StreamReader(response.GetResponseStream()))
                    {
                        return sr.ReadToEnd();
                    }
                }
                catch (WebException ex)
                {
                    if (((HttpWebResponse)ex.Response).StatusCode == HttpStatusCode.Unauthorized)
                    {
                        // Token renewal
                        var renewResponse = DnnPromptController.RenewToken(site);
                        if (renewResponse.Status != ServerResponseStatus.Success)
                        {
                            throw new Exception("Failed to renew token");
                        }

                        site.Token = renewResponse.Contents.Encrypt();
                        token = JsonConvert.DeserializeObject<JwtToken>(renewResponse.Contents);

                        // Retry with new token
                        request = WebRequest.Create(url);
                        request.Method = WebRequestMethods.Http.Get;
                        request.Headers.Add("Authorization", "Bearer " + token.accessToken);
                        request.Headers.Add("Tabid", pageId.ToString());
                        request.Headers.Add("Moduleid", moduleId.ToString());

                        response = (HttpWebResponse)request.GetResponse();
                        using (var sr = new StreamReader(response.GetResponseStream()))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                    else
                    {
                        throw new Exception($"API request failed: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting OpenContent: PageID={PageId}, ModuleId={ModuleId}", pageId, moduleId);
                throw new Exception($"Error getting OpenContent: {ex.Message}");
            }
        }

        public string UpdateOpenContent(int pageId, int moduleId, string data)
        {
            try
            {
                var site = GetSite();
                var token = JsonConvert.DeserializeObject<JwtToken>(site.Token.Decrypt());
                
                var url = $"{site.Url}/DesktopModules/OpenContent/API/OpenContentAPI/Update";
                var request = WebRequest.Create(url);
                request.Method = WebRequestMethods.Http.Post;
                request.ContentType = "application/json; charset=utf-8";
                request.Headers.Add("Authorization", "Bearer " + token.accessToken);
                request.Headers.Add("Tabid", pageId.ToString());
                request.Headers.Add("Moduleid", moduleId.ToString());

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(data);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                HttpWebResponse response;
                try
                {
                    response = (HttpWebResponse)request.GetResponse();
                    using (var sr = new StreamReader(response.GetResponseStream()))
                    {
                        return sr.ReadToEnd();
                    }
                }
                catch (WebException ex)
                {
                    if (((HttpWebResponse)ex.Response).StatusCode == HttpStatusCode.Unauthorized)
                    {
                        // Token renewal
                        var renewResponse = DnnPromptController.RenewToken(site);
                        if (renewResponse.Status != ServerResponseStatus.Success)
                        {
                            throw new Exception("Failed to renew token");
                        }

                        site.Token = renewResponse.Contents.Encrypt();
                        token = JsonConvert.DeserializeObject<JwtToken>(renewResponse.Contents);

                        // Retry with new token
                        request = WebRequest.Create(url);
                        request.Method = WebRequestMethods.Http.Post;
                        request.ContentType = "application/json; charset=utf-8";
                        request.Headers.Add("Authorization", "Bearer " + token.accessToken);
                        request.Headers.Add("Tabid", pageId.ToString());
                        request.Headers.Add("Moduleid", moduleId.ToString());

                        using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                        {
                            streamWriter.Write(data);
                            streamWriter.Flush();
                            streamWriter.Close();
                        }

                        response = (HttpWebResponse)request.GetResponse();
                        using (var sr = new StreamReader(response.GetResponseStream()))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                    else
                    {
                        throw new Exception($"API request failed: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating OpenContent: PageID={PageId}, ModuleId={ModuleId}", pageId, moduleId);
                throw new Exception($"Error updating OpenContent: {ex.Message}");
            }
        }

        public string ListOpenContentItems(int pageId, int moduleId, int pageIndex = 0, int pageSize = 10, string filter = null, string sort = null)
        {
            try
            {
                var site = GetSite();
                var token = JsonConvert.DeserializeObject<JwtToken>(site.Token.Decrypt());
                
                var url = $"{site.Url}/API/OpenContent/Rest/v1/items?pageIndex={pageIndex}&pageSize={pageSize}";
                if (!string.IsNullOrEmpty(filter))
                    url += $"&filter={WebUtility.UrlEncode(filter)}";
                if (!string.IsNullOrEmpty(sort))
                    url += $"&sort={WebUtility.UrlEncode(sort)}";

                var request = WebRequest.Create(url);
                request.Method = WebRequestMethods.Http.Get;
                request.Headers.Add("Authorization", "Bearer " + token.accessToken);
                request.Headers.Add("Tabid", pageId.ToString());
                request.Headers.Add("Moduleid", moduleId.ToString());

                HttpWebResponse response;
                try
                {
                    response = (HttpWebResponse)request.GetResponse();
                    using (var sr = new StreamReader(response.GetResponseStream()))
                    {
                        return sr.ReadToEnd();
                    }
                }
                catch (WebException ex)
                {
                    if (((HttpWebResponse)ex.Response).StatusCode == HttpStatusCode.Unauthorized)
                    {
                        // Token renewal
                        var renewResponse = DnnPromptController.RenewToken(site);
                        if (renewResponse.Status != ServerResponseStatus.Success)
                        {
                            throw new Exception("Failed to renew token");
                        }

                        site.Token = renewResponse.Contents.Encrypt();
                        token = JsonConvert.DeserializeObject<JwtToken>(renewResponse.Contents);

                        // Retry with new token
                        request = WebRequest.Create(url);
                        request.Method = WebRequestMethods.Http.Get;
                        request.Headers.Add("Authorization", "Bearer " + token.accessToken);
                        request.Headers.Add("Tabid", pageId.ToString());
                        request.Headers.Add("Moduleid", moduleId.ToString());

                        response = (HttpWebResponse)request.GetResponse();
                        using (var sr = new StreamReader(response.GetResponseStream()))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                    else
                    {
                        throw new Exception($"API request failed: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing OpenContent items: PageID={PageId}, ModuleId={ModuleId}", pageId, moduleId);
                throw new Exception($"Error listing OpenContent items: {ex.Message}");
            }
        }

        public string UpdateOpenContentItem(int pageId, int moduleId, int itemId, string data)
        {
            try
            {
                var site = GetSite();
                var token = JsonConvert.DeserializeObject<JwtToken>(site.Token.Decrypt());
                
                var url = $"{site.Url}/DesktopModules/OpenContent/API/OpenContentAPI/Update?itemId={itemId}";
                var request = WebRequest.Create(url);
                request.Method = "PUT";  // WebRequestMethods.Http doesn't have PUT, so using string
                request.ContentType = "application/json; charset=utf-8";
                request.Headers.Add("Authorization", "Bearer " + token.accessToken);
                request.Headers.Add("Tabid", pageId.ToString());
                request.Headers.Add("Moduleid", moduleId.ToString());

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(data);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                HttpWebResponse response;
                try
                {
                    response = (HttpWebResponse)request.GetResponse();
                    using (var sr = new StreamReader(response.GetResponseStream()))
                    {
                        return sr.ReadToEnd();
                    }
                }
                catch (WebException ex)
                {
                    if (((HttpWebResponse)ex.Response).StatusCode == HttpStatusCode.Unauthorized)
                    {
                        // Token renewal
                        var renewResponse = DnnPromptController.RenewToken(site);
                        if (renewResponse.Status != ServerResponseStatus.Success)
                        {
                            throw new Exception("Failed to renew token");
                        }

                        site.Token = renewResponse.Contents.Encrypt();
                        token = JsonConvert.DeserializeObject<JwtToken>(renewResponse.Contents);

                        // Retry with new token
                        request = WebRequest.Create(url);
                        request.Method = "PUT";
                        request.ContentType = "application/json; charset=utf-8";
                        request.Headers.Add("Authorization", "Bearer " + token.accessToken);
                        request.Headers.Add("Tabid", pageId.ToString());
                        request.Headers.Add("Moduleid", moduleId.ToString());

                        using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                        {
                            streamWriter.Write(data);
                            streamWriter.Flush();
                            streamWriter.Close();
                        }

                        response = (HttpWebResponse)request.GetResponse();
                        using (var sr = new StreamReader(response.GetResponseStream()))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                    else
                    {
                        throw new Exception($"API request failed: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating OpenContent item: PageID={PageId}, ModuleId={ModuleId}, ItemId={ItemId}", pageId, moduleId, itemId);
                throw new Exception($"Error updating OpenContent item: {ex.Message}");
            }
        }
    }
} 