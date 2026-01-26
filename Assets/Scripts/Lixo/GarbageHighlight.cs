using UnityEngine;

public class GarbageHighlight : MonoBehaviour
{
    [Header("Referências")]
    public GameObject m_HighlightSprite;
    
    [Header("Configurações de Visibilidade")]
    public float visibilityDistance = 8f;
    public float maxAlpha = 0.35f;
    public float minAlpha = 0.15f;
    
    [Header("Configurações de Piscar")]
    public float blinkSpeed = 3f;
    public float blinkThreshold = 4f;
    
    private GameObject m_Player;
    private SpriteRenderer m_SpriteRenderer;
    private float distance;
    private float blinkTimer;

    private void Start()
    {
        m_Player = GameObject.FindGameObjectWithTag("Player");
        if (m_HighlightSprite != null)
        {
            m_SpriteRenderer = m_HighlightSprite.GetComponent<SpriteRenderer>();
            m_HighlightSprite.SetActive(false);
        }
    }

    private void Update()
    {
        if (m_Player == null || m_HighlightSprite == null || m_SpriteRenderer == null) return;

        distance = Vector3.Distance(transform.position, m_Player.transform.position);

        if (distance <= visibilityDistance)
        {
            if (!m_HighlightSprite.activeSelf)
            {
                m_HighlightSprite.SetActive(true);
            }

            float baseAlpha = Mathf.Lerp(maxAlpha, minAlpha, distance / visibilityDistance);
            
            if (distance <= blinkThreshold)
            {
                blinkTimer += Time.deltaTime * blinkSpeed;
                float blinkFactor = (Mathf.Sin(blinkTimer) + 1f) * 0.5f;
                baseAlpha = Mathf.Lerp(minAlpha, maxAlpha, blinkFactor);
            }
            
            Color color = m_SpriteRenderer.color;
            color.a = baseAlpha;
            m_SpriteRenderer.color = color;
        }
        else if (m_HighlightSprite.activeSelf)
        {
            m_HighlightSprite.SetActive(false);
            blinkTimer = 0f;
        }
    }
}
