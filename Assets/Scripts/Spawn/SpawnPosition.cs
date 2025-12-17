using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPosition : MonoBehaviour
{
    [Header("Time to New Position")]
    public float timeToNewPos = 1;

    [Header("Vertical Right Limit")]
    public float RightY_Max;
    public float RightY_Min;

    [Header("Vertical Left Limit")]
    public float LeftY_Max;
    public float LeftY_Min;

    [Header("Horizontal Left Limit")]
    public float LeftX_Max;
    public float LeftX_Min;

    [Header("Horizontal Right Limit")]
    public float RightX_Max;
    public float RightX_Min;
    private float _time = 0;

    private Transform spawnRight;
    private Transform spawnLeft;
    private Transform spawnTopLeft;
    private Transform spawnTopRight;
    private SpawnPoints position;

    private void GetReferenceTransforms()
    {
        position = GetComponent<SpawnPoints>();
        spawnRight = position.spawnRight;
        spawnLeft = position.spawnLeft;
        spawnTopRight = position.spawnTopRight;
        spawnTopLeft = position.spawnTopLeft;
    }

    private void Awake() {
        GetReferenceTransforms();
        SetPosition();
    }

    private float GetRandomValue(float min, float max)
    {
        return Mathf.Round(Random.Range(min, max) * 1f)/1f;
    }
    private void SetPosition()
    {
        spawnRight.localPosition = new Vector2(spawnRight.localPosition.x, GetRandomValue(RightY_Min, RightY_Max));
        spawnLeft.localPosition = new Vector2(spawnLeft.localPosition.x, GetRandomValue(LeftY_Min, LeftY_Max));
        spawnTopLeft.localPosition = new Vector2(GetRandomValue(LeftX_Min, LeftX_Max), spawnTopLeft.localPosition.y);
        spawnTopRight.localPosition = new Vector2(GetRandomValue(RightX_Min, RightX_Max), spawnTopRight.localPosition.y);
    }

    private void ChangePosition()
    {
        _time += Time.fixedDeltaTime;
        if(_time >= timeToNewPos)
        {
            SetPosition();
            _time = 0;
        }
    }

    private void FixedUpdate() {
        ChangePosition();
    }

}
