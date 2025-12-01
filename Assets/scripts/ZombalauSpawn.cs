using System.Linq;
using TMPro;
using UnityEngine;

public class ZombalauSpawn : MonoBehaviour
{
    public GameObject Zombalau;
    public int Z_Health;
    public Transform SpawnPoint;
    public float TimeToSpawn = 0;
    public int NrZombalai;
    public int MAX_NrZombalai;
    public TextMeshProUGUI Round;
    public int count;
    public int RoundNr;
    public float TimePause = 0;
    public bool Ending;
    void Start()
    {
        NrZombalai = 0;
        MAX_NrZombalai = 1;
        RoundNr = 1;
        Ending = false;
        Z_Health = 100;
    }

    void Update()
    {
        if (NrZombalai < MAX_NrZombalai && !Ending)
        {
            TimeToSpawn += Time.deltaTime;
            if (TimeToSpawn >= 10)
            {
                TimeToSpawn = 0;
                GameObject newZombie = Instantiate(Zombalau, SpawnPoint.position, Quaternion.identity);
                ZombalauHealth zombiHealth = newZombie.GetComponent<ZombalauHealth>();
                zombiHealth.health = Z_Health;
                NrZombalai++;

                newZombie.SetActive(true);
            }
        }
        else
        {
            Ending = true;
        }

        if (Ending && count == 0)
        {
            TimePause += Time.deltaTime;
            if(TimePause>= 10)
            { 
                TimePause = 0;
                Ending = false;
                NrZombalai = 0;
                RoundNr++;
                if (MAX_NrZombalai < 100)
                {
                    MAX_NrZombalai ++;
                    Z_Health += 10;
                }
            }
        }

        GameObject[] objects = GameObject.FindGameObjectsWithTag("ZB");
        count = objects.Length;
        UpdateRound();
    }
    public void UpdateRound()
    {
        Round.text = $"{RoundNr}";
    }
}