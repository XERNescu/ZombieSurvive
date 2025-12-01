using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextColor : MonoBehaviour
{
    public PlayerBank PlayerBank;
    public TextMeshProUGUI Par3;
    public TextMeshProUGUI W97;
    public TextMeshProUGUI M4;
    public TextMeshProUGUI Refill;
    public TextMeshProUGUI M24;
    public TextMeshProUGUI PKM;

    public guns_slots gunslot;

    public Image Par3Bg;
    public Image W97Bg;
    public Image M4Bg;
    public Image M24Bg;
    public Image PKMBg;

    void Start()
    {
        PlayerBank = GameObject.Find("sprite_0").GetComponent<PlayerBank>();
        gunslot = GameObject.Find("sprite_0").GetComponent<guns_slots>();
    }


    void Update()
    {
        Par3.color = PlayerBank.Bank >= 50 ? Color.green : Color.red;
        W97.color = PlayerBank.Bank >= 150 ? Color.green : Color.red;
        M4.color = PlayerBank.Bank >= 100 ? Color.green : Color.red;
        Refill.color = PlayerBank.Bank >= 25 ? Color.green : Color.red;
        M24.color = PlayerBank.Bank >= 200 ? Color.green : Color.red;
        PKM.color = PlayerBank.Bank >= 300 ? Color.green : Color.red;

        CheckOwnedGun(gunslot.P3, Par3Bg);
        CheckOwnedGun(gunslot.Win97, W97Bg);
        CheckOwnedGun(gunslot.M4, M4Bg);
        CheckOwnedGun(gunslot.M24, M24Bg);
        CheckOwnedGun(gunslot.PKM, PKMBg);
    }

    void CheckOwnedGun(GameObject gun, Image bg)
    {
        if (gunslot.gunSlots[0] == gun || gunslot.gunSlots[1] == gun)
        {
            bg.color = Color.red;  
        }
        else
        {
            bg.color = Color.white; 
        }
    }
}
