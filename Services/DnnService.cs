using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Connect.DNN.Powershell.Common;
using Connect.DNN.Powershell.Core.Commands;
using Connect.DNN.Powershell.Core.Models;
using Connect.DNN.Powershell.Data;
using Connect.DNN.Powershell.Framework;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DnnApiServer.Services
{
    public class DnnService
    {
        protected readonly ILogger<DnnService> _logger;
        private readonly Config _config;

        public DnnService(ILogger<DnnService> loger, Config config)
        {
            _logger = loger;
            _config = config;
        }

        private void InitializeSite()
        {
            if (DnnPromptController.CurrentSite == null)
            {
                try
                {
                    if (!string.IsNullOrEmpty(_config.Token))
                    {
                        DnnPromptController.CurrentSite = new Site()
                        {
                            Url = _config.ApiUrl,
                            Token = _config.Token,
                            Expires = _config.TokenExpiration ?? DateTime.Now.AddDays(14)
                        };
                    }
                    else
                    {
                        var result = DnnPromptController.GetToken(_config.ApiUrl, _config.Username, _config.Password);

                        if (result.Status == ServerResponseStatus.Success)
                        {
                            DnnPromptController.CurrentSite = new Site()
                            {
                                Url = _config.ApiUrl,
                                Token = result.Contents.Encrypt(),
                                Expires = DateTime.Now.AddDays(14)
                            };

                        }
                        else
                        {
                            // _logger.LogError("Failed to initialize DNN site");
                            throw new Exception("Failed to initialize DNN site: " + result.Contents);
                        }
                    }
                    SetPortal();
                }
                catch (Exception ex)
                {

                    throw new Exception("Failed to initialize DNN site: " + ex.Message, ex);
                }
            }
        }

        public int InitializePortal()
        {
            InitializeSite();
            if (DnnPromptController.CurrentPortal == null)
            {
                SetPortal();
            }
            return DnnPromptController.CurrentPortal.PortalId;
        }

        private static void SetPortal()
        {
            var portals = PortalCommands.ListPortals(DnnPromptController.CurrentSite);
            DnnPromptController.CurrentSite.Portals = portals.Select(p => new Connect.DNN.Powershell.Data.Portal() { PortalId = p.PortalId, PortalName = p.PortalName }).ToDictionary(p => p.PortalId);
            var portal = PortalCommands.GetPortal(DnnPromptController.CurrentSite);
            DnnPromptController.CurrentSite.PortalId = portal.PortalId;
            DnnPromptController.CurrentPortal = DnnPromptController.CurrentSite.Portals[DnnPromptController.CurrentSite.PortalId];
        }

        protected Site GetSite()
        {
            if (DnnPromptController.CurrentSite == null)
            {
                InitializeSite();
            }
            return DnnPromptController.CurrentSite;
        }
    }

    public class Config
    {
        public string ApiUrl { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime? TokenExpiration { get; set; }
    }
}