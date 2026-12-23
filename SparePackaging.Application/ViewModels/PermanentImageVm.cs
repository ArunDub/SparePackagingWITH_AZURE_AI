namespace SparePackaging.Application.ViewModels
{
    public class PermanentImageVm
    {
        public string FileName { get; set; } = null!;

        public string ImagePath { get; set; } = null!;

        public string ImageType { get; set; } = null!;

        public byte ImageSequence { get; set; }
    }
}