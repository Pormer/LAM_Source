using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class LevelScale : MonoBehaviour
{
    [SerializeField] private CinemachineConfiner2D scaleSetCinema;
    [SerializeField] private List<PolygonCollider2D> levelScaleCol;

    private void Awake()
    {
        LevelManager.Instance.OnCurrentFloorChange += HandleSetScale;
        HandleSetScale();
    }

    private void HandleSetScale()
    {
        scaleSetCinema.m_BoundingShape2D = levelScaleCol[LevelManager.Instance.CurrentFloor];
    }
}
