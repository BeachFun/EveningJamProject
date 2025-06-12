using R3;

namespace Core
{
    public interface IManager
    {
        ReadOnlyReactiveProperty<LifecycleState> Status { get; }

        /// <summary>
        /// Инициализация менеджера
        /// </summary>
        void Startup();
    }
}
