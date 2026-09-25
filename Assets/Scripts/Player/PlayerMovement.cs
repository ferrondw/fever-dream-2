using System;
using UnityEngine;
using Yakapedia;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private MovementState movementState;
    [SerializeField] private float movementSpeed = 8f;
    [SerializeField] private float gravityScale = 0.5f;

    private Rigidbody2D _rigidBody;
    private float _halfScreenWidth;

    private void Awake()
    {
        _halfScreenWidth = Screen.width * 0.5f;
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        _rigidBody.velocity = Input.touchCount > 0 && !Utility.IsFingerTouchingLayer("UI")
            ? new Vector2(Input.GetTouch(0).position.x < _halfScreenWidth ? -movementSpeed : movementSpeed,
                _rigidBody.velocity.y)
            : new Vector2(0, _rigidBody.velocity.y);
    }
}