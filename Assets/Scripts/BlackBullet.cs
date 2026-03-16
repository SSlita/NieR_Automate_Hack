// Fichier : Assets/Scripts/BlackBullet.cs
// Boule noire tirée par l'ennemi statique.
// INDESTRUCTIBLE par les projectiles du joueur.
// Inflige des dégâts au joueur si elle le touche.

using UnityEngine;

public class BlackBullet : MonoBehaviour
{
    [Header("Paramètres")]
    [SerializeField] private float vitesse = 5f;
    [SerializeField] private float dureeDeVie = 6f;

    private Vector3 direction;

    void Start()
    {
        Destroy(gameObject, dureeDeVie);
    }

    public void Initialiser(Vector3 directionTir)
    {
        direction = directionTir.normalized;
    }

    void Update()
    {
        transform.position += direction * vitesse * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        // Touche le joueur → dégâts
        if (other.CompareTag("Player"))
        {
            PlayerHealth hp = other.GetComponent<PlayerHealth>();
            if (hp != null)
                hp.Hit();

            Destroy(gameObject);
            return;
        }

        // ⚠️ On NE détruit PAS si c'est un projectile du joueur
        // La boule noire est indestructible — elle ignore les projectiles
    }
}
