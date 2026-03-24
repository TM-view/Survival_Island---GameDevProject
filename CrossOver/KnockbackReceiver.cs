using UnityEngine;

public class KnockbackReceiver : MonoBehaviour
{
    Vector2 velocity;
    float timer;

    void Update()
    {
        if (timer <= 0) return;

        timer -= Time.deltaTime;

        transform.position += (Vector3)(velocity * Time.deltaTime);

        if (timer <= 0)
            velocity = Vector2.zero;
    }

    public void ApplyKnockback(Vector2 dir, float force, float duration)
    {
        velocity = dir.normalized * force;
        timer = duration;
    }
}