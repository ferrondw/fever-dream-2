using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Yakanashe.Wiper;
using Yakanashe.Yautl;
using Yakapedia;
using EaseType = Yakanashe.Yautl.EaseType;

public class PortalMechanic : MonoBehaviour, IMechanic
{
    [SerializeField] private UnityEvent<GameObject> onPortalEnter;
    [SerializeField] private bool useDefaultLogic = true;

    [SerializeField] [Tooltip("Which scene to load, -1 for reloading the current scene")]
    private int sceneToLoad = -1;

    private Transition _transition;
    private Camera _camera;

    private void Start()
    {
        _transition ??= FindAnyObjectByType<Transition>();
        _camera ??= FindAnyObjectByType<Camera>();

        if (useDefaultLogic) onPortalEnter.AddListener(ReloadSceneAnimated);
    }

    public void OnEnter(GameObject other)
    {
        onPortalEnter.Invoke(other);
    }

    private void ReloadSceneAnimated(GameObject other)
    {
        other.TryGetComponent<PlayerMovement>(out var playerMovement);
        if (!playerMovement) return;

        other.TryGetComponent<Rigidbody2D>(out var playerRigidbody);
        if (!playerRigidbody) return;

        playerMovement.SetMovementState(MovementState.Locked);
        playerRigidbody.bodyType = RigidbodyType2D.Static;

        playerMovement.transform.MoveTo(transform.position, 0.5f, EaseType.InCubic);
        playerMovement.transform.EulerRotateTo(new Vector3(0, 0, 1000), 0.5f, EaseType.InCubic);
        playerMovement.transform.ScaleTo(Vector3.zero, 0.5f, EaseType.InCubic);
        _camera.OrthographicSizeTo(0.1f, 1f, EaseType.InCubic);
        _transition.In(0.3f, sceneToLoad == -1 ? Utility.ReloadCurrentScene : () => { SceneManager.LoadScene(sceneToLoad); });
    }
}