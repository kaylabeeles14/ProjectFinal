using UnityEngine;
using UnityEngine.Audio;

public class Playoneshot : MonoBehaviour
{
  [SerializeField] AudioSource Source;
  [SerializeField] AudioClip BonkSoundEffect;
  [SerializeField] AudioMixerGroup sfxGroup;

  void Start()
{

  Source.outputAudioMixerGroup = sfxGroup;

}

void Update()
{
  if (Input.GetKeyDown(KeyCode.F))
  {
    Ping();
  }
}

public void Ping()

{
  Source.PlayOneShot(BonkSoundEffect);
}
  
}
