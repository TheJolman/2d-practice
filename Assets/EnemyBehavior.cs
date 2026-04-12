using UnityEngine;
using System.Collections;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float straightLineTime;
    private Transform _playerTransform;
    private Rigidbody2D _rb;
    private Vector3 _target;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.bodyType = RigidbodyType2D.Kinematic;
        _playerTransform = GameObject.FindWithTag("Player").transform;
        _target = _playerTransform.position;
        StartCoroutine(TargetSelectCoroutine());
    }
    
    private IEnumerator TargetSelectCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(straightLineTime);
            _target = _playerTransform.position;
            // Debug.Log("Changing target position...");
        }
    }

    void FixedUpdate()
    {
        // Vector3 newPos = Vector3.SmoothDamp(
        //     _rb.position,
        //     _target,
        //     ref velocity,
        //     smoothTime
        // );
        // _rb.MovePosition(_target);
    }
}
