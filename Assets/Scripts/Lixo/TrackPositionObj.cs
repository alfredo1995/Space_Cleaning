using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackPositionObj : MonoBehaviour
{
    private ScreenBounds screen;
    private GetSpawnMode spawn;
    private float limit_Y;
    private float limit_X;

    private void Awake() {
        screen = GameObject.Find("SpawnManager").GetComponent<ScreenBounds>();
        spawn = GetComponent<GetSpawnMode>();
        limit_X = screen.limit_X;
        limit_Y = screen.limit_Y;
    }

    private void FixedUpdate() {
        TrackPosition();
    }

    private void TrackPosition()
    {
        limit_X = screen.limit_X;
        limit_Y = screen.limit_Y;
        //Track transform.localPosition
        TrackHorizontal();
        TrackVertical();
    }

    private void TrackHorizontal()
    {
        float position = transform.localPosition.x; 
        if(position <= -limit_X || position >= limit_X)
        {
            //Debug.Log("Out of Bounds! X");
            spawn.CheckSpawnMode();
        }
    }
    private void TrackVertical()
    {
        float position = transform.localPosition.y; 
        if(position <= -limit_Y || position >= limit_Y)
        {
            //Debug.Log("Out of Bounds! Y");
            spawn.CheckSpawnMode();
        }
    }



}
