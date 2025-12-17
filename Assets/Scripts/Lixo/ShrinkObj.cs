using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShrinkObj : MonoBehaviour
{
    public bool shrinking;
    private Vector3 _originScale;
    private ShrinkConfig _setupShrink;
    private GetSpawnMode _spawn;
    private Transform _target;
    private TrashConfig _trashConfig;
    private TerraAnim _terraAnim;

    private void Awake() {
        _setupShrink = GameObject.Find("funil_scale_FX").GetComponent<ShrinkConfig>();
        _spawn = GetComponent<GetSpawnMode>();
        _target = GameObject.Find("funil_target").transform;
        _originScale =  transform.localScale;
        _trashConfig = GetComponent<TrashConfig>();
        _terraAnim = GameObject.FindWithTag("Player").GetComponent<TerraAnim>();
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.name == _setupShrink.gameObject.name)
        {
            shrinking = true;
        }
    }

    private void Shrink()
    {
        //guardar tamanho inicial
        //definir tamanho minimo
        //encolher até tamanho mínimo
        if (transform.localScale.y > _setupShrink.targetScale.y)
        {
            //Debug.Log("Diminuindo");
            transform.localScale = Vector3.MoveTowards(transform.localScale, _setupShrink.targetScale, Time.fixedDeltaTime * _setupShrink.shrinkSpeed);
            _terraAnim.ChangeFrame(1);
        }
        else 
        {
            shrinking = false;
            transform.localScale = _originScale;
            _spawn.CheckSpawnMode();
            _trashConfig.UpdateMass();
            _terraAnim.ChangeFrame();
        }
    }

    private void Attract()
    {
        transform.position = Vector3.MoveTowards(transform.position, _target.position, Time.fixedDeltaTime * _setupShrink.attractSpeed);
    }


    private void FixedUpdate()
    {
        if(shrinking)
        {
            Shrink();
            Attract();
        }
    }

}
