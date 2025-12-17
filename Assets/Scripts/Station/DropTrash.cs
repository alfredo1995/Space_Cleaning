using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropTrash : MonoBehaviour
{

    private SpriteRenderer _sprite;
    private Rigidbody2D _rbPlayer;
    private GameObject _player;
    private TerraAnim _terraAnim;
    private WeightCounter _weightCounter;

    public SpriteRenderer Sprite { get => _sprite; set => _sprite = value; }

    private void Awake() {
        Sprite = GetComponent<SpriteRenderer>();
        _player = GameObject.FindGameObjectWithTag("Player");
        _rbPlayer = _player.GetComponent<Rigidbody2D>();
        _weightCounter = GameObject.Find("UI").GetComponent<WeightCounter>();
        _terraAnim = _player.GetComponent<TerraAnim>();
    }

    private void Start() {
        Sprite.enabled = false;
    }

    private void OnTriggerExit2D(Collider2D other) {
        if(other.gameObject.tag == "Player")
        {
            if(_rbPlayer.mass > 0.5f)
            {
                ShowSpriteTrash();
                _rbPlayer.mass = 0.5f;
                _weightCounter.TrashClean();
                _terraAnim.ChangeFrame(4, .5f);
            }
        }
    }



    private void ShowSpriteTrash()
    {
        Sprite.enabled = true;
    }
}
