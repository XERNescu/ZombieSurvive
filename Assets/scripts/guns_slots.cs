using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class guns_slots : MonoBehaviour
{
    public GameObject[] gunSlots = new GameObject[2];
    public GameObject P3;
    public GameObject Win97;
    public GameObject M4;
    public GameObject M24;
    public GameObject PKM;
    public GameObject G44;

    public shooting shooting;
    public ShootingM24 shootingm24;
    public ShootingPar3 shootingpar3;
    public ShootingWin97 shootingw97;
    public ShootingGlock44 shootingG44;
    public ShootingPKM shootingpkm;
    
    public Sprite glock;
    public Image Gun1;
    public Image Gun2;
    void Start()
    {
        gunSlots[0] = G44;
        gunSlots[0].SetActive(true);
        gunSlots[1] = null;
        Gun1.sprite = glock;
        Gun2.rectTransform.localScale = new Vector3(0.71f, 0.71f, 1f);
        gunSlots[0].transform.LeanMoveLocal(new Vector2(0, 0), 1);
    }

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0f && gunSlots[1] != null)
        {
            if(gunSlots[0].activeSelf)
            {
                gunSlots[1].transform.LeanMoveLocal(new Vector2(0, 0), 1);
                gunSlots[0].transform.LeanMoveLocal(new Vector2(0, -5), 1);
                gunSlots[0].SetActive(false);
                gunSlots[1].SetActive(true);
                Gun1.rectTransform.localScale = new Vector3(0.71f, 0.71f, 1f);
                Gun2.rectTransform.localScale = new Vector3(1f, 1f, 1f);
            }
            else
            {
                gunSlots[0].transform.LeanMoveLocal(new Vector2(0, 0), 1);
                gunSlots[1].transform.LeanMoveLocal(new Vector2(0, -5), 1);
                gunSlots[0].SetActive(true);
                gunSlots[1].SetActive(false);
                Gun1.rectTransform.localScale = new Vector3(1f, 1f, 1f);
                Gun2.rectTransform.localScale = new Vector3(0.71f, 0.71f, 1f);
            }
            
        }

        for (int i = 0; i < gunSlots.Length; i++)
        {
            if (gunSlots[i] != null && gunSlots[i].activeSelf)
            {
                var gun = gunSlots[i].GetComponentInChildren<MonoBehaviour>();
                if (gun is shooting s) s.UpdateAmmo();
                if (gun is ShootingM24 s24) s24.UpdateAmmo();
                if (gun is ShootingPar3 sp3) sp3.UpdateAmmo();
                if (gun is ShootingWin97 sw97) sw97.UpdateAmmo();
                if (gun is ShootingGlock44 sg44) sg44.UpdateAmmo();
                if (gun is ShootingPKM spkm) spkm.UpdateAmmo();
            }
        }

    }
}
