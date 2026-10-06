using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MoveWithMechanic : MonoBehaviour, IMechanic
{
    private readonly List<Rigidbody2D> _movingChildren = new();
    private Rigidbody2D _rigidbody;
    private Vector2 _positionLastFrame;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _positionLastFrame = _rigidbody.position;
    }

    private void FixedUpdate()
    {
        var delta = _rigidbody.position - _positionLastFrame;
        
        foreach (var child in _movingChildren)
        {
            child.position += delta;
        }

        _positionLastFrame = _rigidbody.position;
    }

    public void OnEnter(GameObject other)
    {
        other.TryGetComponent<Rigidbody2D>(out var component);
        if (!component) return;

        _movingChildren.Add(component);
    }

    public void OnExit(GameObject other)
    {
        other.TryGetComponent<Rigidbody2D>(out var component);
        if (!component) return;

        _movingChildren.Remove(component);
    }
}
