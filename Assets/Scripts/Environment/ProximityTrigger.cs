using Reflex.Attributes;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class ProximityTrigger : MonoBehaviour
{
    [SerializeField] private Sprite m_activeSprite;
    [SerializeField] private Sprite m_inactiveSprite;
    [SerializeField] private AudioClip m_triggerAudio;

    [SerializeField] private UnityEvent OnTrigger;

    [Inject] readonly private AudioManager AudioManager;

    private SpriteRenderer m_renderer;

    private void Awake()
    {
        m_renderer = GetComponent<SpriteRenderer>();
        m_renderer.sprite = m_activeSprite;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var foundPlayer = collision.GetComponent<PlayerController>();
        if (foundPlayer != null && foundPlayer.IsGrounded)
        {
            OnTrigger?.Invoke();
            AudioManager.PlaySfxAtLocation(m_triggerAudio, transform.position);
            m_renderer.sprite = m_inactiveSprite;
            this.enabled = false;
        }
    }

}
