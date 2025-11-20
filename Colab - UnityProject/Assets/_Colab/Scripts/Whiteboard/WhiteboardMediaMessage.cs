using Mirror;

namespace _Colab.Scripts.Whiteboard
{
    /// <summary>
    /// This struct used for sending media messages over the network.
    /// </summary>
    public struct WhiteboardMediaMessage : NetworkMessage
    {
        public string mediaUrl;
        public int mediaId;

        public WhiteboardMediaMessage(string mediaUrl, int mediaId)
        {
            this.mediaUrl = mediaUrl;
            this.mediaId = mediaId;
        }
    }
}