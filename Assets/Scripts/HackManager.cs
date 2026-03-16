using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HackManager : MonoBehaviour
{
    public enum EtatJeu
    {
        EnCours,
        Gagne,
        Perdu,
    }

    [Header("Paramètre mini-jeu")]
    [Tooltip("Durée du mini-jeu")]
    [SerializeField]
    private float dureeMax = 30f;

    [Tooltip("Nombre d'ennemis")]
    [SerializeField]
    private int ennemiADetruire = 10;

    private EtatJeu etatActuel;
    private float timerRestant;
    private int ennemisDetruits;
    private int ennemisVivants;

    public EtatJeu EtatActuel => etatActuel;
    public float TimerRestant => timerRestant;
    public int EnnemisDetruits => ennemisDetruits;
    public int EnnemiADetruire => ennemiADetruire;
    public int EnnemisVivants => ennemisVivants;

    // Start is called before the first frame update
    void Start()
    {
        etatActuel = EtatJeu.EnCours;
        timerRestant = dureeMax;
        ennemisDetruits = 0;
        ennemisVivants = 0;

        Debug.Log("Partie commencé");
    }

    // Update is called once per frame
    void Update()
    {
        if (etatActuel != EtatJeu.EnCours)
        {
            return;
        }

        timerRestant -= Time.deltaTime;

        if (timerRestant <= 0f)
        {
            DeclencherDefaite();
        }
    }

    public void EnregistrerSpawnVague(int nbEnnemis)
    {
        ennemisVivants += nbEnnemis;
        Debug.Log(
            $"HackManager : {nbEnnemis} ennemis spawnés — {ennemisVivants} vivants au total."
        );
    }

    public void SaveObjectif()
    {
        if (etatActuel != EtatJeu.EnCours)
        {
            return;
        }
        ennemisDetruits++;
        ennemisVivants = Mathf.Max(0, ennemisVivants - 1);

        Debug.Log("Ennemi détruit");

        if (ennemisDetruits >= ennemiADetruire)
        {
            DeclencherVictoire();
        }
    }

    public void DeclencherDefaite()
    {
        etatActuel = EtatJeu.Perdu;
        Debug.Log("=== HACK ÉCHOUÉ ===");
    }

    private void DeclencherVictoire()
    {
        etatActuel = EtatJeu.Gagne;
        Debug.Log("=== HACK RÉUSSI ! ===");

        // On met à jour le niveau dans GameData
        if (GameData.Instance != null)
            GameData.Instance.niveauActuel++;
    }
}
