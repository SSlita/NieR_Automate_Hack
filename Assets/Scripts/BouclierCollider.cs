using UnityEngine;

public class BouclierCollider : MonoBehaviour
{
    void Start()
    {
        Debug.Log("BouclierCollider : initialisé sur " + gameObject.name);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Bouclier touché par : {other.gameObject.name}");

        Projectile projectile = other.GetComponent<Projectile>();
        if (projectile != null)
        {
            Debug.Log("Bouclier : projectile bloqué !");

            // Désactive le collider immédiatement pour stopper les autres collisions
            Collider col = other.GetComponent<Collider>();
            if (col != null)
                col.enabled = false;

            // Puis détruit l'objet
            Destroy(other.gameObject);
        }
    }
}
