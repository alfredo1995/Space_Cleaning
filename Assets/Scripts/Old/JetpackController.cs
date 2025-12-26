using UnityEngine;
using TMPro;

public class JetpackController : MonoBehaviour
{
    [SerializeField] private float _upForce = 20f; // Força base
    [SerializeField] private TextMeshProUGUI _garbageCountText;

    private int _garbageCount = 0;
    private Rigidbody2D _rigidbody2D;
    private bool _isGoingUp = false;

    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Atualiza o texto na UI
        if (_garbageCountText != null)
            _garbageCountText.text = "Lixo Coletado: " + _garbageCount.ToString();

        // Lógica de gravidade baseada na contagem (opcional, já que a massa aumenta)
        float gravityScale = 1f + Mathf.Floor(_garbageCount / 10f) * 0.25f;
        _rigidbody2D.gravityScale = Mathf.Clamp(gravityScale, 1, 2);
    }

    private void FixedUpdate()
    {
        // Aplicamos a força no FixedUpdate para física estável
        // Verificamos o clique do mouse OU a variável booleana (para botões UI)
        if (Input.GetKey(KeyCode.Mouse0) || _isGoingUp)
        {
            // A MÁGICA: Multiplicamos a força pela massa. 
            // Assim, quanto mais pesado o lixo te deixa, mais o motor empurra.
            float compensatoryForce = _upForce * _rigidbody2D.mass;

            _rigidbody2D.AddForce(Vector2.up * compensatoryForce, ForceMode2D.Force);
        }
    }

    // Funções para botões de UI (Mobile ou cliques em botões)
    public void GoingUp() { _isGoingUp = true; }
    public void NotGoingUp() { _isGoingUp = false; }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Garbage"))
        {
            _garbageCount++;
            // A massa aumenta no script TrashConfig.cs que você já tem, 
            // então o dynamicForce acima cuidará do peso automaticamente.
        }
    }
}