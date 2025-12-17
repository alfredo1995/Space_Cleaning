using UnityEngine;
using TMPro;

public class JetpackController : MonoBehaviour
{
    [SerializeField]private float _upForce;
    [SerializeField]private TextMeshProUGUI _garbageCountText;
    private int _garbageCount = 0;
    private Rigidbody2D _rigidbody2D;
    private bool _isTouching;
    private bool _isGoingUp = false;
    // Start is called before the first frame update
    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // if(Input.GetKey(KeyCode.Mouse0)){
        //     _rigidbody2D.AddForce(Vector2.up * _upForce);
        // }
        // #if UNITY_EDITOR
        //     if (Input.GetKey(KeyCode.Mouse0))
        //     {
        //         _rigidbody2D.AddForce(Vector2.up * _upForce);
        //     }
        // #endif
        if(_isGoingUp){
            _rigidbody2D.AddForce(Vector2.up * _upForce);
        }

        _garbageCountText.text = "Lixo Coletado: " + _garbageCount.ToString();

        float gravityScale = 1f + Mathf.Floor(_garbageCount / 10f) * 0.25f;
        
        _rigidbody2D.gravityScale = Mathf.Clamp(gravityScale, 1, 2);
    }

    private void FixedUpdate() {
        if(Input.GetKey(KeyCode.Mouse0)){
            _rigidbody2D.AddForce(Vector2.up * _upForce);
        }
    }

    public void GoingUp(){
        _isGoingUp = true;
    }

    public void NotGoingUp(){
        _isGoingUp = false;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Garbage"){
            _garbageCount++;
            //Destroy(other.gameObject);
        }
    }
}
