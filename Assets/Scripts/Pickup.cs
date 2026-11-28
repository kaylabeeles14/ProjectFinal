using UnityEngine;

public class Pickup : MonoBehaviour
{
[SerializeField] public int pointValue = 1;
[SerializeField] public string promptMessage = "Press [E] to Pick Up";
[SerializeField] public AudioClip BonkSoundEffect;

 public void Interact()
 {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(pointValue);
        }

        Destroy(gameObject);
 }


}
