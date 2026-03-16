// Fichier : Assets/Scripts/EnemyStatic.cs
// Ennemi qui ne bouge jamais mais tire des boules noires indestructibles.
// Regarde toujours vers le joueur pour viser.

using UnityEngine;

public class EnemyStatic : MonoBehaviour, IDamageable
{
    [Header("Tir par rafales")]
    [SerializeField] private int bouleParRafale = 3;
    [SerializeField] private float intervalleRafale = 0.25f;
    [SerializeField] private float pauseEntreRafales = 3f;
    [SerializeField] private GameObject blackBulletPrefab;

    [Header("Audio")]
    [SerializeField] private AudioClip sonTir;
    [SerializeField] private AudioClip sonMort;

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
            Debug.LogError("EnemyStatic : joueur introuvable !");

        hackManager = FindObjectOfType<HackManager>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.volume = 0.7f;

        // Délai aléatoire pour éviter que tous tirent en même temps
        timerRafale = Random.Range(1f, pauseEntreRafales);
        enRafale = false;
    }

    // ============================================================
    // MISE À JOUR
    // ============================================================

    void Update()
    {
        if (playerTransform == null) return;
        if (hackManager != null && hackManager.EtatActuel != HackManager.EtatJeu.EnCours) return;

        // Regarde toujours vers le joueur mais NE BOUGE PAS
        transform.LookAt(playerTransform);

        GererTir();
    }

    // ============================================================
    // LOGIQUE DE TIR
    // ============================================================

    private void GererTir()
    {
        if (blackBulletPrefab == null) return;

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

        GameObject bulletObj = Instantiate(blackBulletPrefab, spawnPos, Quaternion.identity);
        BlackBullet bullet = bulletObj.GetComponent<BlackBullet>();

        if (bullet != null)
            bullet.Initialiser(direction);

        if (audioSource != null && sonTir != null)
            audioSource.PlayOneShot(sonTir);
    }

    // ============================================================
    // COLLISION ET MORT
    // ============================================================

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Die();
        }
    }

    public void Die()
    {
        if (sonMort != null)
            AudioSource.PlayClipAtPoint(sonMort, transform.position, 0.7f);

        if (hackManager != null)
            hackManager.SaveObjectif();

        Destroy(gameObject);
    }
}