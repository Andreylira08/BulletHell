using UnityEngine;

public class Bullet : MonoBehaviour
{
    private const float MAX_LIFE_TIME = 3f;
    private float _lifeTime = 0f;
    public Vector3 Velocity;

    private void OnEnable()
    {
        if (BulletCounter.Instance != null)
            BulletCounter.Instance.IncrementBulletCount();
    }

    private void OnDisable()
    {
        if (BulletCounter.Instance != null)
            BulletCounter.Instance.DecrementBulletCount();
    }

    void Update()
    {
        transform.position += Velocity * Time.deltaTime;
        _lifeTime += Time.deltaTime;

        if (_lifeTime > MAX_LIFE_TIME)
            Disable();
    }

    private void Disable()
    {
        _lifeTime = 0f;
        gameObject.SetActive(false);
    }
}