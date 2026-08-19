using JointMaster.Contracts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace JointMaster.Input
{
    public class KeyboardGameplayInput : MonoBehaviour
    {
        [SerializeField] private UnityEngine.InputSystem.Key _swingKey = UnityEngine.InputSystem.Key.Space;
        [SerializeField] private UnityEngine.InputSystem.Key _launchKey = UnityEngine.InputSystem.Key.E;
        [SerializeField] private UnityEngine.InputSystem.Key _resetKey = UnityEngine.InputSystem.Key.R;

        private ISwingActuator _swingActuator;
        private ICatapultLauncher _catapultLauncher;
        private ICatapultResetter _catapultResetter;

        public void Construct(
            ISwingActuator swingActuator,
            ICatapultLauncher catapultLauncher,
            ICatapultResetter catapultResetter)
        {
            _swingActuator = swingActuator;
            _catapultLauncher = catapultLauncher;
            _catapultResetter = catapultResetter;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null
                || _swingActuator == null
                || _catapultLauncher == null
                || _catapultResetter == null)
            {
                return;
            }

            if (keyboard[_swingKey].wasPressedThisFrame)
            {
                _swingActuator.Impulse();
            }

            if (keyboard[_launchKey].wasPressedThisFrame)
            {
                _catapultLauncher.Launch();
            }

            if (keyboard[_resetKey].wasPressedThisFrame)
            {
                _catapultResetter.ResetToReady();
            }
        }
    }
}
