using System;
using UnityEngine;

[ExecuteAlways]
public class TeleporterLine : MonoBehaviour
{
    [SerializeField] private Transform teleporterIn;
    [SerializeField] private Transform teleporterOut;
    [SerializeField] private bool autoSetPositions = true;

    private LineRenderer _lineRenderer;

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }

    private void LateUpdate()
    {
        if (!teleporterOut || !teleporterIn || !autoSetPositions) return;
        _lineRenderer.SetPositions(new[] { teleporterIn.position, teleporterOut.position });
    }
}