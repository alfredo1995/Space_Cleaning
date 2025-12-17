using UnityEngine;

public class TrashConfig : MonoBehaviour
{
    private float speedRotation;
    private Rigidbody2D _rb;
    private Rigidbody2D _rbPlayer;
    private WeightCounter _weightCounter;

    private void Awake() {
        _rb = GetComponent<Rigidbody2D>();
        speedRotation = CalculateRotationSpeed();
        _weightCounter = GameObject.Find("UI").GetComponentInChildren<WeightCounter>();
        _rbPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>();
    }

    public float GetSpeedRotation()
    {
        return speedRotation;
    }

    private float CalculateRotationSpeed()
    {
        if(_rb.mass >= 0.1 && _rb.mass <= 0.4)
        {
            return Mathf.Round(Random.Range(0.5f, 1.01f) * 10f)/10f;
        }

        if(_rb.mass >= 0.5 && _rb.mass <= 1)
        {
            return Mathf.Round(Random.Range(0.2f, 0.55f) * 10f)/10f;
        }

        return 0;
    }

    public void UpdateMass()
    {
        _weightCounter.weight += _rb.mass;
        _weightCounter.accumulatedWeight += _rb.mass;
        _rbPlayer.mass += _rb.mass;
        _weightCounter.AddWeight(_rb.mass);
    }
}
