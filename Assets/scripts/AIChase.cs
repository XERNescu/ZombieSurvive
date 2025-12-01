using UnityEngine;

public class AIChase : MonoBehaviour
{
    public GameObject sprite_0;
    public float speed;
    public bool isTouchingW;
    public Vector3 PozitiaZ;
    private float distance;
    void Start()
    {
        // Clarificare nume
        // Acest script desi initial era folosit pentru redirectionarea npc-ului spre player a trebuit sa fie modificat 
        // intruncat a fost gasit un script ce realizea sarcini ca acesta si chiar mai complexe.
        // Din nefericire (lipsa de cunostinta si de inspiratie) acest script deja cotine algoritmi pentru alte sarcini esntiale i este folosit in atat de multe locuri incat 
        // este  mult mai simplu pastrarea unei variate simplificate a acestuia, multumim pentru intelegre.
    }


    void Update()
    {
       

        if(!isTouchingW)
        {
            PozitiaZ = gameObject.GetComponent<Transform>().position;
        }

        if(isTouchingW)
        {
            gameObject.GetComponent<Transform>().position = PozitiaZ;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<WallScript>())
        {
            isTouchingW = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<WallScript>())
        {
            isTouchingW = false;
        }
    }
}
