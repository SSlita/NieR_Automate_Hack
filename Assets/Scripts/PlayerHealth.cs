using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("UI — Cœurs")]
    [SerializeField]
    private Image[] coeurs;

    [Header("Explosion")]
    [SerializeField]
    private GameObject zoneExplosionPrefab;

    private int pvActuels;
    private int pvMax;
    private HackManager hackManager;

    public int PvActuels => pvActuels;
    public int PvMax => pvMax;

    void Start()
    {
        hackManager = FindObjectOfType<HackManager>();

        // On récupère les PV depuis GameData s'il existe
        if (GameData.Instance != null)
        {
            pvActuels = GameData.Instance.pvActuels;
            pvMax = GameData.Instance.pvMax;
        }
        else
        {
            // Fallback si GameData n'existe pas (test direct de la scène)
            pvActuels = 3;
            pvMax = 3;
        }

        MettreAJourCoeurs();
        Debug.Log($"PlayerHealth : {pvActuels}/{pvMax} PV");
    }

    public void Hit()
    {
        if (hackManager != null && hackManager.EtatActuel != HackManager.EtatJeu.EnCours)
            return;

        pvActuels--;

        // On sauvegarde dans GameData
        if (GameData.Instance != null)
            GameData.Instance.pvActuels = pvActuels;

        DeclenquerExplosion();
        MettreAJourCoeurs();

        if (pvActuels <= 0)
        {
            pvActuels = 0;
            hackManager?.DeclencherDefaite();
        }
    }

    private void DeclenquerExplosion()
    {
        if (zoneExplosionPrefab != null)
            Instantiate(zoneExplosionPrefab, transform.position, Quaternion.identity);
    }

    private void MettreAJourCoeurs()
    {
        for (int i = 0; i < coeurs.Length; i++)
        {
            if (coeurs[i] == null)
                continue;
            coeurs[i].enabled = (i < pvActuels);
        }
    }
}
