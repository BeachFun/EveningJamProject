using R3;
using Core;
using UnityEngine;
using System;

namespace Infrastructure
{
    public class InputService : ServiceBase
    {
        public ReactiveProperty<bool> EscapeIsDown { get; private set; } = new();
        public Action Interact { get; set; }
        public Action Sensors { get; set; }

        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            this.status.Value = LifecycleState.Started;
        }

        #endregion


        private void Update()
        {
            EscapeIsDown.Value = Input.GetKeyDown(KeyCode.Escape);

            if (Input.GetKeyDown(KeyCode.E))
            {
                Interact.Invoke();
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                Sensors.Invoke();
            }
        }
    }
}
