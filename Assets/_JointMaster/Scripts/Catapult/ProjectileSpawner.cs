using UnityEngine;

namespace JointMaster.Catapult
{
    public class ProjectileSpawner : MonoBehaviour
    {
        [SerializeField] private Rigidbody _projectilePrefab;
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private float _projectileMass = 0.22f;
        [SerializeField] private float _replaceDistance = 0.45f;

        private Rigidbody _lastSpawned;

        public void Spawn()
        {
            Physics.SyncTransforms();
            ReplaceIfStillInSpoon();

            Rigidbody projectile = Instantiate(
                _projectilePrefab,
                _spawnPoint.position,
                Quaternion.identity);
            projectile.mass = _projectileMass;
            projectile.linearVelocity = Vector3.zero;
            projectile.angularVelocity = Vector3.zero;
            projectile.WakeUp();
            _lastSpawned = projectile;
        }

        private void ReplaceIfStillInSpoon()
        {
            if (_lastSpawned == null)
            {
                return;
            }

            float distance = Vector3.Distance(_lastSpawned.position, _spawnPoint.position);
            if (distance < _replaceDistance)
            {
                Destroy(_lastSpawned.gameObject);
                _lastSpawned = null;
            }
        }
    }
}
