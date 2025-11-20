using System;
using System.Collections.Generic;
using System.Linq;
using Mirror;
using UnityEngine;

/// <summary>
/// This class is used to manage the audience of an audio zone.
/// </summary>
public class AudioZone : NetworkBehaviour
{
    public SyncList<short> zonePeerIDs = new SyncList<short>();
    public Action<AudioZone,List<short>> OnAudienceChanged;


    private void Awake()
    {
        zonePeerIDs.Callback += OnZonePeerIDsChanged;
    }
    private void Start()
    {
        OnAudienceChanged?.Invoke(this, zonePeerIDs.ToList());
    }
    private void OnEnable()
    {
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.RegisterAudioZone, this);
    }
    private void OnDisable()
    {
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.UnregisterAudioZone, this);
    }


    /// <summary>
    /// Returns the current audience of the audio zone.
    /// </summary>
    /// <returns></returns>
    public List<short> GetCurrentAudience()
    {
        return zonePeerIDs.ToList();
    }


    private void OnZonePeerIDsChanged(SyncList<short>.Operation op, int itemIndex, short oldItem, short newItem)
    {
        OnAudienceChanged?.Invoke(this, zonePeerIDs.ToList());
    }
    private void OnTriggerEnter(Collider other)
    {
        if (isServer)
        {
            AddPeerToAudioZone(other);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (isServer)
        {
            RemovePeerFromAudioZone(other);
        }
    }
    private void AddPeerToAudioZone(Collider other)
    {
        if (isServer)
        {
            var playerNetIdentity = other.gameObject.GetComponent<NetworkIdentity>();
            if (playerNetIdentity)
            {
                var peerID = (short)playerNetIdentity.netId;
                zonePeerIDs.Add(peerID);
            }
        }
    }
    private void RemovePeerFromAudioZone(Collider other)
    {
        if (isServer)
        {
            var playerNetIdentity = other.gameObject.GetComponent<NetworkIdentity>();
            if (playerNetIdentity)
            {
                var peerID = (short)playerNetIdentity.netId;
                zonePeerIDs.Remove(peerID);
            }
        }
    }
}