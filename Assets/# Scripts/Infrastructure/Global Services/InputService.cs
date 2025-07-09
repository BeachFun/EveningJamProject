using Core;
using System;
using UnityEngine;
using R3;

namespace Infrastructure
{
    /// <summary>
    /// Сервис считывающий ввод пользователя во время игры
    /// </summary>
    public class InputService : ServiceBase // TODO: стоит ли делать локальным?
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
