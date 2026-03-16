using UnityEngine;

public class EnemyController : MonoBehaviour, IDamageable
{
    [Header("Déplacement")]
    [SerializeField]
    private float speed = 4f;

    [Header("Tir par rafales")]
    [SerializeField]
    private int bouleParRafale = 3;

    [SerializeField]
    private float intervalleRafale = 0.2f;

    [SerializeField]
    private float pauseEntreRafale = 2.5f;

    [SerializeField]
    private float distanceTir = 8f;

    [SerializeField]
    private GameObject ennemyBullet;

    [Header("Audio")]
    [SerializeField]
    private AudioClip sonTir; // Son quand l'ennemi tire

    [SerializeField]
    private AudioClip sonMort; // Son quand l'ennemi meurt

    private Transform playerPosition;
    private HackManager hackManager;
    private AudioSource audioSource;

    private float timerRafale;
    private int boulesRestantes;
    private float timerBoule;
    private bool enRafale;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            playerPosition = player.transform;
        else
            Debug.LogError("EnemyController : joueur introuvable !");

        hackManager = FindObjectOfType<HackManager>();

        // On ajoute une AudioSource dynamiquement sur l'ennemi
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.volume = 0.7f;

        timerRafale = Random.Range(1f, pauseEntreRafale);
        enRafale = false;
    }

    void Update()
    {
        if (playerPosition == null)
            return;
        if (hackManager != null && hackManager.EtatActuel != HackManager.EtatJeu.EnCours)
            return;

        if (!enRafale)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                playerPosition.position,
                speed * Time.deltaTime
            );
        }

        transform.LookAt(playerPosition);
        GererTir();
    }

    private void GererTir()
    {
        if (ennemyBullet == null)
            return;

        float distance = Vector3.Distance(transform.position, playerPosition.position);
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
                    timerRafale = pauseEntreRafale;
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
        Vector3 direction = (playerPosition.position - transform.position).normalized;
        Vector3 spawnPos = transform.position + direction * 1.2f;

        GameObject bulletObj = Instantiate(ennemyBullet, spawnPos, Quaternion.identity);
        EnemyBullet bullet = bulletObj.GetComponent<EnemyBullet>();

        if (bullet != null)
            bullet.Initialiser(direction);

        // Son de tir
        if (audioSource != null && sonTir != null)
            audioSource.PlayOneShot(sonTir);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("L'ennemi a atteint le joueur !");
            Die();
        }
    }

    public void Die()
    {
        // Son de mort — on utilise PlayClipAtPoint car l'objet va être détruit
        // PlayClipAtPoint joue un son à une position même si l'objet est détruit
        if (sonMort != null)
            AudioSource.PlayClipAtPoint(sonMort, transform.position, 0.7f);

        if (hackManager != null)
            hackManager.SaveObjectif();

        Destroy(gameObject);
    }
}
