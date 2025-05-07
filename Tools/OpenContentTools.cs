using System.ComponentModel;
using System.Text.Json;
using Connect.DNN.Powershell.Common;
using DnnApiServer.Services;
using ModelContextProtocol.Server;

namespace DnnApiServer.Tools
{
    [McpServerToolType]
    public static class OpenContentTools
    {
        [McpServerTool]
        [Description("Get OpenContent module data")]
        public static string GetOpenContent(
            OpenContentService openContentService,
            [Description("Page ID")] int pageId,
            [Description("Module ID")] int moduleId)
        {
            try
            {
                var data = openContentService.GetOpenContent(pageId, moduleId);
                return data;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Update OpenContent module data")]
        public static string UpdateOpenContent(
            OpenContentService openContentService,
            [Description("Page ID")] int pageId,
            [Description("Module ID")] int moduleId,
            [Description("Content data to update")] string data)
        {
            try
            {
                var result = openContentService.UpdateOpenContent(pageId, moduleId, data);
                return result;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("List OpenContent items")]
        public static string ListOpenContentItems(
            OpenContentService openContentService,
            [Description("Page ID")] int pageId,
            [Description("Module ID")] int moduleId,
            [Description("Page index (0-based)")] int pageIndex = 0,
            [Description("Number of items per page")] int pageSize = 10,
            [Description("Filter expression")] string filter = null,
            [Description("Sort expression")] string sort = null)
        {
            try
            {
                var data = openContentService.ListOpenContentItems(pageId, moduleId, pageIndex, pageSize, filter.CheckNullString(), sort.CheckNullString());
                return data;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        [McpServerTool]
        [Description("Update a specific OpenContent item by ID")]
        public static string UpdateOpenContentItem(
            OpenContentService openContentService,
            [Description("Page ID")] int pageId,
            [Description("Module ID")] int moduleId,
            [Description("Item ID to update")] int itemId,
            [Description("Content data to update")] string data)
        {
            try
            {
                var result = openContentService.UpdateOpenContentItem(pageId, moduleId, itemId, data);
                return result;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
} 