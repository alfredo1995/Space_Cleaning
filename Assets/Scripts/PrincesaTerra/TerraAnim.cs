using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerraAnim : MonoBehaviour
{
    private Animator _animator;

    private void Awake() {
        _animator = GetComponent<Animator>();
    }

    public void ChangeFrame(int frame)
    {
        _animator.SetInteger("Frame", frame);
    }

    public void ChangeFrame(int frame, float seconds)
    {
        _animator.SetInteger("Frame", frame);
        StartCoroutine(Wait(seconds));
    }

    public void ChangeFrame()
    {
        _animator.SetInteger("Frame", 0);
    }

    IEnumerator Wait(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        ChangeFrame();
    }
}
