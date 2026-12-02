
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using UnityEngine.Rendering;

public class PlayerSwitcher : MonoBehaviour
{
    [Header("Switch Input")]
    [SerializeField] private InputActionReference switchAction;

    [Header("Player")]
    [SerializeField] private PlayerInputReader jodieInput;
    [SerializeField] private PlayerMovement jodieMovement;
    [SerializeField] private CinemachineCamera jodieCamera;

    [Header("Spirit")]
    [SerializeField] private SpiritInputReader spiritInput;
    [SerializeField] private SpiritMovement spiritMovement;
    [SerializeField] private CinemachineCamera spiritCamera;
    [SerializeField] private Volume spiritGlobalVolume;

    [Header("Camera Priority")]
    [SerializeField] private int activePriority = 20;
    [SerializeField] private int inactivePriority = 10;

    private bool controllingSpirit;

    private void OnEnable()
    {
        switchAction.action.Enable();
    }

    private void OnDisable()
    {
        switchAction.action.Disable();
    }

    private void Start()
    {
        SwitchToJodie();
    }

    private void Update()
    {
        if (switchAction.action.WasPressedThisFrame())
        {
            if (controllingSpirit)
                SwitchToJodie();
            else
                SwitchToSpirit();
        }
    }

    private void SwitchToJodie()
    {
        controllingSpirit = false;
        if (spiritGlobalVolume != null)
            spiritGlobalVolume.enabled = false;

        spiritMovement.SetAtPlayer(jodieMovement.transform);

        jodieInput.enabled = true;
        jodieMovement.enabled = true;

        spiritInput.enabled = false;
        spiritMovement.enabled = false;

        jodieCamera.Priority = activePriority;
        spiritCamera.Priority = inactivePriority;
    }

    private void SwitchToSpirit()
    {
        controllingSpirit = true;
        if (spiritGlobalVolume != null)
            spiritGlobalVolume.enabled = true;

        spiritMovement.SetAtPlayer(jodieMovement.transform);

        jodieInput.enabled = false;
        jodieMovement.enabled = false;

        spiritInput.enabled = true;
        spiritMovement.enabled = true;

        jodieCamera.Priority = inactivePriority;
        spiritCamera.Priority = activePriority;
    }
}
