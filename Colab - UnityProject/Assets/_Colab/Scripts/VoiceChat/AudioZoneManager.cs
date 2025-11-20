using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace _Colab.Scripts.UniNet
{
    /// <summary>
    /// This class manages the AudioZones and their audience.
    /// </summary>
    public class AudioZoneManager : MonoBehaviour
    {
        public static AudioZoneManager Instance;

        private Dictionary<AudioZone, List<short>> audioZoneAudienceList = new Dictionary<AudioZone, List<short>>();


        private void Awake()
        {
            Instance = this;
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerSpawned);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerDestroyed);
        }

        private void OnLocalPlayerSpawned(object obj)
        {
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.RegisterAudioZone, RegisterAudioZone);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.UnregisterAudioZone, UnregisterAudioZone);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.AnnouncementStateChanged, OnAnnouncementStateChanged);
        }

        private void OnLocalPlayerDestroyed(object obj)
        {
            EventHub.Instance.UnsubscribeGlobalEvent(EGlobalEvent.RegisterAudioZone, RegisterAudioZone);
            EventHub.Instance.UnsubscribeGlobalEvent(EGlobalEvent.UnregisterAudioZone, UnregisterAudioZone);
            EventHub.Instance.UnsubscribeGlobalEvent(EGlobalEvent.AnnouncementStateChanged, OnAnnouncementStateChanged);
        }

        private void OnAnnouncementStateChanged(object obj)
        {
            Debug.Log("OnAnnouncementStateChanged called with announcementstatus: " + (bool)obj);
            UpdateMuteStatusForAudiences(audioZoneAudienceList, !VoiceChatManager.Instance.SpatialAudio,
                (short)NetworkClient.localPlayer.netId, VoiceChatManager.Instance.PeerIDs);
            Debug.Log("OnAnnouncementStateChanged Send with VoiceChatManager Instance SpatialAudio: " +
                      VoiceChatManager.Instance.SpatialAudio.ToString());
        }

        private void RegisterAudioZone(object obj)
        {
            var newAudioZone = (AudioZone)obj;
            if (!audioZoneAudienceList.ContainsKey(newAudioZone))
            {
                newAudioZone.OnAudienceChanged += OnAudioZoneAudienceChanged;
                audioZoneAudienceList.Add(newAudioZone, newAudioZone.GetCurrentAudience());
                UpdateMuteStatusForAudiences(audioZoneAudienceList, !VoiceChatManager.Instance.SpatialAudio,
                    (short)NetworkClient.localPlayer.netId, VoiceChatManager.Instance.PeerIDs);
                Debug.Log("RegisterAudioZone called!");
            }
        }

        private void UnregisterAudioZone(object obj)
        {
            var audioZone = (AudioZone)obj;
            if (audioZoneAudienceList.ContainsKey(audioZone))
            {
                audioZone.OnAudienceChanged -= OnAudioZoneAudienceChanged;
                audioZoneAudienceList.Remove(audioZone);
                UpdateMuteStatusForAudiences(audioZoneAudienceList, !VoiceChatManager.Instance.SpatialAudio,
                    (short)NetworkClient.localPlayer.netId, VoiceChatManager.Instance.PeerIDs);
                Debug.Log("UnregisterAudioZone called!");
            }
        }

        private void OnAudioZoneAudienceChanged(AudioZone arg1, List<short> arg2)
        {
            if (!audioZoneAudienceList.ContainsKey(arg1))
            {
                audioZoneAudienceList.Add(arg1, arg2);
            }
            else
            {
                audioZoneAudienceList[arg1] = arg2;
            }

            UpdateMuteStatusForAudiences(audioZoneAudienceList, !VoiceChatManager.Instance.SpatialAudio,
                (short)NetworkClient.localPlayer.netId, VoiceChatManager.Instance.PeerIDs);
            Debug.Log("OnAudioZoneAudienceChanged called!");
        }

        private void UpdateMuteStatusForAudiences(Dictionary<AudioZone, List<short>> audience, bool announcementState,
            short localPeerId, List<short> connectedPeerIds)
        {
            Debug.Log("UpdateMuteStatusForAudiences called with announcementstate: " + announcementState.ToString());
            if (announcementState)
            {
                foreach (var id in connectedPeerIds)
                {
                    if (id != localPeerId)
                    {
                        VoiceChatManager.Instance.SetOwnMuteStatusForID(id, false);
                    }
                }

                Debug.Log("Unmuted All!");
            }
            else
            {
                //Check if localPeerID is in any AudioZone
                var myAudioZone = GetAudioZoneByPeerID(audience,localPeerId);

                //Iterates over all connected peers to unmute the ones in the same AudioZone and mute the others
                foreach (var id in connectedPeerIds)
                {
                    if (id != localPeerId)
                    {
                        var peerAudioZone = GetAudioZoneByPeerID(audience,id);
                        if (myAudioZone == peerAudioZone)
                        {
                            VoiceChatManager.Instance.SetOwnMuteStatusForID(id, false);
                            Debug.Log("Unmuted " + id + " because " + localPeerId + " is in the same audiozone!");
                        }
                        else
                        {
                            VoiceChatManager.Instance.SetOwnMuteStatusForID(id, true);
                            Debug.Log("Muted " + id + " because " + localPeerId + " is not in the same audiozone!");

                        }
                    }
                }
            }

            static AudioZone GetAudioZoneByPeerID(Dictionary<AudioZone, List<short>> audience, short peerID)
            {
                foreach (var audioZone in audience.Keys)
                {
                    List<short> peerIDList;
                    if (audience.TryGetValue(audioZone, out peerIDList))
                    {
                        if (peerIDList.Contains(peerID))
                        {
                            return audioZone;
                        }
                    }
                }

                return null; // PeerID not found in any AudioZone
            }
        }
    }
}