using System;
using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class Handle : MonoBehaviour
{
    [SerializeField] private Transform handleCenter;
    [SerializeField] private float offset;
    
    private Vector2 _mousePos;
    private bool _shaking;
    private bool _shaked;
    
    void Update()
    {
        if (DOTweenPrac.Instance.IsGameOver) return;
        _mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        var vec = _mousePos - (Vector2)handleCenter.position;
        var zAngle = Mathf.Atan2(vec.y, vec.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, zAngle - offset);

        if (_shaking && !_shaked)
        {
            _shaked = true;
            transform
                .DOMove(transform.position + Vector3.up * 0.2f, 0.1f)
                .SetLoops(-1, LoopType.Yoyo);
        }
    }

    public void BecomeShakingHandle()
    {
        _shaking = true;
    }
}
