using UnityEngine;
using System.Collections;

public class PlaySoundWhileInTrigger : MonoBehaviour
{
    private AudioSource audioSource;
    private Coroutine fadeOutCoroutine;
    public float fadeDuration = 1.0f; // Dauer in Sekunden für das Ausfaden

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.GetComponent<PlayerComponent>().isLocalPlayer)
        {
            // Falls gerade ausgeblendet wird, abbrechen
            if (fadeOutCoroutine != null)
            {
                StopCoroutine(fadeOutCoroutine);
                fadeOutCoroutine = null;
                audioSource.volume = 1.0f; // Sofortige Wiederherstellung der Lautstärke
            }

            if (!audioSource.isPlaying)
            {
                audioSource.volume = 1.0f;
                audioSource.Play();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.GetComponent<PlayerComponent>().isLocalPlayer)
        {
            if (audioSource.isPlaying)
            {
                fadeOutCoroutine = StartCoroutine(FadeOutAndStop());
            }
        }
    }

    IEnumerator FadeOutAndStop()
    {
        float startVolume = audioSource.volume;

        float time = 0f;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, time / fadeDuration);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = 1.0f; // Zurücksetzen für nächstes Mal
        fadeOutCoroutine = null;
    }
}