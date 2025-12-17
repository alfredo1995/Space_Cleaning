using UnityEngine;

public class RotateObj : MonoBehaviour
{
    public float multiplier;
    
    private float _speed;

    private float _amount;

    private Rigidbody2D _rb;

    private TrashConfig _trashConfig;

    private void Awake() {
        _rb = GetComponent<Rigidbody2D>();
        _trashConfig = GetComponent<TrashConfig>();
    }

    private void Start() {

        Rotate();
    }

    public void Rotate() 
    {
        _speed = _trashConfig.GetSpeedRotation();
        _amount = Time.fixedDeltaTime * multiplier * _speed;
        float number = Random.Range(1, 3);
        //Debug.Log(number);
        if (number == 1)
        {
            Rotate_Clockwise();
        }
        else if (number == 2)
        {
            Rotate_CounterClockwise();
        }
    }

    private void Rotate_Clockwise() 
    {
        _rb.AddForceAtPosition(Vector2.left * _amount, transform.up * 0);
    }

    private void Rotate_CounterClockwise() 
    {
        _rb.AddForceAtPosition(-Vector2.left * _amount, transform.up * 0);
    }

}
