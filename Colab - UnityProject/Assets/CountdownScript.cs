using UnityEngine;
using TMPro;

public class CountdownTrigger : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    public AudioSource gongAudio;
    public float countdownTime = 360f; // 6 minutes

    private float currentTime;
    private bool isCounting = false;

    private void Start()
    {
        gongAudio = gameObject.GetComponent<AudioSource>();
        ResetTimer();
    }

    private void Update()
    {
        if (isCounting)
        {
            currentTime -= Time.deltaTime;

            if (currentTime <= 0)
            {
                currentTime = 0;
                isCounting = false;
                UpdateText();

                if (gongAudio != null)
                    gongAudio.Play();

                Invoke(nameof(ResetTimer), 10f);
            }
            else
            {
                UpdateText();
            }
        }
    }

    private void UpdateText()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        countdownText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void ResetTimer()
    {
        currentTime = countdownTime;
        UpdateText();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.GetComponent<PlayerComponent>().isLocalPlayer)
        {
            isCounting = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.GetComponent<PlayerComponent>().isLocalPlayer)
        {
            isCounting = false;
        }
    }
}