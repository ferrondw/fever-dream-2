using UnityEngine;
using Yakanashe.Wiper;
using Yakapedia;

public class SceneTest : MonoBehaviour
{
    public Transition transition;

    private void Start()
    {
        transition.Out(0.01f);
}

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            transition.In(0.01f, Utility.ReloadCurrentScene);
        }
    }
}
