using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GunButtons : MonoBehaviour
{
    public GameObject P3;
    public GameObject Win97;
    public GameObject M4;
    public GameObject M24;
    public GameObject PKM;
    public GameObject G44;

    public Sprite par3s;
    public Sprite pkms;
    public Sprite m24s;
    public Sprite m4s;
    public Sprite win97s;
    
    public shooting shooting;
    public ShootingM24 shootingm24;
    public ShootingPar3 shootingpar3;
    public ShootingWin97 shootingw97;
    public ShootingGlock44 shootingG44;
    public ShootingPKM shootingpkm;

    public PlayerBank PlayerBank;
    public guns_slots gunbuy;

    public Image Gun1;
    public Image Gun2;
    public void PAR3()
    {
        PlayerBank = GameObject.Find("sprite_0").GetComponent<PlayerBank>();
        gunbuy = GameObject.Find("sprite_0").GetComponent<guns_slots>();
        if (PlayerBank.Bank >= 50)
        {
            if (gunbuy.gunSlots[1] == null)
            {
                gunbuy.gunSlots[1] = P3;
                Gun2.sprite = par3s;
            }
            else
            {
                if (gunbuy.gunSlots[0].activeSelf)
                {
                    gunbuy.gunSlots[0].SetActive(false);
                    gunbuy.gunSlots[0] = P3;
                    gunbuy.gunSlots[0].SetActive(true);
                    Gun1.sprite = par3s;
                }
                else
                {
                    gunbuy.gunSlots[1].SetActive(false);
                    gunbuy.gunSlots[1] = P3;
                    gunbuy.gunSlots[1].SetActive(true);
                    Gun2.sprite = par3s;
                }
            }
            PlayerBank.Bank -= 50;
        }
    }
    public void Win1897()
    {
        PlayerBank = GameObject.Find("sprite_0").GetComponent<PlayerBank>();
        gunbuy = GameObject.Find("sprite_0").GetComponent<guns_slots>();
        if (PlayerBank.Bank >= 150)
        {
            if (gunbuy.gunSlots[1] == null)
            {
                gunbuy.gunSlots[1] = Win97;
                Gun2.sprite = win97s;
            }
            else
            {
                if (gunbuy.gunSlots[0].activeSelf)
                {
                    gunbuy.gunSlots[0].SetActive(false);
                    gunbuy.gunSlots[0] = Win97;
                    gunbuy.gunSlots[0].SetActive(true);
                    Gun1.sprite = win97s;
                }
                else
                {
                    gunbuy.gunSlots[1].SetActive(false);
                    gunbuy.gunSlots[1] = Win97;
                    gunbuy.gunSlots[1].SetActive(true);
                    Gun2.sprite = win97s;
                }
            }
            PlayerBank.Bank -= 150;
        }
    }
    public void M4a1()
    {
        PlayerBank = GameObject.Find("sprite_0").GetComponent<PlayerBank>();
        gunbuy = GameObject.Find("sprite_0").GetComponent<guns_slots>();
        if (PlayerBank.Bank >= 100 && gunbuy.gunSlots[1]!= M4 && gunbuy.gunSlots[0] != M4)
        {
            if(gunbuy.gunSlots[1] == null)
            {
                gunbuy.gunSlots[1] = M4;
                Gun2.sprite = m4s;
            }
            else
            {
                if (gunbuy.gunSlots[0].activeSelf)
                {
                    gunbuy.gunSlots[0].SetActive(false);
                    gunbuy.gunSlots[0] = M4;
                    gunbuy.gunSlots[0].SetActive(true);
                    Gun1.sprite = m4s;
                }
                else
                {
                    gunbuy.gunSlots[1].SetActive(false);
                    gunbuy.gunSlots[1] = M4;
                    gunbuy.gunSlots[1].SetActive(true);
                    Gun2.sprite = m4s;
                }
            }
            PlayerBank.Bank -= 100;
        }
    }
    public void M24SWS()
    {
        PlayerBank = GameObject.Find("sprite_0").GetComponent<PlayerBank>();
        gunbuy = GameObject.Find("sprite_0").GetComponent<guns_slots>();
        if (PlayerBank.Bank >= 200)
        {
            if (gunbuy.gunSlots[1] == null)
            {
                gunbuy.gunSlots[1] = M24;
                Gun2.sprite = m24s;
            }
            else
            {
                if (gunbuy.gunSlots[0].activeSelf)
                {
                    gunbuy.gunSlots[0].SetActive(false);
                    gunbuy.gunSlots[0] = M24;
                    gunbuy.gunSlots[0].SetActive(true);
                    Gun1.sprite = m24s;
                }
                else
                {
                    gunbuy.gunSlots[1].SetActive(false);
                    gunbuy.gunSlots[1] = M24;
                    gunbuy.gunSlots[1].SetActive(true);
                    Gun2.sprite = m24s;
                }
            }
            PlayerBank.Bank -= 200;
        }
    }
    
    public void PKMB()
    {
        PlayerBank = GameObject.Find("sprite_0").GetComponent<PlayerBank>();
        gunbuy = GameObject.Find("sprite_0").GetComponent<guns_slots>();
        if (PlayerBank.Bank >= 300)
        {
            if (gunbuy.gunSlots[1] == null)
            {
                gunbuy.gunSlots[1] = PKM;
                Gun2.sprite = pkms;
            }
            else
            {
                if (gunbuy.gunSlots[0].activeSelf)
                {
                    gunbuy.gunSlots[0].SetActive(false);
                    gunbuy.gunSlots[0] = PKM;
                    gunbuy.gunSlots[0].SetActive(true);
                    Gun1.sprite = pkms;
                }
                else
                {
                    gunbuy.gunSlots[1].SetActive(false);
                    gunbuy.gunSlots[1] = PKM;
                    gunbuy.gunSlots[1].SetActive(true);
                    Gun2.sprite = pkms;
                }
            }
            PlayerBank.Bank -= 300;
        }
    }

    public void Refill()
    {
        PlayerBank = GameObject.Find("sprite_0").GetComponent<PlayerBank>();
        if (PlayerBank.Bank >= 25)
        {
            if (M4.activeInHierarchy)
            {
                shooting = GameObject.Find("M4A1").GetComponent<shooting>();
                shooting.Backpack = 180;
                shooting.UpdateAmmo();
            }
            if (G44.activeInHierarchy)
            {
                shootingG44 = GameObject.Find("Glock 44").GetComponent<ShootingGlock44>();
                shootingG44.Backpack = 30;
                shootingG44.UpdateAmmo();
            }
            if (PKM.activeInHierarchy)
            {
                shootingpkm = GameObject.Find("PKM").GetComponent<ShootingPKM>();
                shootingpkm.Backpack = 200;
                shootingpkm.UpdateAmmo();
            }
            if (M24.activeInHierarchy)
            {
                shootingm24 = GameObject.Find("M24 SWS").GetComponent<ShootingM24>();
                shootingm24.Backpack = 50;
                shootingm24.UpdateAmmo();
            }
            if (Win97.activeInHierarchy)
            {
                shootingw97 = GameObject.Find("winchester model 1897").GetComponent<ShootingWin97>();
                shootingw97.Backpack = 42;
                shootingw97.UpdateAmmo();
            }
            if (P3.activeInHierarchy)
            {
                shootingpar3 = GameObject.Find("PAR-3").GetComponent<ShootingPar3>();
                shootingpar3.Backpack = 100;
                shootingpar3.UpdateAmmo();
            }
            PlayerBank.Bank -= 25;
        }
    }

}
