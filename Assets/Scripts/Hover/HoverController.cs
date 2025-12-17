using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HoverController : MonoBehaviour
{
    [SerializeField]
    private GameConfigSO _config;
    public float multiplier;

    [SerializeField]
    public bool failComm;
    private float objectHeight;

    [SerializeField]
    private float clampOffset = 2f;
    Vector3 screenBounds;

    [SerializeField]
    Camera _currentCamera;


    private void Awake() 
    {
        objectHeight = transform.GetComponent<SpriteRenderer>().bounds.size.y / 2;
        screenBounds = _currentCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, _currentCamera.transform.position.z));
    }

    private void HandleClampPosition()
    {
        if (_currentCamera == null || objectHeight == 0)
        {
            //Retorna se não atribiu a camera ou não conseguiu calcular o tamanho do objeto
            return;
        }

        Vector3 newPos = transform.position;

        newPos.y = Mathf.Clamp(newPos.y, -screenBounds.y + objectHeight + clampOffset, screenBounds.y - objectHeight);

        this.transform.position = newPos;
    }

    //private void FixedUpdate()
    //{
    //    if (!failComm)
    //    {
    //        HoverUp();
    //    }
    //}
}
