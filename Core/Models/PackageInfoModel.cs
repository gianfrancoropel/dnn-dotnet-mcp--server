namespace Connect.DNN.Powershell.Core.Models
{
    public class PackageInfoModel
    {
        public int PackageId { get; set; }
        public string Name { get; set; }
        public string FriendlyName { get; set; }
        public string Version { get; set; }
        public string Description { get; set; }
        public string InUse { get; set; }
        public string Url { get; set; }
        public bool CanDelete { get; set; }
    }
}
