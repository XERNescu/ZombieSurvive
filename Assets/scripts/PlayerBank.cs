using TMPro;
using UnityEngine;

public class PlayerBank : MonoBehaviour
{
    public int Bank;
    public TextMeshProUGUI Score;
    void Start()
    {
        UpdateSCore();
        Bank = 0;
    }

    void Update()
    {
        UpdateSCore();
    }
    public void UpdateSCore()
    {
        Score.text = $"{Bank }";
    }
}
