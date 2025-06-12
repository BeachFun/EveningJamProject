using R3;
using UnityEngine;

namespace Core
{
    public abstract class ManagerBase : MonoBehaviour, IManager
    {
        protected ReactiveProperty<LifecycleState> status = new();

        public ReadOnlyReactiveProperty<LifecycleState> Status => status.ToReadOnlyReactiveProperty();

        public abstract void Startup();

        protected virtual void Awake()
        {
            Status.Subscribe(OnStatusUpdated).AddTo(this);
            Startup();
        }

        private void OnStatusUpdated(LifecycleState status)
        {
            print($"{name} is {status}");
        }
    }
}
