using System.ComponentModel;
using System.Text.Json;
using Connect.DNN.Powershell.Core.Commands;
using DnnApiServer.Services;
using ModelContextProtocol.Server;

namespace DnnApiServer.Tools
{
    [McpServerToolType]
    public static class DnnTools
    {
        // Utility Tool
        [McpServerTool]
        [Description("Echoes the message back to the client.")]
        public static string Echo(string message)
        {
            return $"hello {message}";
        }

        // Other DNN tool categories will be added as needed
    }
} 