using System;
using UnityEngine;
using DG.Tweening;

public class Cream : MonoBehaviour
{
    public float yMin;

    private bool _gameOver;
    private bool _jumpCream;
    
    private void Update()
    {
        if (_gameOver) return;
        if (transform.position.y < yMin)
        {
            _gameOver = true;
            DOTweenPrac.Instance.GameOver(transform.position);
        }
    }

    public void Weird()
    {
        transform
            .DOScale(transform.localScale * 1.5f, 0.5f)
            .SetLoops(5, LoopType.Yoyo);
    }

    public void ScaleUp()
    {
        transform
            .DOScale(transform.localScale * 1.3f, 2f)
            .SetEase(Ease.OutBounce);
    }

    public void Jump()
    {
        GetComponent<Rigidbody2D>().AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
    }

    public void BecomeJumpCream()
    {
        _jumpCream = true;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (_jumpCream)
        {
            Jump();
        }
    }
}
