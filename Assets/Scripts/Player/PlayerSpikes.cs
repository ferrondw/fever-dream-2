using UnityEngine;

public class PlayerSpikes : MonoBehaviour
{
    [SerializeField] private new Rigidbody2D rigidbody;
    [SerializeField] private float velocityMultiplier;

    private void Update()
    {
        transform.Rotate(Vector3.back, rigidbody.velocityX * velocityMultiplier);
    }
}
