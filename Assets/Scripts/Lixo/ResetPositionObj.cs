using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetPositionObj : MonoBehaviour
{
    private MoveObj move;
    private RotateObj rotation;
    private Transform spawnRight;
    private Transform spawnLeft;
    private Transform spawnTopRight;
    private Transform spawnTopLeft;
    private SpawnPoints position;

    private void Awake() {
        SetupSpawnPoints();
        move = GetComponent<MoveObj>();
        rotation = GetComponent<RotateObj>();
    }

    private void SetupSpawnPoints()
    {
        position = GameObject.Find("SpawnManager").GetComponent<SpawnPoints>();
        spawnLeft = position.spawnLeft;
        spawnRight = position.spawnRight;
        spawnTopLeft = position.spawnTopLeft;
        spawnTopRight = position.spawnTopRight;
    }

    private void SetupObject()
    {
        move.ResetForce();
        rotation.Rotate();
    }

    private float GetRandomValue()
    {
        return Mathf.Round(Random.Range(0f, 100.1f) * 1f)/1f;
    }

    public void SelectSpawnPointAndPosition()
    {
        switch (GetRandomValue())
        {
            case float n when n <= 80:
                //SpawnRight
                transform.position = spawnRight.position;
                SetupObject();
                move.Left();
                break;

            case float n when n >= 81 && n <= 90:
                //SpawnLeft
                transform.position = spawnLeft.position;
                SetupObject();
                move.Right();
                break;

            case float n when n >= 91 && n <= 95:
                //SpawnTopLeft
                transform.position = spawnTopLeft.position;
                SetupObject();
                move.TopLeft_BottomRight();
                break;

            case float n when n >= 96:
                //SpawnTopRight
                transform.position = spawnTopRight.position;
                SetupObject();
                move.TopRight_BottomLeft();
                break;

            default:
                break;
        }
    }


}
