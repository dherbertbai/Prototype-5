using UnityEngine;
using UnityEngine.InputSystem;

public class FakeScript : MonoBehaviour
{
    public GameScript game;
    public GameObject player;
    public InputActionReference action;
    

    public Rigidbody2D rb;

    public int randX;
    public int randY;

    public bool canUp;
    public bool canDown;
    public bool canLeft;
    public bool canRight;
    
    public float Speed;

    public float time;
    public float count;

    public int type;
    public int ver;

    public SpriteScript sprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        game = GameObject.Find("Game Manager").GetComponent<GameScript>();
        sprite = GetComponent<SpriteScript>();
        sprite.type = type;
        
        time = 0;
        randX = Random.Range(0,6);
        randY = Random.Range(0,6);
        count = Random.Range(1,3);

        if (game.level == 1)
        {
            type = Random.Range(1,4);
        }
        else if (game.level >= 2)
        {
            type = Random.Range(1,5);
        }
        
        canUp = true;
        canDown = true;
        canLeft = true;
        canRight = true;
    }

    // Update is called once per frame
    void Update()
    {
        game = GameObject.Find("Game Manager").GetComponent<GameScript>();
        player = GameObject.FindGameObjectWithTag("Player");
        
        time += Time.deltaTime;

        if (game.level <= 0)
        {
            ver = 1;
        }
        else if (type == 1)
        {
            ver = 1;
                
        }
        else if (type == 2)
        {
            ver = 2;
                
        }
        else if (type == 3)
        {
            ver = 3;
                
        }
        else if (type == 4)
        {
            ver = Random.Range(1,4);
        }

        if (time > count)
        {
            if (ver == 1)
            {
                randX = Random.Range(0,6);
                randY = Random.Range(0,6);
                count = Random.Range(1.5f,3);
            }
            else if (ver == 2)
            {
                randX = Random.Range(0,5);
                randY = Random.Range(0,5);
                count = Random.Range(0.2f,1);
            }
            else if (ver == 3)
            {
                randX = Random.Range(0,6);
                randY = Random.Range(0,6);
                count = Random.Range(3,4);
            }
            
            time = 0;
        }
        Vector2 vel = Vector2.zero;
        
        if (randX == 0)
        {
            if (canRight)
            {
                vel.x = Speed;
            }
            else
            {
                randX = Random.Range(0,6);
            }
        }
        else if (randX == 1)
        {
            if (canLeft)
            {
                vel.x = -Speed;
            }
            else
            {
                randX = Random.Range(0,6);
            }
        }

        if (randY == 0)
        {
            if (canUp)
            {
                vel.y = Speed;
            }
            else
            {
                randY = Random.Range(0,6);
            }
        }
        else if (randY == 1)
        {
            if (canDown)
            {
                vel.y = -Speed;
            }
            else
            {
                randY = Random.Range(0,6);
            }
        }
        rb.linearVelocity = vel.normalized*Speed;

        if (transform.position.x >= 7.5f)
        {
            canRight = false;
        }
        else
        {
            canRight = true;
        }
        if (transform.position.x <= -7.5f)
        {
            canLeft = false;
        }
        else
        {
            canLeft = true;
        }

        if (transform.position.y >= 4.5f)
        {
            canUp = false;
        }
        else
        {
            canUp = true;
        }

        if (transform.position.y <= -4.5f)
        {
            canDown = false;
        }
        else
        {
            canDown = true;
        }

        if (game.phase == GamePhase.ending)
        {
            Destroy(gameObject);
        }

        if (player == null && game.phase == GamePhase.started)
        {
            Destroy(gameObject);
        }
    }
    private void OnEnable()
    {
        action.action.started += Guess;
    }
    private void OnDisable()
    {
        action.action.started -= Guess;
    }

    private void Guess(InputAction.CallbackContext obj)
    {
        Destroy(gameObject);
    }
    
}
