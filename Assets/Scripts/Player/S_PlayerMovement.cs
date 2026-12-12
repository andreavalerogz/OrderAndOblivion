using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class S_PlayerMovement : MonoBehaviour
{
    public float speed = 3f;
    AudioSource audioSource;

    [SerializeField] AudioClip footstepSound;
    private float distance;
    private float footstepDistance = 1.5f;

    private Vector3 beginPosition;
    private Quaternion beginRotation;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        beginPosition = transform.position;
        beginRotation = transform.rotation;
    }

    void Update()
    {
        Vector3 dir = S_PlayerInputActions.instance.inputs.Player.Move.ReadValue<Vector2>();
        dir.z = dir.y;
        dir.y = 0;

        dir = transform.TransformDirection(dir); // local -> movimiento del mundo

        Vector3 movement = dir * speed * Time.deltaTime;
        transform.position += movement;

        distance += movement.magnitude;
        if (distance >= footstepDistance)
        {
            playFootstepSound();
            distance = 0f;
        }
    }

    void playFootstepSound()
    {
        if (audioSource != null && footstepSound != null)
        {
            audioSource.pitch = Random.Range(1f, 1.7f);
            audioSource.PlayOneShot(footstepSound, 0.6f);
        }
    }

    public void respawnPosition()
    {
        transform.position = beginPosition;
        transform.rotation = beginRotation;
    }
}
