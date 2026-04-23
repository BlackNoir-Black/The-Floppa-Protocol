using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip walkClip;
    public AudioClip runClip;

    void Update()
    {
        bool isMoving = Input.GetKey(KeyCode.W) ||
                        Input.GetKey(KeyCode.A) ||
                        Input.GetKey(KeyCode.S) ||
                        Input.GetKey(KeyCode.D);

        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        // ❌ НЕ двигается
        if (!isMoving)
        {
            if (audioSource.isPlaying)
                audioSource.Stop();

            return;
        }

        // 🏃 БЕГ
        if (isRunning)
        {
            if (audioSource.clip != runClip || !audioSource.isPlaying)
            {
                audioSource.clip = runClip;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        // 🚶 ХОДЬБА
        else
        {
            if (audioSource.clip != walkClip || !audioSource.isPlaying)
            {
                audioSource.clip = walkClip;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
    }
}