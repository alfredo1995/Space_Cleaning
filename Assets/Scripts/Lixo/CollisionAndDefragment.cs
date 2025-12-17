using UnityEngine;

public class CollisionAndDefragment : MonoBehaviour
{
    private GetSpawnMode _spawn;
    private Rigidbody2D _rb;
    private SpawnManager _spawnManager;
    private GameObject _player;
    private TerraAnim _terraAnim;
    private LifeUI _life;


    private void Awake() {
        _spawn = GetComponent<GetSpawnMode>();
        _rb = GetComponent<Rigidbody2D>();
        _spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        _player = GameObject.Find("Player");
        _terraAnim = _player.GetComponent<TerraAnim>();
        _life = GameObject.Find("UI").GetComponent<LifeUI>();
    }

    private void OnCollisionEnter2D(Collision2D other) {
        CheckMass(other.gameObject);
        // Damage(other.gameObject);

    }

    private void GarbageCollision(GameObject obj)
    {
        //with debug
        Debug.Log("Collision with " + gameObject.name + " " + obj.name);
        _spawn.CheckSpawnMode();
    }

    private void GarbageCollision()
    {
        //witout debug
        _spawn.CheckSpawnMode();
    }

    private void CheckMass(GameObject obj)
    {
        if(_rb.mass > 0.1f && obj.GetComponent<Rigidbody2D>().mass > 0.1f && obj.tag == "Garbage") 
        {
            CreateSmallDebris();
            GarbageCollision();
        }
    }

    private int AmountDebris()
    {
        float calc = _rb.mass/0.1f; 
        return (int) calc;
    }


    private void CreateSmallDebris()
    {
        for (int i = 0; i < AmountDebris(); i++)
        {
            _spawnManager.InstantiateDebris(transform, Random.Range(0,3));
        }
    }

    // private void Damage(GameObject obj)
    // {
    //     if(obj == _player)
    //     {
    //         _life.LoseLife(_rb.mass);
    //         _terraAnim.ChangeFrame(2, 0.2f);
    //     }
    // }
}
