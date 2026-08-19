using JointMaster.Contracts;
using UnityEngine;

namespace JointMaster.Catapult
{
    public class CatapultArmLauncher : MonoBehaviour, ICatapultLauncher
    {
        [SerializeField] private SpringJoint _springJoint;
        [SerializeField] private Rigidbody _armBody;
        [SerializeField] private float _launchSpring = 2200f;
        [SerializeField] private float _launchDamper = 40f;
        [SerializeField] private float _minDistance;
        [SerializeField] private float _maxDistance = 0.25f;

        private bool _isReady = true;

        public void Launch()
        {
            if (!_isReady)
            {
                return;
            }

            _isReady = false;
            _armBody.WakeUp();
            _springJoint.minDistance = _minDistance;
            _springJoint.maxDistance = _maxDistance;
            _springJoint.spring = _launchSpring;
            _springJoint.damper = _launchDamper;
        }

        public void Prepare()
        {
            _isReady = true;
        }
    }
}
