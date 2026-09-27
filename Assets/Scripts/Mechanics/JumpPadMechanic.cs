using UnityEngine;

public class JumpPadMechanic : MonoBehaviour, IMechanic
{
    [SerializeField] private float strength = 5;
    
    public void OnEnter(GameObject other)
    {
        other.TryGetComponent<Rigidbody2D>(out var component);
        if (!component) return;
        
        component.velocity = new Vector2(component.velocity.x, strength);
    }
}
