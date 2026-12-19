using UnityEngine;
using UnityEngine.UI;
using Yakanashe.Yautl;

public class Minimap : MonoBehaviour
{
    [SerializeField] private Camera minimapCamera;
    [SerializeField] private Transform marker;
    [SerializeField] private Image markerImage;
    [SerializeField] private Image mapImage;
    [SerializeField] private float movementThreshold = 3f;
    [SerializeField] private float showDelay = 1f;
    [SerializeField] private float fadeDuration = 0.3f;

    private Color _markerColor;
    private Color _mapColor;
    private Rigidbody2D _markerRigidbody;
    private Bounds _levelBounds;
    private float _lastMovement;
    private bool _shown = true;

    private void Start()
    {
        _markerColor = markerImage.color;
        _mapColor = mapImage.color;
        _markerRigidbody = marker.GetComponent<Rigidbody2D>();
        // Hide();
    }

    private void Update()
    {
        // if (_markerRigidbody.velocity.magnitude > movementThreshold)
        // {
        //     _lastMovement = Time.time;
        //
        //     if (_shown)
        //         Hide();
        // }
        //
        // if (Time.time - _lastMovement > showDelay && !_shown)
        // {
        //     Show();
        // }
        
        if(_shown) UpdateTarget();
    }

    private void Show()
    {
        UpdateTarget();

        markerImage.ColorTo(_markerColor, fadeDuration);
        mapImage.ColorTo(_mapColor, fadeDuration);
        _shown = true;
    }

    private void Hide()
    {
        markerImage.ColorTo(Color.clear, fadeDuration);
        mapImage.ColorTo(Color.clear, fadeDuration);
        _shown = false;
    }

    private void UpdateTarget()
    {
        var viewport = minimapCamera.WorldToViewportPoint(marker.position);
        var rect = mapImage.rectTransform.rect;
        var localPosition = new Vector3(Mathf.Lerp(rect.xMin, rect.xMax, viewport.x), Mathf.Lerp(rect.yMin, rect.yMax, viewport.y), 0f);

        markerImage.rectTransform.position = mapImage.rectTransform.TransformPoint(localPosition);
    }
}