// Fichier : Assets/Scripts/MenuManager.cs
// Attaché au GameObject "MenuManager" dans la scène MenuPrincipal.
// Gère les interactions de l'écran d'accueil.

using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement; // Nécessaire pour changer de scène
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    // ============================================================
    // RÉFÉRENCES
    // ============================================================

    [Header("Éléments UI")]
    [Tooltip("Glissez ici le TextMeshPro du titre")]
    [SerializeField]
    private TextMeshProUGUI textTitre;

    [Tooltip("Glissez ici le bouton Démarrer")]
    [SerializeField]
    private Button boutonDemarrer;

    // ============================================================
    // INITIALISATION
    // ============================================================

    void Start()
    {
        // Vérifications de sécurité
        if (textTitre == null)
            Debug.LogError("MenuManager : TextTitre non assigné !");

        if (boutonDemarrer == null)
            Debug.LogError("MenuManager : BoutonDemarrer non assigné !");

        // On connecte le bouton à notre méthode par code
        // AddListener = "quand ce bouton est cliqué, appelle cette méthode"
        boutonDemarrer.onClick.AddListener(DemarrerJeu);

        Debug.Log("MenuManager : écran d'accueil prêt.");
    }

    // ============================================================
    // ACTIONS
    // ============================================================

    /// <summary>
    /// Charge la scène de jeu (index 1 dans les Build Settings).
    /// </summary>
    public void DemarrerJeu()
    {
        // On remet les PV à fond pour une nouvelle partie
        if (GameData.Instance != null)
            GameData.Instance.ResetPourNouveauJeu();

        SceneManager.LoadScene(1); // Niveau1
    }
}
