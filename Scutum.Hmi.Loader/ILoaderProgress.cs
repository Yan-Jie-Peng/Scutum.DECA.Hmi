namespace Scutum.Hmi.Loader
{
    internal interface ILoaderProgress
    {
        void SetStatus(string message);
        void SetProgress(int percent);
    }
}
