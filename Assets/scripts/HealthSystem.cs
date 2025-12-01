using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.SceneManagement;

public class HealthSystem : MonoBehaviour
{
    public TextMeshProUGUI HP; 
    private int MaxHealthPoints = 100;
    private int HealthPoints;
    public float separationForce = 2f; // Puterea separării
    public float detectionRadius = 1f; // Raza în care verificăm coliziunile
    public float TimpRegen = 0;
    public float htimer =0;

    void Start()
    {
        HealthPoints = MaxHealthPoints;
        UpdateHealthUI();
    }

    void Update()
    {
        

        TimpRegen += Time.deltaTime;

        if ( TimpRegen >= 5 && HealthPoints < MaxHealthPoints)
        {
                htimer += Time.deltaTime;
                if (htimer > 1)
                {
                    HealthPoints += 10;
                    htimer = 0;
                }
        }
        if (HealthPoints <= 0)
        {
            SceneManager.LoadSceneAsync(1);
        }
        UpdateHealthUI();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<AIChase>())
        {
            HealthPoints -= 20;
            UpdateHealthUI();
            TimpRegen = 0;
        }
    }

   

    void UpdateHealthUI()
    {
        HP.text = HealthPoints.ToString(); 
    }

    void FixedUpdate()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius);
        foreach (Collider2D collider in colliders)
        {
            // Verificăm dacă nu este obiectul curent și dacă are scriptul AIChase
            if (collider.gameObject != gameObject && collider.GetComponent<AIChase>() != null)
            {
                Vector2 direction = transform.position - collider.transform.position;
                transform.position += (Vector3)(direction.normalized * separationForce * Time.fixedDeltaTime);
            }
        }
    }

}
