using UnityEngine;
using UnityEngine.InputSystem;

public class Shooting : MonoBehaviour
{
    [Header("SHOOTING")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 5f;
    public bool rotateToMouse = true;

    [Tooltip("True = tahan klik untuk auto-fire | False = klik sekali tembak sekali")]
    public bool autoFire = false;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip attackSound;

    private float fireCooldown = 0f;
    private Camera mainCamera;
    private bool shootHeld = false;
    private Mouse mouse;

    private void Awake()
    {
        mainCamera = Camera.main;
        mouse = Mouse.current;

        if (firePoint == null)
        {
            GameObject fp = new GameObject("FirePoint");
            fp.transform.SetParent(transform);
            fp.transform.localPosition = new Vector3(0.7f, 0f, 0f);
            firePoint = fp.transform;
        }
    }

    private void Update()
    {
        if (rotateToMouse)
            AimAtMouse();

        if (fireCooldown > 0f)
            fireCooldown -= Time.deltaTime;

        if (mouse != null)
            shootHeld = mouse.leftButton.isPressed;

        if (autoFire && shootHeld && fireCooldown <= 0f)
            Fire();
    }

    // INPUT CALLBACKS 

    public void OnShoot(InputValue value)
    {
        if (value.isPressed)
        {
            shootHeld = true;

            if (!autoFire && fireCooldown <= 0f)
                Fire();
        }
        else
        {
            shootHeld = false;
        }
    }

    // FIRE

    private void Fire()
    {
        if (bulletPrefab == null)
        {
            return;
        }

        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        fireCooldown = 1f / fireRate;

        
        if (audioSource != null && attackSound != null)
            audioSource.PlayOneShot(attackSound);
    }

    // AIM

    private void AimAtMouse()
    {
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseWorld.z = 0f;

        Vector2 direction = (mouseWorld - firePoint.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}