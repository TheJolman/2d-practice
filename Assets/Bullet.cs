using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float lifetime;
    [SerializeField] private Rigidbody2D rb;

    private Vector2 _direction;
    private float _timer;

    public void Launch(Vector2 dir)
    {
        _direction = dir.normalized;
        _timer = lifetime;
        transform.up = _direction;
        rb.linearVelocity = _direction * speed;
    }
    
    void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0)
        {
            Destroy(gameObject);
        }
    }
}
