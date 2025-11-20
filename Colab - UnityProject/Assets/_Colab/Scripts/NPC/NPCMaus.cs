using System.Collections;
using _Colab.Scripts.AssetLibrary;
using UnityEngine;

public class NPCMaus : MonoBehaviour
{
    [Header("NPC Audio")]
    [SerializeField] AudioClip audioClip;
    private AudioSource audioSource;

    
    [Header("Mouse Tooltip")]
    [SerializeField] private GameObject mouseTooltip;
    [SerializeField] private GameObject mouseTooltipIcon;
    [SerializeField] private Transform tooltipTransform;

    private Animator animator;
    private CharacterController characterController;
    private Vector3 velocity;
    private float gravity = -10f;
    private bool inTrigger = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inTrigger = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inTrigger = false;
            DisplayMouseTooltip(false);
        }
    }
    
    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        characterController = GetComponent<CharacterController>();
        audioSource.clip = audioClip;
    }
    void OnEnable()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
        audioSource.clip = audioClip;
        if(animator == null)
        {
            animator = GetComponent<Animator>();
        }
        startTalkAnimation(false);
        AssetLibraryRaycaster.OnObjectHit += HandleOnObjectHit;
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.OpenUIPanel, HanldeOpenUIPanelEvent);
    }
    private void HanldeOpenUIPanelEvent(object args)
    {
        OpenPanelEventArgs eventArgs = (OpenPanelEventArgs)args;
        if (eventArgs.PanelID != PanelID.None)
        {
            if (audioSource.isPlaying)
            {
                Debug.Log("NPC Audio is playing, pausing it.");
                audioSource.Pause();
                startTalkAnimation(false);
            }
        }
        
    }
    private void OnDisable()
    {
        AssetLibraryRaycaster.OnObjectHit -= HandleOnObjectHit;
    }
    private void HandleOnObjectHit(GameObject hitObject)
    {
        if (!hitObject.GetComponent<NPCMaus>())
        {
            AssetLibraryUIManager.Instance.ResetTooltips();
            DisplayMouseTooltip(false);
            return;
        }
        if(!CheckNPC(hitObject) || !inTrigger)
        {
            return;
        }
        
        DisplayMouseTooltip(true);
        HandleObjectClick(hitObject);
    }
    private bool CheckNPC(GameObject hitObject)
    {
        return hitObject == this.gameObject;
    }
    private void HandleObjectClick(GameObject hitObject)
    {
        if (!CheckNPC(hitObject) || !inTrigger) 
            return;

        if (Input.GetMouseButtonUp(0))
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
                StartCoroutine(WaitForAudioStart());
            }
            else if (audioSource.isPlaying)
            {
                audioSource.Pause();
                startTalkAnimation(false);
            }
            DisplayMouseTooltip(false);
        }
    }
    
    private void startTalkAnimation(bool state)
    {
        animator.SetBool("Wave", !state);
        animator.SetBool("Talking", state);
    }
    


    private IEnumerator WaitForAudioStart()
    {
        yield return new WaitForSeconds(2);
        startTalkAnimation(true);
    }

    void Update()
    {
        gravityHandler();
        
        if(!audioSource.isPlaying)
        {
            startTalkAnimation(false);
        }
    }

    private void gravityHandler()
    {
        bool isGrounded = characterController.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }

        characterController.Move(velocity * Time.deltaTime);
    }


    private void DisplayMouseTooltip(bool state)
    {
        if (state)
        {
            var cam = Camera.main;

            mouseTooltip.SetActive(true);
            Vector3 screenPos = cam.WorldToScreenPoint(tooltipTransform.position);
            mouseTooltipIcon.transform.position = screenPos;

            var distance = (cam.transform.position - tooltipTransform.position).magnitude;

            var minDistance = 10f;
            var maxDistance = 50f;
            var minScale = 0.5f;
            var maxScale = 0.2f;

            var scale = Mathf.Lerp(minScale, maxScale, Mathf.InverseLerp(minDistance, maxDistance, distance));
            mouseTooltipIcon.transform.localScale = new Vector3(scale, scale, scale);
        }
        else
        {
            mouseTooltip.SetActive(false);
        }
    }
}
