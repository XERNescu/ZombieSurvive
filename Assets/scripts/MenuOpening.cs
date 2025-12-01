using UnityEngine;

public class MenuOpening : MonoBehaviour
{
    public GameObject shopMenu;
    public GameObject sprite_0;
    public bool isTouching = false;
    public bool isShoping = false;
    public GameObject Create;

    void Update()
    {

 
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!isShoping)
            {
                isShoping = true;
            }
            else
            {
                isShoping = false;
            }
        }

        if(isTouching == false)
        {
            isShoping = false;
        }

        if (isTouching == true && isShoping == true)
        {
            shopMenu.SetActive(true);
        }
        else
        {
            shopMenu.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<HealthSystem>())
        {
            isTouching = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<HealthSystem>())
        {
            isTouching = false;
        }
    }

}
