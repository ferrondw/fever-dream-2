using UnityEngine;
using Yakapedia;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D RigidBody;
    
    [SerializeField] private MovementState movementState;
    [SerializeField] private float movementSpeed = 8f;
    [SerializeField] private float gravityScale = 0.5f;

    private float _halfScreenWidth;
    
    [HideInInspector] public Vector3 DefaultScale;

    private void Awake()
    {
        _halfScreenWidth = Screen.width * 0.5f;
        RigidBody = GetComponent<Rigidbody2D>();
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

        RigidBody.velocity = new Vector2(horizontalSpeed, RigidBody.velocity.y);
    }

    public void SetMovementState(MovementState state)
    {
        Debug.Log("Player movement state externally changed!");
        
        RigidBody.isKinematic = state == MovementState.Locked;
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