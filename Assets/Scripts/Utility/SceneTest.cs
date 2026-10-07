using UnityEngine;
using Yakanashe.Wiper;
using Yakanashe.Yautl;
using EaseType = Yakanashe.Yautl.EaseType;

public class SceneTest : MonoBehaviour
{
    private Transition _transition;
    private Camera _camera;

    private void Start()
    {
        _transition ??= FindAnyObjectByType<Transition>();
        _camera ??= FindAnyObjectByType<Camera>();
        
        _transition.Out(0.01f);
        var camOrtho = _camera.orthographicSize;
        _camera.OrthographicSizeTo(camOrtho * 0.6f, 0).OnComplete(() =>
        {
            _camera.OrthographicSizeTo(camOrtho, 0.5f, EaseType.OutCubic);
        });
    }
}