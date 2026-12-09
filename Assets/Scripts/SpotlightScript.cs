using UnityEngine;
using UnityEngine.InputSystem;

public class SpotlightScript : MonoBehaviour
{
    public InputActionReference action;
    public bool correct;
    //public GameScript game;
    public SpriteRenderer sprite;
    public bool win;
    public GameScript game;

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
        game = GameObject.Find("Game Manager").GetComponent<GameScript>();
        if (game.phase == GamePhase.started)
        {
            if (correct)
            {
                Debug.Log("Win!");
                sprite.color = Color.green;
                win = true;
            }
            else
            {
                Debug.Log("Lose!");
                sprite.color = Color.red;
                win = false;
            }
            GameScript.instance.OnPlayerGuessed(this, win);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            correct = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            correct = false;
        }
    }
}
