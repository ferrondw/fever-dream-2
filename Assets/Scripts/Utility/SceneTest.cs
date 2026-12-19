using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yakanashe.Wiper;
using Yakanashe.Yautl;
using EaseType = Yakanashe.Yautl.EaseType;

public class SceneTest : MonoBehaviour
{
    private Transition _transition;
    [SerializeField] private Camera _camera;

    private void Start()
    {
        _transition ??= FindAnyObjectByType<Transition>();
        _camera ??= GameObject.FindWithTag("MainCamera").GetComponent<Camera>();

        _transition.Out(0.01f);
        var camOrtho = _camera.orthographicSize;
        _camera.OrthographicSizeTo(camOrtho * 0.6f, 0).OnComplete(() =>
        {
            _camera.OrthographicSizeTo(camOrtho, 0.5f, EaseType.OutCubic);
        });
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            _camera.OrthographicSizeTo(0.1f, 1f, EaseType.InCubic);
            _transition.In(0.3f, () => { SceneManager.LoadScene(0); });
        }
    }
}