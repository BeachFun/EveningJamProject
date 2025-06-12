using R3;
using Core;
using UnityEngine;

namespace Infrastructure
{
    public class InputService : ServiceBase
    {
        public ReactiveProperty<bool> EscapeIsDown { get; private set; } = new();


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            this.status.Value = LifecycleState.Started;
        }

        #endregion


        private void Update()
        {
            EscapeIsDown.Value = Input.GetKeyDown(KeyCode.Escape);
        }
    }
}
