using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float shootCooldown;
    
    private bool _canShoot = true;
    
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
        bullet.Launch(direction);
        _canShoot = false;
        StartCoroutine(ShootCooldownCoroutine());
    }

    private IEnumerator ShootCooldownCoroutine()
    {
        yield return new WaitForSeconds(shootCooldown);
        _canShoot = true;
    }
    
    // Update is called once per frame
    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse.leftButton.wasPressedThisFrame && _canShoot)
        {
            var mousePos = mouse.position.ReadValue();
            Shoot(mousePos);
        }
    }

}
