using Adrenak.UniVoice;
using Mirror;

/// <summary>
/// A network message that contains data of an audio segment.
/// </summary>
public struct AudioSegmentNetworkMessage : NetworkMessage
{
    public short recipient;
    public short sender;
    public int segmentIndex;
    public int frequency;
    public int channelCount;
    public float[] samples;
    public bool SpatialAudio;

    public AudioSegmentNetworkMessage(short sender, short receipient, ChatroomAudioSegment audioMsg, bool spatialAudio)
    {
        this.sender = sender;
        this.recipient = receipient;
        this.segmentIndex = audioMsg.segmentIndex;
        this.frequency = audioMsg.frequency;
        this.channelCount = audioMsg.channelCount;
        this.samples = audioMsg.samples;
        this.SpatialAudio = spatialAudio;
    }
}

