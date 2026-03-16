using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header("Références")]
    [SerializeField]
    private GameObject projectilePrefab;

    [Header("Paramètres")]
    [SerializeField]
    private float cooldownTir = 0.3f;

    [Header("Audio")]
    [SerializeField]
    private AudioClip sonTir; // Glissez le fichier audio ici

    private float timerCooldown = 0f;
    private HackManager hackManager;
    private AudioSource audioSource; // NOUVEAU

    void Start()
    {
        hackManager = FindObjectOfType<HackManager>();

        // On récupère l'AudioSource sur le joueur
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            Debug.LogError("PlayerShoot : AudioSource manquante sur le joueur !");

        if (projectilePrefab == null)
            Debug.LogError("PlayerShoot : aucun Prefab Projectile assigné !");
    }

    void Update()
    {
        if (hackManager != null && hackManager.EtatActuel != HackManager.EtatJeu.EnCours)
            return;

        timerCooldown -= Time.deltaTime;
        OrientersVersSouris();

        if (Input.GetMouseButton(0) && timerCooldown <= 0f)
        {
            Tirer();
            timerCooldown = cooldownTir;
        }
    }

    private void OrientersVersSouris()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 pointVise = hit.point;
            pointVise.y = transform.position.y;
            transform.LookAt(pointVise);
        }
    }

    private void Tirer()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 pointVise = hit.point;
            pointVise.y = transform.position.y;
            Vector3 direction = (pointVise - transform.position).normalized;
            Quaternion rotation = Quaternion.LookRotation(direction);

            Instantiate(projectilePrefab, transform.position, rotation);

            // Joue le son de tir
            if (audioSource != null && sonTir != null)
                audioSource.PlayOneShot(sonTir);
        }
    }
}
