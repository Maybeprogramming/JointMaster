using JointMaster.Contracts;
using UnityEngine;

namespace JointMaster.Swing
{
    public class SwingHingeActuator : MonoBehaviour, ISwingActuator
    {
        [SerializeField] private Rigidbody _seatBody;
        [SerializeField] private float _pushImpulse = 5f;

        public void Impulse()
        {
            float velocityX = _seatBody.linearVelocity.x;
            float direction = Mathf.Abs(velocityX) < 0.08f ? 1f : Mathf.Sign(velocityX);
            _seatBody.AddForce(Vector3.right * (_pushImpulse * direction), ForceMode.Impulse);
            _seatBody.WakeUp();
        }
    }
}
