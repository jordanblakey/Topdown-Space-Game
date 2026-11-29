using NUnit.Framework.Internal;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Obstacle : MonoBehaviour
{
    [SerializeField] float minSize = 0.5f;
    [SerializeField] float maxSize = 2.0f;
    [SerializeField] float minSpeed = 50f;
    [SerializeField] float maxSpeed = 200f;
    [SerializeField] float maxSpinSpeed = 10f;
    [SerializeField] GameObject impactEffectPrefab;

    Rigidbody2D rb;

    void Start()
    {
        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1);

        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        float randomSpeed = Random.Range(minSpeed, maxSpeed) / randomSize;

        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(randomDirection * randomSpeed);
        rb.AddTorque(randomTorque);
    }

    void Update()
    {
        if (rb.linearVelocity.magnitude < minSpeed)
        {
            rb.AddForce(rb.linearVelocity.normalized * 0.01f);

        }
        else if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, maxSpeed);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 contactPoint = collision.GetContact(0).point;
        GameObject impactEffect = Instantiate(impactEffectPrefab, contactPoint, Quaternion.identity);
        Destroy(impactEffect, 1f);
    }
}
