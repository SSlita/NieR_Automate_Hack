// Fichier : Assets/Scripts/GameSetup.cs
// Script de configuration initiale pour le projet Ramasseur Spatial.
// Attaché au GameObject "GameManager" dans la scène principale.

using UnityEngine;

public class GameSetup : MonoBehaviour
{
    // ============================================================
    // VARIABLES EXPOSÉES DANS L'INSPECTOR
    // ============================================================

    // [Header] crée un titre dans l'Inspector pour organiser les variables
    [Header("Paramètres de la scène")]
    // [SerializeField] expose une variable privée dans l'Inspector
    // C'est la meilleure pratique : la variable reste privée en code
    // mais modifiable dans l'éditeur Unity
    [SerializeField]
    private string nomDuJeu = "Ramasseur Spatial";

    [SerializeField]
    private int nombreCollectibles = 10;

    // [Range] ajoute un slider dans l'Inspector pour borner la valeur
    [SerializeField]
    [Range(20f, 50f)]
    private float tailleArene = 30f;

    [Header("Références aux objets")]
    // On peut glisser-déposer un GameObject depuis la Hierarchy
    // vers ce champ dans l'Inspector pour créer une référence
    [SerializeField]
    private GameObject joueurReference;

    [SerializeField]
    private GameObject collectiblePrefab;

    // ============================================================
    // INITIALISATION
    // ============================================================

    void Start()
    {
        // Afficher les informations de configuration dans la Console
        Debug.Log("=== " + nomDuJeu + " ===");
        Debug.Log("Nombre de collectibles à générer : " + nombreCollectibles);
        Debug.Log("Taille de l'arène : " + tailleArene + " mètres");

        // Vérifier que les références essentielles sont assignées
        if (joueurReference == null)
        {
            // LogWarning affiche en jaune dans la Console
            Debug.LogWarning("ATTENTION : Aucun joueur assigné au GameManager !");
        }
        else
        {
            // Positionner le joueur au centre de l'arène, légèrement au-dessus du sol
            // Vector3 représente une position 3D (x, y, z)
            joueurReference.transform.position = new Vector3(0f, 0.5f, 0f);
            Debug.Log("Joueur positionné au centre de l'arène.");
        }

        // Configurer la couleur de fond de la caméra pour l'ambiance spatiale
        // Camera.main retourne la caméra taguée "MainCamera"
        if (Camera.main != null)
        {
            // Un bleu très sombre pour l'ambiance spatiale
            Camera.main.backgroundColor = new Color(0.02f, 0.02f, 0.1f);
            Debug.Log("Ambiance spatiale configurée.");
        }
    }

    // ============================================================
    // MÉTHODE PUBLIQUE : Sera appelée par d'autres scripts plus tard
    // ============================================================

    /// <summary>
    /// Retourne une position aléatoire valide dans les limites de l'arène.
    /// Utilisée pour le spawn des collectibles et obstacles.
    /// </summary>
    /// <returns>Un Vector3 avec une position aléatoire sur le plan XZ</returns>
    public Vector3 GetPositionAleatoire()
    {
        // La demi-taille définit les bornes min/max
        float demiTaille = tailleArene / 2f;

        // Random.Range(min, max) retourne un float aléatoire entre min et max
        float x = Random.Range(-demiTaille, demiTaille);
        float z = Random.Range(-demiTaille, demiTaille);

        // y = 0.5f pour que l'objet soit posé sur le sol (le centre du cube
        // est à mi-hauteur, donc 0.5 pour un cube de taille 1)
        return new Vector3(x, 0.5f, z);
    }
}
