using UnityEngine;

/// <summary>
/// Contrôleur du joueur pour le jeu "Ramasseur Spatial".
/// Gère le déplacement du cube-joueur via les touches du clavier
/// en appliquant des forces physiques au Rigidbody.
/// </summary>
public class PlayerController : MonoBehaviour
{
    // ============================================================
    // VARIABLES PUBLIQUES (visibles dans l'Inspector)
    // ============================================================

    [Header("Paramètres de déplacement")]
    [Tooltip("Force appliquée au joueur pour le déplacement")]
    public float speed = 10f; // Vitesse de déplacement, ajustable dans l'Inspector

    [Tooltip("PV")]
    public int maxHealth = 3;

    // ============================================================
    // VARIABLES PRIVÉES
    // ============================================================

    private Rigidbody rb; // Référence au composant Rigidbody
    private float moveHorizontal; // Valeur de l'axe horizontal (-1 à 1)
    private float moveVertical; // Valeur de l'axe vertical (-1 à 1)
    private int currentHealth; // Valeur actuelle du nombre de PV

    /// <summary>
    /// Appelée une seule fois au démarrage.
    /// On récupère la référence au Rigidbody attaché à ce GameObject.
    /// </summary>
    void Start()
    {
        // GetComponent<T>() cherche un composant de type T sur ce GameObject
        rb = GetComponent<Rigidbody>();

        // Vérification de sécurité : si le Rigidbody est manquant, on affiche une erreur
        if (rb == null)
        {
            Debug.LogError("PlayerController : Aucun Rigidbody trouvé sur " + gameObject.name);
        }

        currentHealth = maxHealth;

        // Message de confirmation dans la Console
        Debug.Log("PlayerController initialisé avec succès. Vitesse : " + speed);
    }

    /// <summary>
    /// Appelée chaque frame. On y lit les entrées clavier.
    /// On sépare la lecture des inputs (Update) de l'application
    /// des forces physiques (FixedUpdate) pour des raisons de stabilité.
    /// </summary>
    void Update()
    {
        ReadInput();
    }

    /// <summary>
    /// Appelée à intervalle fixe (par défaut toutes les 0.02 secondes).
    /// C'est ici qu'on applique les forces physiques pour un mouvement stable.
    /// </summary>
    void FixedUpdate()
    {
        ApplyMovement();
    }

    private void ReadInput()
    {
        // Input.GetAxis retourne une valeur entre -1 et 1
        // "Horizontal" : flèche gauche/droite ou touches A/D
        moveHorizontal = Input.GetAxis("Horizontal");

        // "Vertical" : flèche haut/bas ou touches W/S (Z/S en AZERTY via mapping)
        moveVertical = Input.GetAxis("Vertical");
    }

    private void ApplyMovement()
    {
        // Création d'un vecteur de direction 3D
        // X = horizontal (gauche/droite)
        // Y = 0 (on ne veut pas de mouvement vertical)
        // Z = vertical (avant/arrière)
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // Application de la force au Rigidbody
        // ForceMode.Force applique une force continue (accélération progressive)
        rb.AddForce(movement * speed);
    }
}
