using System;
using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float shootInterval = 2f;
    [SerializeField] private GameObject gunHolder;
    [SerializeField] private Transform shootPoint;



    private Transform playerTransform;
    private float lastShotTime = 0f;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (playerTransform != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            gunHolder.transform.LookAt(playerTransform.position);
            if (distanceToPlayer <= detectionRange && Time.time - lastShotTime >= shootInterval)
            {
                ShootAtPlayer();
                lastShotTime = Time.time;
            }
        }

    }

    private void ShootAtPlayer()
    {
        Vector3 direction = (playerTransform.position - shootPoint.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.LookRotation(playerTransform.position));
        bullet.GetComponent<Rigidbody>().linearVelocity = direction * 10f; // Adjust speed as needed
        Debug.Log("Enemy shot at player!");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
