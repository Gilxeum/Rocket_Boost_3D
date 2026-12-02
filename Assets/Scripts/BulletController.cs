using System;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Bullet settings")]
    [SerializeField] private float bulletLifeTime = 1f;

    private Rigidbody rb;

    private void Awake()
    {
         rb = GetComponent<Rigidbody>();
    }


    private void Update()
    {
        if (rb.linearVelocity != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(rb.linearVelocity);
        }
    }

    private void OnEnable()
    {
        Invoke(nameof(DeactivateBullet), bulletLifeTime);
    }


    private void DeactivateBullet()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        DeactivateBullet();

        switch(other.tag)
        {
            case "Barrel":
               other.GetComponent<BarrelController>().DestroyObject();
            break;
            case "Enemy":
                other.GetComponent<HealthManager>().TakeDamage(20);
                break;
            case "Player":
                other.GetComponent<CollisionManager>().TakeDamage();
                break;
            default:
            case "Explosion":
                break; 
        }

        
    }
}
