using Mirror;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// NetworkMessage Class used to synchronize Peer List across Network.
/// </summary>
public struct PeerListSyncArgs : NetworkMessage
{
    public List<short> PeerIDs;
    public List<int> ConnectionIDs;
    public PeerListSyncArgs(List<short> peerIDs, List<int> connectionIDs)
    {
        this.PeerIDs = peerIDs;
        this.ConnectionIDs = connectionIDs;
    }
    public PeerListSyncArgs(Dictionary<short, int> peerIDConnectionIDLookup)
    {
        this.PeerIDs = peerIDConnectionIDLookup.Keys.ToList();
        this.ConnectionIDs = peerIDConnectionIDLookup.Values.ToList();
    }
}
