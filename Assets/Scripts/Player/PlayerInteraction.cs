using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.gameObject.TryGetComponent<IMechanic>(out var component)) return;
        component.OnEnter(gameObject);
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (!other.gameObject.TryGetComponent<IMechanic>(out var component)) return;
        component.OnStay(gameObject);
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (!other.gameObject.TryGetComponent<IMechanic>(out var component)) return;
        component.OnExit(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.TryGetComponent<IMechanic>(out var component)) return;
        component.OnEnter(gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.gameObject.TryGetComponent<IMechanic>(out var component)) return;
        component.OnStay(gameObject);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.gameObject.TryGetComponent<IMechanic>(out var component)) return;
        component.OnExit(gameObject);
    }
}