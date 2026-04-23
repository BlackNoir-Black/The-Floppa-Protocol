using UnityEngine;

public class EnemySoundZones : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource walkSource;
    public AudioSource runSource;

    [Header("Audio Clips")]
    public AudioClip walkClip;
    public AudioClip runClip;

    [Header("Settings")]
    public Transform player;
    public float outerRadius = 6f;
    public float innerRadius = 2.5f;

    void Start()
    {
        // Подгружаем клипы
        walkSource.clip = walkClip;
        runSource.clip = runClip;

        walkSource.loop = true;
        runSource.loop = true;

        walkSource.Stop();
        runSource.Stop();
    }

    void Update()
    {
        float dist = Vector2.Distance(transform.position, player.position);

        bool inOuter = dist <= outerRadius;
        bool inInner = dist <= innerRadius;

        // 🔴 Ближняя зона (бег)
        if (inInner)
        {
            if (!runSource.isPlaying)
                runSource.Play();

            if (walkSource.isPlaying)
                walkSource.Stop();

            return;
        }

        // 🟡 Дальняя зона (ходьба)
        if (inOuter)
        {
            if (!walkSource.isPlaying)
                walkSource.Play();

            if (runSource.isPlaying)
                runSource.Stop();

            // плавная громкость (как Source)
            float t = 1 - (dist - innerRadius) / (outerRadius - innerRadius);
            walkSource.volume = Mathf.Clamp01(t);

            return;
        }

        // ⚫ вне зоны
        if (walkSource.isPlaying)
            walkSource.Stop();

        if (runSource.isPlaying)
            runSource.Stop();
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, outerRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, innerRadius);
    }
}