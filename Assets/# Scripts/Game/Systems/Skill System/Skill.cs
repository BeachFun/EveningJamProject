using Core.Gameplay;
using UnityEngine;

namespace Gameplay
{
    public abstract class Skill : MonoBehaviour, IActivatable, IDeactivable
    {
        public bool IsActive { get; protected set; }

        /// <summary>
        /// Включение/Активация работы скилла
        /// </summary>
        public virtual void Activate()
        {
            IsActive = true;
        }

        /// <summary>
        /// Отключение/Деактивация работы скилла
        /// </summary>
        public virtual void Deactivate()
        {
            IsActive = false;
        }
    }
}
