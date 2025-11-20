
using UnityEngine;
using UnityEngine.UI;
using ReadyPlayerMe;

namespace Colab
{
    /// <summary>
    /// Panel for creating a custom user avatar this is using the <see cref="ReadyPlayerMe.AvatarCreatorStateMachine"/> and the panels from the ready player me samples 
    /// </summary>
    public class AvatarCreationPanel : UIPanel
    {
        [Header("Scene References")]
        [SerializeField] private ColabAvatarCreatorStateMachine avatarCreatorStateMachine;

        [SerializeField] private Button exitCreationButton;
        
        private void Start()
        {
            avatarCreatorStateMachine.AvatarSaved += OnAvatarSaved;
            SetupButton();
        }
        protected override void OnActivate(UIPanel previousPanel = null, object parameter = null)
        {
            base.OnActivate(previousPanel, parameter);        

        }
        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            avatarCreatorStateMachine.ResetState();
        }
        protected override void UpdateUI()
        {
            base.UpdateUI();
        }

        private void SetupButton()
        {
            exitCreationButton.onClick.RemoveAllListeners();
            exitCreationButton.onClick.AddListener(ExitAvatarCreation);
        }

        private void ExitAvatarCreation()
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.MainMenu, null, true));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarPreview, null, false));
        }

        private void OnAvatarSaved(string avatarId)
        {

            string avatarUrl = "https://models.readyplayer.me/" + avatarId + ".glb";
            UserAvatarManager.Instance.UserAvatar = avatarUrl;
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.MainMenu, null, true));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarSelection, null, false));
        }

    }

}