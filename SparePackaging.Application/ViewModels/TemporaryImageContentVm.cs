namespace SparePackaging.Application.ViewModels
{
    public class TemporaryImageContentVm
    {
        public byte[] Content { get; set; } = Array.Empty<byte>();

        public string ContentType { get; set; } = null!;
    }
}