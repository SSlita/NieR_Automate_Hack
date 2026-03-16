using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [Header("Paramètres")]
    [SerializeField] private float vitesse = 6f;
    [SerializeField] private float dureeDeVie = 5f;

    private Vector3 direction;

    void Start()
    {
        Destroy(gameObject, dureeDeVie);
    }

    public void Initialiser(Vector3 directionTir)
    {
        direction = directionTir.normalized;
    }

    void Update() // ← U majuscule
    {
        transform.position += direction * vitesse * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // ← P majuscule
        {
            PlayerHealth hp = other.GetComponent<PlayerHealth>();
            if (hp != null)
                hp.Hit(); // ← nom correct

            Destroy(gameObject);
            return;
        }

        Projectile projectile = other.GetComponent<Projectile>();
        if (projectile != null)
        {
            Destroy(projectile.gameObject);
            Destroy(gameObject);
        }
    }
}