using UnityEngine;
using UnityEngine.SceneManagement; 

public class startPage : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void startLevel1(){
        SceneManager.LoadScene(1);
    }
}
