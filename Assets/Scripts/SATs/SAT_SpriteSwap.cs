using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SAT_SpriteSwap : MonoBehaviour
{
    public Sprite[] sprites;
    public int hitCounter = 0;
    private int spriteIndex = 0;
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rb;
    private SAT_Defragment _defragment;
    private FailComm _failComm;

    private void Awake() {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();
        _defragment = GetComponent<SAT_Defragment>();
        
        GameObject commHitObj = GameObject.Find("Comm_HIT");
        if (commHitObj != null)
        {
            _failComm = commHitObj.GetComponent<FailComm>();
        }
    }
    
    private void Start() {
        if (_rb != null)
        {
            _rb.freezeRotation = true;
        }
    }

    private void SpriteSwap()
    {
        Debug.Log($"[SAT_SpriteSwap] SpriteSwap iniciado. HitCounter: {hitCounter}, Sprites.Length: {sprites.Length}");
        
        if(hitCounter < sprites.Length)
        {
            hitCounter++;
            Debug.Log($"[SAT_SpriteSwap] HitCounter incrementado para: {hitCounter}");
            
            if(hitCounter == 1) 
            { 
                spriteIndex++; 
                Debug.Log("[SAT_SpriteSwap] Primeira colisão - ShowFailComm()");
                ShowFailComm(); 
            }
            if(hitCounter == 3 && _failComm != null) 
            { 
                spriteIndex++; 
                Debug.Log("[SAT_SpriteSwap] Terceira colisão - DelayHover()");
                _failComm.StartCoroutine(_failComm.DelayHover()); 
            }
            if(hitCounter == 4 && _rb != null) 
            { 
                spriteIndex++; 
                Debug.Log("[SAT_SpriteSwap] Quarta colisão - destravar rotação");
                _rb.freezeRotation = false;
            }
            
            if (_spriteRenderer != null && spriteIndex < sprites.Length)
            {
                _spriteRenderer.sprite = sprites[spriteIndex];
                Debug.Log($"[SAT_SpriteSwap] Sprite trocado para index: {spriteIndex}");
            }
        }
        else
        {
            Debug.Log("[SAT_SpriteSwap] Limite de hits atingido - CreateSmallDebris()");
            if (_defragment != null)
            {
                _defragment.CreateSmallDebris();
            }
            else
            {
                Debug.LogWarning("[SAT_SpriteSwap] _defragment é NULL!");
            }
        }
    }

    private void ShowFailComm()
    {
        if (_failComm != null)
        {
            _failComm.ChangeX();
            _failComm.StartCoroutine(_failComm.Show());
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        Debug.Log($"[SAT_SpriteSwap] Colisão detectada com {collision.gameObject.name}");
        SpriteSwap();
        Debug.Log($"[SAT_SpriteSwap] SpriteSwap executado. HitCounter: {hitCounter}");
    }

}
