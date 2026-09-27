using UnityEngine;

public interface IMechanic
{
    void OnEnter(GameObject other) { }
    void OnStay(GameObject other) { }
    void OnExit(GameObject other) { }
}
