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
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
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
        if (Mode != rlacjfghks95_Define.InputMode.Player)
            return Vector2.zero;

        return _playerActions.Move.ReadValue<Vector2>();
    }

    public Vector2 ReadLook()
    {
        if (Mode != rlacjfghks95_Define.InputMode.Player)
            return Vector2.zero;

        return _playerActions.Look.ReadValue<Vector2>();
    }

    public bool WasDashPressedThisFrame()
    {
        if (Mode != rlacjfghks95_Define.InputMode.Player)
            return false;

        return _playerActions.Dash.WasPressedThisFrame();
    }

    public bool WasJumpPressedThisFrame()
    {
        if (Mode != rlacjfghks95_Define.InputMode.Player)
            return false;

        return _playerActions.Jump.WasPressedThisFrame();
    }

    public bool WasAttackPressedThisFrame()
    {
        if (Mode != rlacjfghks95_Define.InputMode.Player)
            return false;

        return _playerActions.Attack.WasPressedThisFrame();
    }

    public bool WasBazookaChargeStartedThisFrame()
    {
        if (Mode != rlacjfghks95_Define.InputMode.Player)
            return false;

        return _playerActions.Action.WasPressedThisFrame();
    }

    public bool IsBazookaChargeHeld()
    {
        if (Mode != rlacjfghks95_Define.InputMode.Player)
            return false;

        return _playerActions.Action.IsPressed();
    }

    public bool WasBazookaChargeReleasedThisFrame()
    {
        if (Mode != rlacjfghks95_Define.InputMode.Player)
            return false;

        return _playerActions.Action.WasReleasedThisFrame();
    }

    public bool WasActionPressedThisFrame()
    {
        if (Mode != rlacjfghks95_Define.InputMode.Player)
            return false;

        return _playerActions.Action.WasPressedThisFrame();
    }

    public bool WasInteractPressedThisFrame()
    {
        return WasActionPressedThisFrame();
    }

    public bool WasMenuPressedThisFrame()
    {
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    }

}
