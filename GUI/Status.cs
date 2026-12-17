
namespace dlCentral.GUI {
    public enum DownloadStatusStatus {
        Error,
        Succesful,
        Canceled,
        AlreadyExists
    }
    public struct DownloadStatus
    {
        public int Index { get; set; }
        public DownloadStatusStatus Status { get; set; }
        public string Error { get; set; }
    }
    public enum DeleteStatusStatus {
        Error,
        Succesful
    }
    public struct DeleteStatus {
        public string FullFileName { get; set; }
        public DeleteStatusStatus Status { get; set; }
        public string Error { get; set; }
    }
}