using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Texte")]
    [SerializeField]
    private TextMeshProUGUI textTimer;

    [SerializeField]
    private TextMeshProUGUI textScore;

    [Header("Écran de fin")]
    [SerializeField]
    private GameObject panneauFin;

    [SerializeField]
    private TextMeshProUGUI textResultat;

    [SerializeField]
    private TextMeshProUGUI textSousTitre;

    [SerializeField]
    private Button boutonRejouer;

    private HackManager hackManager;
    private bool finAffichee = false;

    void Start()
    {
        hackManager = FindObjectOfType<HackManager>();

        if (panneauFin != null)
            panneauFin.SetActive(false);

        if (boutonRejouer != null)
            boutonRejouer.onClick.AddListener(Rejouer);
    }

    void Update()
    {
        if (hackManager == null)
            return;

        MettreAJourTimer();
        MettreAJourScore();
        VerifierFinDeJeu();
    }

    private void MettreAJourTimer()
    {
        int secondes = Mathf.CeilToInt(hackManager.TimerRestant);
        switch (hackManager.EtatActuel)
        {
            case HackManager.EtatJeu.EnCours:
                textTimer.text = $"TEMPS : {secondes}";
                textTimer.color = secondes <= 10 ? Color.red : Color.white;
                break;
            case HackManager.EtatJeu.Gagne:
            case HackManager.EtatJeu.Perdu:
                textTimer.text = "";
                break;
        }
    }

    private void MettreAJourScore()
    {
        textScore.text = $"{hackManager.EnnemisDetruits} / {hackManager.EnnemiADetruire}";
    }

    private void VerifierFinDeJeu()
    {
        if (finAffichee)
            return;

        if (hackManager.EtatActuel == HackManager.EtatJeu.Gagne)
        {
            // Victoire → on va direct vers Transition sans afficher le panneau
            finAffichee = true;
            StartCoroutine(ChargerTransition());
        }
        else if (hackManager.EtatActuel == HackManager.EtatJeu.Perdu)
        {
            // Défaite → on affiche toujours le panneau de fin
            AfficherEcranFin(false);
        }
    }

    private void AfficherEcranFin(bool victoire)
    {
        finAffichee = true;

        if (panneauFin != null)
            panneauFin.SetActive(true);

        if (textResultat != null)
        {
            textResultat.text = "H A C K I N G   F A I L E D";
            textResultat.color = new Color(0.17f, 0.16f, 0.14f);
        }

        if (textSousTitre != null)
        {
            textSousTitre.text =
                $"E N N E M I S :  {hackManager.EnnemisDetruits} / {hackManager.EnnemiADetruire}";
            textSousTitre.color = new Color(0.17f, 0.16f, 0.14f);
        }

        // Retour au menu après 3 secondes
        StartCoroutine(RetourMenu());
    }

    private System.Collections.IEnumerator RetourMenu()
    {
        yield return new WaitForSeconds(3f);

        // On remet les PV et le niveau à zéro
        if (GameData.Instance != null)
            GameData.Instance.ResetPourNouveauJeu();

        SceneManager.LoadScene(0); // Menu principal
    }

    private System.Collections.IEnumerator ChargerTransition()
    {
        // Petite pause avant de charger
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(4);
    }

    private void Rejouer()
    {
        // On remet les PV à fond
        if (GameData.Instance != null)
        {
            GameData.Instance.pvActuels = GameData.Instance.pvMax;
            // On repart du niveau 1
            GameData.Instance.niveauActuel = 1;
        }

        // On recharge depuis le Niveau1 (index 1)
        SceneManager.LoadScene(1);
    }
}
