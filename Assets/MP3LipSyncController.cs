using UnityEngine;
using static OVRLipSync;

public class MP3LipSyncController : MonoBehaviour
{
    // Drag your AudioPlayer GameObject (from Step 8) here in the Inspector
    public AudioSource audioSource; 
    
    // Drag the OVRLipSyncContext component from your Avatar here
    public OVRLipSyncContext lipSyncContext; 

    // Drag your MP3 file (AudioClip) here
    public AudioClip speechClip; 
    
    void Start()
    {
        if (audioSource != null && lipSyncContext != null && speechClip != null)
        {
            // Set the audio clip to the source and start playing
            audioSource.clip = speechClip;
            audioSource.Play();
            
            // This is the key line: Tell the LipSync Context to start processing 
            // the audio from the source we just started playing.
            lipSyncContext.audioSource = audioSource;
        }
        else
        {
            Debug.LogError("MP3LipSyncController setup is incomplete. Check the Inspector!");
        }
    }
}