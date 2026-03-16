// Fichier : Assets/Scripts/TransitionManager.cs
// Affiche "NIVEAU X COMPLÉTÉ" et charge le niveau suivant.

using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TransitionManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textNiveau;
    [SerializeField] private TextMeshProUGUI textInstructions;
    [SerializeField] private float delaiAutoChargement = 4f;

    void Start()
    {
        int niveauSuivant = GameData.Instance != null ? GameData.Instance.niveauActuel : 2;
        int niveauTermine = niveauSuivant - 1;

        if (textNiveau != null)
            textNiveau.text = $"N I V E A U  {niveauTermine}  C O M P L É T É";

        if (textInstructions != null)
        {
            // Dernier niveau terminé ?
            if (niveauSuivant > 3)
                textInstructions.text = "H A C K I N G   C O M P L E T E";
            else
                textInstructions.text = $"N I V E A U  {niveauSuivant}  E N   C O U R S . . .";
        }

        StartCoroutine(ChargerNiveauSuivant());
    }

    private System.Collections.IEnumerator ChargerNiveauSuivant()
    {
        yield return new WaitForSeconds(delaiAutoChargement);

        if (GameData.Instance != null && GameData.Instance.niveauActuel <= 3)
        {
            // Charge Niveau1, 2 ou 3 (index 1, 2, 3)
            SceneManager.LoadScene(GameData.Instance.niveauActuel);
        }
        else
        {
            // Tous les niveaux terminés → retour au menu
            if (GameData.Instance != null)
                GameData.Instance.ResetPourNouveauJeu();
            SceneManager.LoadScene(0);
        }
    }
}