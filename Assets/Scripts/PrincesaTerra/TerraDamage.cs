using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerraDamage : MonoBehaviour
{
    private TerraAnim _terraAnim;
    private LifeUI _lifeUI;

    [SerializeField]
    private GameConfigSO _terraConfig;
    private float _startLife;

    private void Awake() {
        _terraAnim = GetComponent<TerraAnim>();
        _lifeUI = GameObject.Find("UI").GetComponent<LifeUI>();
        _startLife = _terraConfig.life;
    }
    
    private void Damage(GameObject obj)
    {
        if(obj.tag == "Garbage")
        {
            _lifeUI.LoseLife(obj.GetComponent<Rigidbody2D>().mass);
        }
        if(obj.tag == "SAT")
        {
            _lifeUI.LoseLife((_terraConfig.loseLifePercent / 100) * _startLife);
        }
        _terraAnim.ChangeFrame(2, 0.2f);
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.GetComponent<MoveStation>() != null)
        {
            return;
        }
        
        Damage(other.gameObject);
    }

}
