using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    
    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void Shoot(Vector2 targetPos)
    {
        
        Vector2 mouseWorld = _camera.ScreenToWorldPoint(targetPos);
        var direction = mouseWorld - new Vector2(firePoint.position.x, firePoint.position.y);
        direction.Normalize();

        var bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        bullet.transform.right = direction;
        bullet.Launch(direction);
    }
    // Update is called once per frame
    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse.leftButton.wasPressedThisFrame)
        {
            var mousePos = mouse.position.ReadValue();
            // Debug.Log("Shooting bullet...");
            Shoot(mousePos);
        }
    }

}
