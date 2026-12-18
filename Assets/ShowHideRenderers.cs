using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ShowHideRenderers : MonoBehaviour
{
    private List<Renderer> _renderers = new List<Renderer>();
    private List<Canvas> _canvases = new List<Canvas>();

    private bool _isVisible = false;
    
    void Awake()
    {
        _renderers = GetComponentsInChildren<Renderer>().ToList();
        _canvases = GetComponentsInChildren<Canvas>().ToList();
        
        SetAllVisible(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            _isVisible = !_isVisible;
            SetAllVisible(_isVisible);
        }
    }

    void SetAllVisible(bool visible)
    {
        foreach (var r in _renderers)
        {
            r.enabled = visible;
        }
        
        foreach (var c in _canvases)
        {
            c.enabled = visible;
        }
    }
}
