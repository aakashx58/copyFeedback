using System;

namespace CopyFeedback.Services
{
    public interface IHookService
    {
        void Start();
        void Stop();
        event EventHandler CopyDetected;
    }
}
