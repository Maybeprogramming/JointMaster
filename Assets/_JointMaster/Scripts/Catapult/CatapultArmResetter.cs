using JointMaster.Contracts;
using UnityEngine;

namespace JointMaster.Catapult
{
    public class CatapultArmResetter : MonoBehaviour, ICatapultResetter
    {
        [SerializeField] private Rigidbody _armBody;
        [SerializeField] private SpringJoint _springJoint;
        [SerializeField] private CatapultArmLauncher _launcher;
        [SerializeField] private ProjectileSpawner _projectileSpawner;
        [SerializeField] private Vector3 _restLocalPosition = new Vector3(0f, 0.72f, 0f);
        [SerializeField] private Vector3 _restLocalEulerAngles = new Vector3(0f, 0f, 150f);
        [SerializeField] private float _restMaxDistance = 20f;

        private void Awake()
        {
            Transform armTransform = _armBody.transform;
            _restLocalPosition = armTransform.localPosition;
            _restLocalEulerAngles = armTransform.localEulerAngles;
        }

        public void ResetToReady()
        {
            _springJoint.spring = 0f;
            _springJoint.damper = 0f;
            _springJoint.maxDistance = _restMaxDistance;

            _armBody.linearVelocity = Vector3.zero;
            _armBody.angularVelocity = Vector3.zero;
            _armBody.isKinematic = true;

            Transform armTransform = _armBody.transform;
            armTransform.localPosition = _restLocalPosition;
            armTransform.localRotation = Quaternion.Euler(_restLocalEulerAngles);
            Physics.SyncTransforms();

            _armBody.isKinematic = false;
            _armBody.linearVelocity = Vector3.zero;
            _armBody.angularVelocity = Vector3.zero;
            _armBody.WakeUp();

            _launcher.Prepare();
            _projectileSpawner.Spawn();
        }
    }
}
