using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Paramètre")]
    [SerializeField]
    private float vitesse = 20f;

    [SerializeField]
    private float dureeDeVie = 3f;

    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, dureeDeVie);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.forward * vitesse * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        // On ignore le bouclier
        if (other.gameObject.layer == LayerMask.NameToLayer("Bouclier"))
        {
            Destroy(gameObject);
            return;
        }

        // On cherche n'importe quel ennemi via l'interface IDamageable
        IDamageable ennemi = other.GetComponent<IDamageable>();
        if (ennemi != null)
        {
            // Vérifie que ce n'est pas le bouclier parent
            EnemyShielded shielded = other.GetComponent<EnemyShielded>();
            if (shielded != null && !shielded.EstVulnerable(transform.position))
                return;

            ennemi.Die();
            Destroy(gameObject);
            return;
        }

        // Détruit les boules oranges
        EnemyBullet boule = other.GetComponent<EnemyBullet>();
        if (boule != null)
        {
            Destroy(boule.gameObject);
            Destroy(gameObject);
        }
    }
}
