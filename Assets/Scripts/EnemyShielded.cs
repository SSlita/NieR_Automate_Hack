// Fichier : Assets/Scripts/EnemyShielded.cs
// Ennemi blindé avec un bouclier devant lui.
// Vulnérable UNIQUEMENT par derrière.
// Se déplace vers le joueur comme l'ennemi de base.

using UnityEngine;

public class EnemyShielded : MonoBehaviour, IDamageable
{
    [Header("Déplacement")]
    [SerializeField]
    private float speed = 3f;

    [Header("Tir par rafales")]
    [SerializeField]
    private int bouleParRafale = 2;

    [SerializeField]
    private float intervalleRafale = 0.25f;

    [SerializeField]
    private float pauseEntreRafales = 3f;

    [SerializeField]
    private float distanceTir = 8f;

    [SerializeField]
    private GameObject ennemyBullet;

    [Header("Bouclier")]
    [Tooltip("Glissez ici le GameObject Bouclier enfant")]
    [SerializeField]
    private GameObject bouclier;

    [Header("Audio")]
    [SerializeField]
    private AudioClip sonTir;

    [SerializeField]
    private AudioClip sonMort;

    // ============================================================
    // VARIABLES PRIVÉES
    // ============================================================

    private Transform playerTransform;
    private HackManager hackManager;
    private AudioSource audioSource;

    private float timerRafale;
    private int boulesRestantes;
    private float timerBoule;
    private bool enRafale;

    // ============================================================
    // INITIALISATION
    // ============================================================

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
        else
            Debug.LogError("EnemyShielded : joueur introuvable !");

        hackManager = FindObjectOfType<HackManager>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.volume = 0.7f;

        timerRafale = Random.Range(1f, pauseEntreRafales);
        enRafale = false;
    }

    // ============================================================
    // MISE À JOUR
    // ============================================================

    void Update()
    {
        if (playerTransform == null)
            return;
        if (hackManager != null && hackManager.EtatActuel != HackManager.EtatJeu.EnCours)
            return;

        // Regarde toujours vers le joueur
        transform.LookAt(playerTransform);

        // Se déplace vers le joueur sauf pendant une rafale
        if (!enRafale)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                playerTransform.position,
                speed * Time.deltaTime
            );
        }

        GererTir();
    }

    // ============================================================
    // LOGIQUE DE TIR
    // ============================================================

    private void GererTir()
    {
        if (ennemyBullet == null)
            return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        if (distance > distanceTir)
            return;

        if (enRafale)
        {
            timerBoule -= Time.deltaTime;

            if (timerBoule <= 0f)
            {
                if (boulesRestantes > 0)
                {
                    TirerUneBoule();
                    boulesRestantes--;
                    timerBoule = intervalleRafale;
                }

                if (boulesRestantes <= 0)
                {
                    enRafale = false;
                    timerRafale = pauseEntreRafales;
                }
            }
        }
        else
        {
            timerRafale -= Time.deltaTime;

            if (timerRafale <= 0f)
            {
                enRafale = true;
                boulesRestantes = bouleParRafale;
                timerBoule = 0f;
            }
        }
    }

    private void TirerUneBoule()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        Vector3 spawnPos = transform.position + direction * 1.2f;

        GameObject bulletObj = Instantiate(ennemyBullet, spawnPos, Quaternion.identity);
        EnemyBullet bullet = bulletObj.GetComponent<EnemyBullet>();

        if (bullet != null)
            bullet.Initialiser(direction);

        if (audioSource != null && sonTir != null)
            audioSource.PlayOneShot(sonTir);
    }

    // ============================================================
    // COLLISION — DÉTECTION PAR DERRIÈRE
    // ============================================================

    void OnTriggerEnter(Collider other)
    {
        Debug.Log(
            $"EnemyShielded touché par : {other.gameObject.name} layer : {LayerMask.LayerToName(other.gameObject.layer)}"
        );

        // On ignore le bouclier et ses enfants
        if (other.transform.IsChildOf(transform))
            return;

        // Projectile → on vérifie s'il vient de derrière
        Projectile projectile = other.GetComponent<Projectile>();
        if (projectile != null)
        {
            if (VientDeDerriere(other.transform.position))
            {
                Die();
                Destroy(other.gameObject);
            }
            else
            {
                // Vient de devant → détruit le projectile sans tuer l'ennemi
                Destroy(other.gameObject);
            }
            return;
        }

        // Si c'est le joueur → dégâts
        if (other.CompareTag("Player"))
        {
            Die();
            return;
        }
    }

    /// <summary>
    /// Vérifie si un point se trouve derrière l'ennemi.
    /// "Derrière" = dans le demi-espace opposé à transform.forward.
    /// </summary>
    private bool VientDeDerriere(Vector3 positionProjectile)
    {
        // On calcule la direction du projectile par rapport à l'ennemi
        Vector3 directionVersProjectile = (positionProjectile - transform.position).normalized;

        // Produit scalaire (dot product) :
        // > 0 = même direction que forward = devant
        // < 0 = direction opposée à forward = derrière
        float dot = Vector3.Dot(transform.forward, directionVersProjectile);

        return dot < 0f;
    }

    // ============================================================
    // MORT
    // ============================================================

    public void Die()
    {
        if (sonMort != null)
            AudioSource.PlayClipAtPoint(sonMort, transform.position, 0.7f);

        if (hackManager != null)
            hackManager.SaveObjectif();

        Destroy(gameObject);
    }

    /// <summary>
    /// Retourne true si le projectile vient de derrière (zone vulnérable).
    /// </summary>
    public bool EstVulnerable(Vector3 positionProjectile)
    {
        return VientDeDerriere(positionProjectile);
    }
}
