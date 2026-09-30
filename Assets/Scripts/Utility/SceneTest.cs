using UnityEngine;
using UnityEngine.SceneManagement;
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
            transition.In(0.01f, () =>
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            });
        }
    }
}
