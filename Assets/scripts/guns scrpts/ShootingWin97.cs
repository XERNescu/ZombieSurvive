using TMPro;
using UnityEngine;

public class ShootingWin97 : MonoBehaviour
{
    private Camera mainCam;
    private Vector3 mousePos;

    public GameObject Bullet;
    public Transform BulletTransform;
    public bool canFire;
    public float timer;
    public float TimeBetweenFiring;
    public bool isShoping;
    public MenuOpening menuOpening;
    public int Magazine;
    public int Backpack;
    public int HowAmmo;
    public TextMeshProUGUI Ammo;
    public bool isRealodingc1;
    public bool isRealodingc2;
    public float RealodTimer;
    public float RealodTime;
    public int MaxMagSize;
    public int MaxMagSizeC;
    public GameObject Reloading;


    void Start()
    {
        Magazine = 6;
        Backpack = 42;
        UpdateAmmo();
    }
    void OnEnable()
    {
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        mainCam.orthographicSize = 9;
    }


    // Update is called once per frame
    void Update()
    {
        mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);

        Vector3 rotation = mousePos - transform.position;

        float rotZ = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rotZ + 270);

        if (!canFire && !Input.GetMouseButton(0))
        {
            timer += Time.deltaTime;
            if (timer > TimeBetweenFiring)
            {
                canFire = true;
                timer = 0;
            }
        }

        if ((Input.GetMouseButton(0) || Magazine == 0) && canFire && !menuOpening.isShoping && Magazine > 0 && isRealodingc1 == false && isRealodingc2 == false)
        {
            canFire = false;
            float spreadAngle = 10f; // total angle difference between bullets
            int bulletCount = 5;
            float startAngle = -spreadAngle * (bulletCount - 1) / 2;

            for (int i = 0; i < bulletCount; i++)
            {
                float angleOffset = startAngle + spreadAngle * i;
                Quaternion bulletRotation = BulletTransform.rotation * Quaternion.Euler(0, 0, angleOffset);
                Instantiate(Bullet, BulletTransform.position, bulletRotation);
            }
            Magazine--;
            UpdateAmmo();

        }

        if ((Input.GetKey(KeyCode.R) || Magazine == 0) && Backpack > 0 && Magazine != MaxMagSizeC)
        {
            if (Magazine == 0)
            {
                isRealodingc1 = true;
            }
            else
            {
                isRealodingc2 = true;
            }
        }


        if (isRealodingc1)
        {
            RealodTimer += Time.deltaTime;
            Reloading.SetActive(true);
            if (RealodTimer > RealodTime)
            {
                if (Backpack < MaxMagSize)
                {
                    Magazine = Backpack;
                    Backpack = 0;
                }
                else
                {
                    Magazine = MaxMagSize;
                    Backpack -= MaxMagSize;
                }
                RealodTimer = 0;
                isRealodingc1 = false;
                Reloading.SetActive(false);
                UpdateAmmo();
            }

        }
        if (isRealodingc2)
        {
            RealodTimer += Time.deltaTime;
            Reloading.SetActive(true);
            if (RealodTimer > RealodTime)
            {
                HowAmmo = MaxMagSizeC - Magazine;
                if (Backpack < HowAmmo)
                {
                    Magazine += Backpack;
                    Backpack = 0;
                }
                else
                {
                    Magazine = MaxMagSizeC;
                    Backpack -= HowAmmo;
                }
                RealodTimer = 0;
                isRealodingc2 = false;
                Reloading.SetActive(false);
                UpdateAmmo();
            }
        }
    }
    void OnDisable()
    {
        // Cancel reload if weapon gets deactivated
        isRealodingc1 = false;
        isRealodingc2 = false;
        RealodTimer = 0;
        Reloading.SetActive(false);
    }
    public void UpdateAmmo()
    {
        Ammo.text = $"{Magazine} / {Backpack}";
    }
}
