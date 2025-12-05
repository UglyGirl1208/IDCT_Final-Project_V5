using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class CaneCollisionSound : MonoBehaviour
{
    public AudioClip hitSound;
    public string obstacleTag = "Obstacle";

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // 3D 聲音

        var rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Cane Trigger 到：{other.name}, Tag = {other.tag}");

        if (other.CompareTag(obstacleTag) && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
    }
}
