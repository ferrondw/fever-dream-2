using UnityEngine;
using Yakapedia;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private MovementState movementState;
    [SerializeField] private float movementSpeed = 8f;
    [SerializeField] private float gravityScale = 0.5f;

    private Rigidbody2D _rigidBody;
    private float _halfScreenWidth;
    
    [HideInInspector] public Vector3 DefaultScale;

    private void Awake()
    {
        _halfScreenWidth = Screen.width * 0.5f;
        _rigidBody = GetComponent<Rigidbody2D>();
        DefaultScale = transform.localScale;
    }

    private void FixedUpdate()
    {
        if (movementState == MovementState.Locked)
        {
            return;
        }

        movementState = GetStateByKeyboardInput();

        var horizontalSpeed = movementState switch
        {
            MovementState.Left => -movementSpeed,
            MovementState.Right => movementSpeed,
            _ => 0
        };

        _rigidBody.velocity = new Vector2(horizontalSpeed, _rigidBody.velocity.y);
    }

    public void SetMovementState(MovementState state)
    {
        Debug.Log("Player movement state externally changed!");
        
        _rigidBody.isKinematic = state == MovementState.Locked;
        movementState = state;
    }

    private MovementState GetStateByInput()
    {
        if (Input.touchCount <= 0 || Utility.IsFingerTouchingLayer("UI")) return MovementState.Idle;
        
        return Input.GetTouch(0).position.x < _halfScreenWidth ? MovementState.Left : MovementState.Right;
    }
    
    private MovementState GetStateByKeyboardInput()
    {
        if (!Input.anyKey || Input.GetAxisRaw("Horizontal") == 0) return MovementState.Idle;
        
        return Input.GetAxisRaw("Horizontal") < 0 ? MovementState.Left : MovementState.Right;
    }
}