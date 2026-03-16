// Fichier : Assets/Scripts/ZoneExplosion.cs
// Zone d'onde de choc déclenchée quand le joueur est touché.
// Grandit rapidement, détruit les boules ennemies et blesse les ennemis proches.

using UnityEngine;

public class ZoneExplosion : MonoBehaviour
{
    [Header("Paramètres")]
    [SerializeField] private float rayonFinal = 5f;
    [SerializeField] private float vitesseExpansion = 15f;  // Vitesse de croissance
    [SerializeField] private float dureeDeVie = 0.4f;       // Durée avant destruction

    private float timerVie;
    private bool explosionTerminee = false;

    // ============================================================
    // INITIALISATION
    // ============================================================

    void Start()
    {
        timerVie = dureeDeVie;

        // On démarre tout petit
        transform.localScale = Vector3.zero;

        // On détecte immédiatement tout ce qui est déjà dans la zone
        DeclenquerExplosionInstantanee();
    }

    // ============================================================
    // EXPANSION VISUELLE
    // ============================================================

    void Update()
    {
        timerVie -= Time.deltaTime;

        if (timerVie <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        // On fait grandir la sphère progressivement
        float scaleActuelle = transform.localScale.x;
        float scaleFinale = rayonFinal * 2f;  // Scale = diamètre = rayon * 2

        if (scaleActuelle < scaleFinale)
        {
            float nouvelleScale = Mathf.MoveTowards(
                scaleActuelle,
                scaleFinale,
                vitesseExpansion * Time.deltaTime
            );
            transform.localScale = Vector3.one * nouvelleScale;
        }

        // On fait disparaître progressivement (fade out)
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            float alpha = timerVie / dureeDeVie;  // 1 → 0
            Color c = rend.material.color;
            c.a = alpha * 0.4f;
            rend.material.color = c;
        }
    }

    // ============================================================
    // DÉTECTION DES OBJETS DANS LA ZONE
    // ============================================================

    /// <summary>
    /// Détecte immédiatement tout ce qui est dans le rayon au moment du spawn.
    /// Nécessaire car OnTriggerEnter ne détecte pas les objets déjà présents.
    /// </summary>
    private void DeclenquerExplosionInstantanee()
    {
        // OverlapSphere retourne tous les colliders dans un rayon donné
        Collider[] objetsProches = Physics.OverlapSphere(
            transform.position,
            rayonFinal
        );

        foreach (Collider col in objetsProches)
        {
            TraiterCollision(col);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        TraiterCollision(other);
    }

    private void TraiterCollision(Collider other)
    {
        // Détruit les boules ennemies
        EnemyBullet boule = other.GetComponent<EnemyBullet>();
        if (boule != null)
        {
            Destroy(boule.gameObject);
            return;
        }

        // Inflige 1 dégât aux ennemis
        EnemyController ennemi = other.GetComponent<EnemyController>();
        if (ennemi != null)
        {
            ennemi.Die();
        }
    }
}