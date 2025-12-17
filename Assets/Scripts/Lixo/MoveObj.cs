using UnityEngine;

public class MoveObj : MonoBehaviour
{
    [SerializeField]
    private float speed;
    public float multiplier;

    private Rigidbody2D _rb;

    private float _amount = 0;

    [Header("Direction on Spawn Manager")]
    private string _direction;
    public SpawnManager _spawnManager;


    private void Awake() {
        _rb = GetComponent<Rigidbody2D>();
        _spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
    }

    void OnEnable()
    {
        _amount = Time.fixedDeltaTime * multiplier * speed;
        SetDirection();
    }

    void Start()
    {
    
    }

    private void SetDirection()
    {
        _direction = _spawnManager.direction;
        switch (_direction)
        {
            case "leftToRight":
                Right();
                break;
            case "rightToLeft":
                Left();
                break;
            case "topLeft":
                TopLeft_BottomRight();
                break;
            case "topRight":
                TopRight_BottomLeft();
                break;
            default:
                break;
        }
    }

    public void Left()
    {
        _rb.AddForce(Vector2.left * _amount);
    }
    public void Right()
    {
        _rb.AddForce(Vector2.right  * _amount);
    }
    public void TopLeft_BottomRight()
    {
        _rb.AddForce(new Vector2(1, -1) * _amount);
    }
    public void TopRight_BottomLeft()
    {
        _rb.AddForce(new Vector2(-1, -1) * _amount);
    }

    public void ResetForce()
    {
        _rb.linearVelocity = Vector2.zero;
        _rb.angularVelocity = 0;
    }

}
