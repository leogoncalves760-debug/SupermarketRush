using UnityEngine;

public class NPCBumpSound : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip gruntClip;
    
    [Header("Detection")]
    public string npcTag = "NPC";
    public float cooldown = 0.5f;

    private float lastBumpTime = -999f;

    private void OnCollisionEnter(Collision collision)
    {
        TryPlay(collision.gameObject);
    }

    private void TryPlay(GameObject other)
    {
        if (!other.CompareTag(npcTag)) return;
        if (Time.time < lastBumpTime + cooldown) return;
        
        lastBumpTime = Time.time;
        audioSource.PlayOneShot(gruntClip);
    }
}
