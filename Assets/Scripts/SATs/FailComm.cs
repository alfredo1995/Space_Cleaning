using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FailComm : MonoBehaviour
{
    public float minX;
    public float maxX;
    private SpriteRenderer _spriteRenderer;
    private HoverController _hover;
    
    [SerializeField]
    private GameConfigSO _gameConfig;

    private void Awake() {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.enabled = false;
        _hover = GameObject.FindWithTag("Player").GetComponent<HoverController>();
    }

    public void ChangeX()
    {
        transform.localPosition = new Vector3(Random.Range(minX, maxX), transform.localPosition.y, transform.localPosition.z);
    }

    public IEnumerator Show()
    {
        _spriteRenderer.enabled = true;
        yield return new WaitForSeconds(_gameConfig.gpsShowTime);
        _spriteRenderer.enabled = false;
    }

    public IEnumerator DelayHover()
    {
        //delay 2 seg após colisão
        yield return new WaitForSeconds(2f);
        //hover falha por um segundo
        _hover.failComm = true;
        yield return new WaitForSeconds(1f);
        _hover.failComm = false;
    }

    public IEnumerator FailHover()
    {
        //delay 2 seg após SAT destruído
        yield return new WaitForSeconds(2f);
        //hover falha completamente
        _hover.failComm = true;
    }

}
