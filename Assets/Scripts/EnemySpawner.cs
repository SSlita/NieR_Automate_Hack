using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Types d'ennemis")]
    [SerializeField] private GameObject[] ennemiPrefabs;

    [Header("Paramètre de spawn")]
    [SerializeField] private float delaiPremiereVague = 2f;
    [SerializeField] private float intervalle = 3f;
    [SerializeField] private int nbEnnemis = 3;
    [SerializeField] private float rayonDeSpawn = 12f;

    private float timerSpawn;
    private HackManager hackManager;
    private bool enAttenteVague;
    private int numeroVague = 0;

    void Start()
    {
        hackManager = FindObjectOfType<HackManager>();

        if (ennemiPrefabs == null || ennemiPrefabs.Length == 0)
            Debug.LogError("EnemySpawner : aucun prefab ennemi assigné !");

        timerSpawn = delaiPremiereVague;
        enAttenteVague = false;
        Debug.Log("EnemySpawner : prêt !");
    }

    void Update()
    {
        if (hackManager == null) return;
        if (hackManager.EtatActuel != HackManager.EtatJeu.EnCours) return;

        if (enAttenteVague)
        {
            if (hackManager.EnnemisVivants > 0) return;

            enAttenteVague = false;
            timerSpawn = intervalle;
            Debug.Log($"Vague {numeroVague} terminée ! Prochaine dans {intervalle}s.");
        }

        timerSpawn -= Time.deltaTime;

        if (timerSpawn <= 0)
        {
            Spawn();
        }
    }

    private void Spawn()
    {
        numeroVague++;
        Debug.Log($"Vague {numeroVague} — {nbEnnemis} ennemis !");

        for (int i = 0; i < nbEnnemis; i++)
        {
            Vector3 positionSpawn = GetPositionAlea();
            GameObject prefabChoisi = ennemiPrefabs[Random.Range(0, ennemiPrefabs.Length)];
            Instantiate(prefabChoisi, positionSpawn, Quaternion.identity);
        }

        hackManager.EnregistrerSpawnVague(nbEnnemis);
        enAttenteVague = true;
    }

    private Vector3 GetPositionAlea()
    {
        Vector2 pointCercle = Random.insideUnitCircle.normalized * rayonDeSpawn;
        return new Vector3(pointCercle.x, 0.5f, pointCercle.y);
    }
}