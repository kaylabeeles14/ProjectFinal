using UnityEngine;
using TMPro;
using UnityEngine.Audio;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Setting")]
[SerializeField] private Camera playerCamera;
[SerializeField] private float interactRange = 3f;
[SerializeField] private TextMeshProUGUI promptText; 
[SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Audio")]
[SerializeField] private AudioSource audioSource;
[SerializeField] private AudioMixerGroup sfxGroup;

private void Awake()
{
    if(audioSource == null)
    {
    audioSource = GetComponent<AudioSource>();
    }

    if(audioSource != null && sfxGroup != null)
    {
        audioSource.outputAudioMixerGroup = sfxGroup;
    }
}
    private void Update()
    {
        
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactRange))
        {
            Pickup item = hit.collider.GetComponent<Pickup>();

            if (item != null)
            {
                promptText.gameObject.SetActive(true);
                promptText.text = item.promptMessage;

                if (Input.GetKeyDown(interactKey))
                {
                    if (audioSource != null && item.BonkSoundEffect != null)
                    {
                        audioSource.PlayOneShot(item.BonkSoundEffect);
                    }
                    item.Interact();
                    promptText.gameObject.SetActive(false);
                }
                return;
            }
        }
        promptText.gameObject.SetActive(false);
    }
}
