using UnityEngine;

/// <summary>
/// Contrôleur de caméra pour "Ramasseur Spatial".
/// La caméra suit le joueur en maintenant un décalage constant (offset).
/// Utilise LateUpdate pour s'assurer que le joueur a déjà bougé
/// avant que la caméra ne se repositionne.
/// </summary>
public class CameraController : MonoBehaviour
{
    // ============================================================
    // VARIABLES PUBLIQUES
    // ============================================================

    [Header("Cible à suivre")]
    [Tooltip("Glissez ici le GameObject du joueur depuis la Hierarchy")]
    public GameObject player;  // Référence au joueur, assignée via l'Inspector

    // ============================================================
    // VARIABLES PRIVÉES
    // ============================================================

    private Vector3 offset;  // Décalage entre la caméra et le joueur

    /// <summary>
    /// Calcule le décalage initial entre la caméra et le joueur.
    /// Ainsi, quelle que soit la position initiale de la caméra,
    /// elle maintiendra toujours la même distance relative.
    /// </summary>
    void Start()
    {
        // Si la caméra est à (0, 10, -7) et le joueur à (0, 0.5, 0),
        // l'offset sera (0, 9.5, -7)
        offset = transform.position - player.transform.position;

        Debug.Log("CameraController : offset calculé = " + offset);
    }

    /// <summary>
    /// LateUpdate est appelée après tous les Update() et FixedUpdate().
    /// C'est le moment idéal pour mettre à jour la caméra, car le joueur
    /// a déjà terminé son déplacement pour cette frame.
    /// </summary>
    void LateUpdate()
    {
        // La nouvelle position de la caméra = position actuelle du joueur + offset
        transform.position = player.transform.position + offset;
    }
}