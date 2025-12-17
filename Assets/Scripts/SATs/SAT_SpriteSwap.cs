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
        _failComm = GameObject.Find("Comm_HIT").GetComponent<FailComm>();
    }
    
    private void Start() {
        _rb.freezeRotation = true;
    }

    private void SpriteSwap()
    {
        if(hitCounter < sprites.Length)
        {
            hitCounter++;
            if(hitCounter == 1) { spriteIndex++; ShowFailComm(); }
            if(hitCounter == 3) { spriteIndex++; _failComm.StartCoroutine(_failComm.DelayHover()); }
            if(hitCounter == 4 ) { spriteIndex++; _rb.freezeRotation = false;}
            _spriteRenderer.sprite = sprites[spriteIndex];
        }
        else{
            _defragment.CreateSmallDebris();
        }
    }

    private void ShowFailComm()
    {
        _failComm.ChangeX();
        _failComm.StartCoroutine(_failComm.Show());
    }

    private void OnCollisionEnter2D() {
        // Debug.Log("Dano");
        SpriteSwap();
    }

}
