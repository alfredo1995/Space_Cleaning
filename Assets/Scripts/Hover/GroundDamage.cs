using UnityEngine;

public class GroundDamage : MonoBehaviour
{
    [Header("Ground Damage Settings")]
    [Tooltip("Dano por segundo ao tocar no chão")]
    [SerializeField] private float damagePerSecond = 10f;
    
    [Tooltip("Tag do chão/Terra")]
    [SerializeField] private string groundTag = "Untagged";
    
    [Tooltip("Layer do chão (deixe vazio para usar tag)")]
    [SerializeField] private LayerMask groundLayer;
    
    [Header("References")]
    [SerializeField] private LifeUI lifeUI;
    
    [Header("Feedback Visual")]
    [Tooltip("Cor do sprite quando está no chão")]
    [SerializeField] private Color damageColor = new Color(1f, 0.5f, 0.5f, 1f);
    
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isTouchingGround = false;
    private float damageTimer = 0f;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        
        if (lifeUI == null)
        {
            GameObject uiObject = GameObject.Find("UI");
            if (uiObject != null)
            {
                lifeUI = uiObject.GetComponent<LifeUI>();
            }
        }
        
        if (lifeUI == null)
        {
            Debug.LogError("[GroundDamage] LifeUI não encontrado! Configure no Inspector.");
        }
    }

    private void Update()
    {
        if (isTouchingGround)
        {
            damageTimer += Time.deltaTime;
            
            if (damageTimer >= 1f)
            {
                ApplyDamage(damagePerSecond);
                damageTimer = 0f;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsGround(collision.gameObject))
        {
            isTouchingGround = true;
            damageTimer = 0f;
            
            if (showDebugLogs)
            {
                Debug.Log("[GroundDamage] Jogador tocou no chão! Começando dano contínuo.");
            }
            
            if (spriteRenderer != null)
            {
                spriteRenderer.color = damageColor;
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (IsGround(collision.gameObject))
        {
            isTouchingGround = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (IsGround(collision.gameObject))
        {
            isTouchingGround = false;
            damageTimer = 0f;
            
            if (showDebugLogs)
            {
                Debug.Log("[GroundDamage] Jogador saiu do chão! Parando dano.");
            }
            
            if (spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }
        }
    }

    private bool IsGround(GameObject obj)
    {
        if (groundLayer != 0)
        {
            return ((1 << obj.layer) & groundLayer) != 0;
        }
        else
        {
            return obj.CompareTag(groundTag);
        }
    }

    private void ApplyDamage(float damage)
    {
        if (lifeUI != null)
        {
            if (showDebugLogs)
            {
                Debug.Log($"[GroundDamage] Aplicando {damage} de dano por estar no chão!");
            }
            
            lifeUI.LoseLife(damage);
        }
        else
        {
            Debug.LogError("[GroundDamage] LifeUI está NULL! Não foi possível aplicar dano.");
        }
    }

    private void OnValidate()
    {
        if (damagePerSecond < 0)
        {
            damagePerSecond = 0;
            Debug.LogWarning("[GroundDamage] Damage Per Second não pode ser negativo!");
        }
    }
}
