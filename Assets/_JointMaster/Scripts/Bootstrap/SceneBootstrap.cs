using JointMaster.Catapult;
using JointMaster.Input;
using JointMaster.Swing;
using UnityEngine;

namespace JointMaster.Bootstrap
{
    [DefaultExecutionOrder(-100)]
    public class SceneBootstrap : MonoBehaviour
    {
        [SerializeField] private KeyboardGameplayInput _input;
        [SerializeField] private SwingHingeActuator _swingActuator;
        [SerializeField] private CatapultArmLauncher _catapultLauncher;
        [SerializeField] private CatapultArmResetter _catapultResetter;
        [SerializeField] private int _solverIterations = 24;
        [SerializeField] private int _solverVelocityIterations = 12;

        private void Awake()
        {
            Physics.defaultSolverIterations = _solverIterations;
            Physics.defaultSolverVelocityIterations = _solverVelocityIterations;
            _input.Construct(_swingActuator, _catapultLauncher, _catapultResetter);
        }

        private void Start()
        {
            _catapultResetter.ResetToReady();
        }
    }
}
