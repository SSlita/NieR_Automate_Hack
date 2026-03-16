// Fichier : Assets/Scripts/GameData.cs
// Singleton qui persiste entre les scènes.
// Conserve les PV du joueur et le numéro de niveau actuel.

using UnityEngine;

public class GameData : MonoBehaviour
{
    // ============================================================
    // SINGLETON
    // ============================================================

    // Instance unique accessible partout
    public static GameData Instance { get; private set; }

    // ============================================================
    // DONNÉES PERSISTANTES
    // ============================================================

    public int pvActuels = 3;
    public int pvMax = 3;
    public int niveauActuel = 1;

    // ============================================================
    // INITIALISATION
    // ============================================================

    void Awake()
    {
        // Si une instance existe déjà → on se détruit
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // On devient l'instance unique
        Instance = this;

        // On survit aux changements de scène
        DontDestroyOnLoad(gameObject);

        Debug.Log("GameData : initialisé, PV = " + pvActuels);
    }

    // ============================================================
    // MÉTHODES
    // ============================================================

    public void ResetPourNouveauJeu()
    {
        pvActuels = pvMax;
        niveauActuel = 1;
    }
}
