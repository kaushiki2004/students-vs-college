using UnityEngine;

public class overlaymanager : MonoBehaviour
{
    public string enemytag = "enemy";
    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(enemytag)) return;

        //else it was an object with tag enemy, handle the losing condition
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Lose();
        }
    }
}
