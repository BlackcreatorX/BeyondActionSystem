
using UnityEngine;
using UnityEngine.InputSystem;

public class SpiritInputReader : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference ascendAction;
    [SerializeField] private InputActionReference descendAction;

    public Vector2 MoveInput => moveAction.action.ReadValue<Vector2>();
    public Vector2 LookInput => lookAction.action.ReadValue<Vector2>();

    public bool IsAscending => ascendAction.action.IsPressed();
    public bool IsDescending => DescendInput.IsPressed();

    private InputAction DescendInput =>
        descendAction.action.actionMap.FindAction("Descend", false) ?? descendAction.action;

    private void OnEnable()
    {
        moveAction.action.Enable();
        lookAction.action.Enable();
        ascendAction.action.Enable();
        DescendInput.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        lookAction.action.Disable();
        ascendAction.action.Disable();
        DescendInput.Disable();
    }
}
