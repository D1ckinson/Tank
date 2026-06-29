using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Tanks
{
    public class TankBullet : Bullet
    {
        private Vector3 _direction;

        private void Update()
        {
            transform.position += FlySpeed * Time.deltaTime * _direction;
        }

        protected override void OnTriggerEnter(Collider _)
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, DamageRadius);

            foreach (Collider collider in colliders)
            {
                if (collider.TryGetComponent(out IDamageable damageable))
                {
                    damageable.TakeDamage(Damage);
                }
            }

            this.Disable();
        }

        public override void Fly(Vector3 to)
        {
            _direction = (to - transform.position).normalized;
        }
    }
}
