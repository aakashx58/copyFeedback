namespace CopyFeedback.Services
{
    public interface IClipboardService
    {
        string GetText();
        bool ContainsText();
    }
}
