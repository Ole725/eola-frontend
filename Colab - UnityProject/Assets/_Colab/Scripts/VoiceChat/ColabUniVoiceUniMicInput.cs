using System;
using Adrenak.UniMic;
using Adrenak.UniVoice;
using UnityEngine;

namespace _Colab.Scripts.UniNet
{
    /// <summary>
    /// This Class overrides the unmutable Class UniVoiceUniMicInput.
    /// </summary>
    public class ColabUniVoiceUniMicInput : IAudioInput
    {
        const string TAG = "UniVoiceUniMicInput";

        public event Action<int, float[]> OnSegmentReady;

        public int Frequency => Mic.Instance.Frequency;

        public int ChannelCount =>
            Mic.Instance.AudioClip == null ? 0 : Mic.Instance.AudioClip.channels;

        public int SegmentRate => 1000 / Mic.Instance.SampleDurationMS;

        public ColabUniVoiceUniMicInput(int deviceIndex = 0, int frequency = 16000, int sampleLen = 100)
        {
            if (Mic.Instance.Devices.Count > 0)
            {
                Mic.Instance.SetDeviceIndex(deviceIndex);
                Mic.Instance.StartRecording(frequency, sampleLen);
                Debug.unityLogger.Log(TAG, "Start recording.");
                Mic.Instance.OnSampleReady += Mic_OnSampleReady;
            }
            //throw new Exception("Must have recording devices for Microphone input");
        }

        void Mic_OnSampleReady(int segmentIndex, float[] samples)
        {
            OnSegmentReady?.Invoke(segmentIndex, samples);
        }

        public void Dispose()
        {
            Mic.Instance.OnSampleReady -= Mic_OnSampleReady;
        }
    }
}