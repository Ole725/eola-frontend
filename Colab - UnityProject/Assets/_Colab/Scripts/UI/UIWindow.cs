
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;


[RequireComponent(typeof(CanvasGroup))]
public class UIWindow : MonoBehaviour
{

    // Defines the amount of time needed to fade in or out if not overwritten
    [SerializeField]
    private float DefaultFadeTime = 0.15f;

    // Defines whether or not the gameobject should be disabled after fading out
    [SerializeField]
    private bool DisableGOAfterFade = false;


    protected float overrideFadeTime = 0;
    private CanvasGroup canvasGroup;
    protected CanvasGroup CanvasGroup
    {
        get
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                {
                    canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }

            return canvasGroup;
        }
    }
    
    bool activeCoroutineRunning;

    public bool Active
    {
        get
        {
            return active;
        }
        private set
        {
            if (active != value)
            {
                active = value;
                if (gameObject.activeInHierarchy && Application.isPlaying)
                {
                    if (!activeCoroutineRunning)
                    {
                        StartCoroutine(Enable());
                    }
                }
                else
                {
                    CanvasGroup.interactable = active;
                    CanvasGroup.blocksRaycasts = active;
                    CanvasGroup.alpha = active ? 1 : 0;
                }

                if (Application.isPlaying)
                {
                    ActiveStateChanged?.Invoke(active);
                }
            }
        }
    }
    bool active = true;

    [NonSerialized]
    public Action<bool> ActiveStateChanged;

    protected virtual void Awake()
    {
        Active = false;
        CanvasGroup.interactable = Active;
        CanvasGroup.blocksRaycasts = Active;
        CanvasGroup.alpha = Active ? 1 : 0;

    }

    // called to activate the ui window
    public virtual void Activate(UIPanel previousPanel = null, object parameter = null, float overrideFadeTime = 0)
    {
        this.overrideFadeTime = overrideFadeTime;
        gameObject.SetActive(true);
        Active = true;
        if (Application.isPlaying)
        {
            OnActivate(previousPanel, parameter);
        }
    }
    // called to deactivate the ui window
    public virtual void Deactivate(float overrideFadeTime = 0)
    {
        this.overrideFadeTime = overrideFadeTime;
        Active = false;
        if (Application.isPlaying)
        {
            OnDeactivate();
        }
    }


    // called when the window gets activated
    protected virtual void OnActivate(UIPanel previousPanel = null, object parameter = null)
    {
        LocalizationSettings.Instance.OnSelectedLocaleChanged += OnLocalizationChanged;
        UpdateUI();
    }

    // called when the window gets deactivated
    protected virtual void OnDeactivate()
    {
        LocalizationSettings.Instance.OnSelectedLocaleChanged -= OnLocalizationChanged;
    }

    // called when the enable/disable coroutine is finished
    protected virtual void OnCoroutineFinished()
    {

    }

    // called when the localisation changed
    protected virtual void OnLocalizationChanged(Locale locale)
    {
        UpdateUI();
    }


    IEnumerator Enable()
    {
        activeCoroutineRunning = true;
        CanvasGroup.interactable = Active;
        CanvasGroup.blocksRaycasts = Active;

        float time = overrideFadeTime != 0 ? overrideFadeTime : DefaultFadeTime;
        float timer = Active ? 0 : time;
        while ((Active && timer < time) || (!Active && timer > 0))
        {
            yield return new WaitForEndOfFrame();
            timer = Active ? (timer + Time.deltaTime) : (timer - Time.deltaTime);

            CanvasGroup.alpha = Mathf.Lerp(0, 1, timer / time);
        }
        activeCoroutineRunning = false;
        CanvasGroup.alpha = Active ? 1 : 0;
        overrideFadeTime = 0;
        OnCoroutineFinished();
        CanvasGroup.interactable = Active;
        CanvasGroup.blocksRaycasts = Active;
        if(!Active && DisableGOAfterFade)
        { 
            gameObject.SetActive(false); 
        }
    }

    // called when the UI should be updated, should be overwritten by the inheritance classes
    protected virtual void UpdateUI()
    {

    }

    // helper functions to open and close panels in editor
#if UNITY_EDITOR
    public void ClosePanel()
    {
        CanvasGroup.interactable = false;
        CanvasGroup.blocksRaycasts = false;
        CanvasGroup.alpha = 0;
    }

    public void OpenPanel()
    {
        CanvasGroup.interactable = true;
        CanvasGroup.blocksRaycasts = true;
        CanvasGroup.alpha = 1;
    }
#endif
}
