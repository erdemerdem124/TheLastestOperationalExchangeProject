using System.Threading.Tasks;

namespace UMS.Common.Base.Abstract
{
    public interface IInitializable
    {
        bool IsInitialized { get; set; }
        public abstract Task InitializeAsync();
        public abstract Task DeinitializeAsync();
    }
}
