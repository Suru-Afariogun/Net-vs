using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Vector2 direction;
    public float speed = 6f;

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
{
    Health h = other.GetComponent<Health>();
    if (h != null)
    {
        h.TakeDamage(1);
        Destroy(gameObject);
    }
}

}
