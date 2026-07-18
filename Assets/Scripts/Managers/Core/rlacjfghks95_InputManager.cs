using UnityEngine;
using UnityEngine.InputSystem;

using InputActions = rlacjfghks95_InputSystem_Actions.rlacjfghks95_InputSystem_Actions;

public class rlacjfghks95_InputManager
{
    private InputActions _actions;
    private InputActions.PlayerActions _playerActions;

    public rlacjfghks95_Define.InputMode Mode { get; private set; } = rlacjfghks95_Define.InputMode.Player;

    public void Init()
    {
        _actions = new InputActions();
        _playerActions = _actions.Player;
        SetMode(rlacjfghks95_Define.InputMode.Player);
    }

    public void SetMode(rlacjfghks95_Define.InputMode mode)
    {
        Mode = mode;

        switch (mode)
        {
            case rlacjfghks95_Define.InputMode.Player:
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                _playerActions.Enable();
                break;
            case rlacjfghks95_Define.InputMode.UI:
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                _playerActions.Disable();
                break;
        }
    }

    public Vector2 ReadMove()
    {
        return _playerActions.Move.ReadValue<Vector2>();
    }

    public Vector2 ReadLook()
    {
        return _playerActions.Look.ReadValue<Vector2>();
    }

    public bool WasDashPressedThisFrame()
    {
        return _playerActions.Dash.WasPressedThisFrame();
    }

    public bool WasJumpPressedThisFrame()
    {
        return _playerActions.Jump.WasPressedThisFrame();
    }

    public bool WasAttackPressedThisFrame()
    {
        return _playerActions.Attack.WasPressedThisFrame();
    }

    public bool WasBazookaChargeStartedThisFrame()
    {
        return _playerActions.Action.WasPressedThisFrame();
    }

    public bool IsBazookaChargeHeld()
    {
        return _playerActions.Action.IsPressed();
    }

    public bool WasBazookaChargeReleasedThisFrame()
    {
        return _playerActions.Action.WasReleasedThisFrame();
    }

    public bool WasActionPressedThisFrame()
    {
        return _playerActions.Action.WasPressedThisFrame();
    }

    public bool WasInteractPressedThisFrame()
    {
        return WasActionPressedThisFrame();
    }

}
