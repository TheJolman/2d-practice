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
        Debug.Log("Bullet launched");
        _direction = dir.normalized;
        _timer = lifetime;
        rb.linearVelocity = _direction * speed;
    }
    
    void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= lifetime)
        {
            Destroy(gameObject);
        }

    }
}
