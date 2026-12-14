using System;

namespace EliteGalactic.Models
{

    public abstract class Ship : GameObject
    {
        public int Health { get; protected set; }
        public float Speed { get; set; }
        public event Action<int> HealthChanged;
        public bool IsDestroyed => Health <= 0;

        protected Ship(float x, float y, float width, float height, int health, float speed) : base(x, y, width, height)
        {
            Health = health;
            Speed = speed;
        }

        public void TakeDamage(int damage)
        {
            if (damage <= 0)
            {
                return;
            }
            Health = Math.Max(0, Health - damage);
            HealthChanged?.Invoke(Health);
        }
        public void AddHealth(int amount)
        {
            if (amount > 0)
            {
                Health += amount;
                HealthChanged?.Invoke(Health);
            }
        }
    }
}
