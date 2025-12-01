using UnityEngine;
using UnityEngine.SceneManagement;

public class playB : MonoBehaviour
{
   public void PlayGame ()
    {
        SceneManager.LoadSceneAsync(0);
    }
}
