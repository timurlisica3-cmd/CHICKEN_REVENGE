using UnityEngine;

public class SurfaceSoundTrigger : MonoBehaviour
{
    [Header("Настройки звука для этой поверхности")]
    [SerializeField] private AudioClip footstepSound; // Звук обычного шага
    [SerializeField] private AudioClip landSound;     // Звук приземления (опционально)

    [Header("Настройки триггера")]
    [SerializeField] private float stepCooldown = 0.35f; // Задержка между шагами, чтобы звуки не сливались

    private AudioSource audioSource;
    private float lastStepTime;

    private void Awake()
    {
        // Пытаемся найти AudioSource на самом объекте или создаем его автоматически
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f; // Делаем звук 3D, чтобы он шёл из-под ног
        }
    }

    // Этот метод срабатывает, когда CharacterController (игрок) наступает на объект
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Проверяем, что наступивший объект — это наш локальный игрок
        CharacterMotor player = hit.collider.GetComponent<CharacterMotor>();

        if (player != null)
        {
            // Проверяем, что игрок действительно двигается (а не просто стоит) и прошла задержка
            if (player.characterController.velocity.sqrMagnitude > 0.1f && Time.time - lastStepTime > stepCooldown)
            {
                PlaySound(footstepSound);
            }
        }
    }

    // Если на объекте пола стоит галочка "Is Trigger" в BoxCollider, будет работать этот метод
    private void OnTriggerStay(Collider other)
    {
        CharacterMotor player = other.GetComponent<CharacterMotor>();

        if (player != null && player.IsGrounded())
        {
            if (player.characterController.velocity.sqrMagnitude > 0.1f && Time.time - lastStepTime > stepCooldown)
            {
                PlaySound(footstepSound);
            }
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
            lastStepTime = Time.time;
        }
    }
}