using UnityEngine;

[ExecuteAlways]
public class RectChildScaler : MonoBehaviour
{
    [SerializeField] private float padding = 0.3f;
    [SerializeField] private bool useScaler = true;
    
    private void LateUpdate()
    {
        if (!useScaler) return;
        
        var localScale = Vector2.Max(Vector2.zero, Vector2.one - new Vector2(padding, padding) / transform.parent.localScale);
        transform.localScale = localScale;
    }
}
