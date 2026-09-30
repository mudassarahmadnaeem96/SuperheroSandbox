using UnityEngine;

namespace Superhero.Powers
{
    public abstract class Power : MonoBehaviour
    {
        public bool IsActive { get; private set; }

        public virtual void Activate()
        {
            IsActive = true;
        }

        public virtual void Deactivate()
        {
            IsActive = false;
        }

        public virtual void Tick(float deltaTime)
        {
        }
    }
}