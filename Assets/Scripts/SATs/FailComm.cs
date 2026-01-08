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
        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = false;
        }
        
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            _hover = player.GetComponent<HoverController>();
        }
    }

    public void ChangeX()
    {
        transform.localPosition = new Vector3(Random.Range(minX, maxX), transform.localPosition.y, transform.localPosition.z);
    }

    public IEnumerator Show()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = true;
            yield return new WaitForSeconds(_gameConfig.gpsShowTime);
            _spriteRenderer.enabled = false;
        }
    }

    public IEnumerator DelayHover()
    {
        if (_hover == null) yield break;
        
        yield return new WaitForSeconds(2f);
        _hover.failComm = true;
        yield return new WaitForSeconds(1f);
        _hover.failComm = false;
    }

    public IEnumerator FailHover()
    {
        if (_hover == null) yield break;
        
        yield return new WaitForSeconds(2f);
        _hover.failComm = true;
    }

}
