using UnityEngine;

public class SpriteScript : MonoBehaviour
{
    
    public SpriteRenderer sprite;
    public int spriteColor;
    public FakeScript fakeScript;
    public int type;
    public GameScript game;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        game = GameObject.Find("Game Manager").GetComponent<GameScript>();
        if(game.level <= 1)
        {
            spriteColor = Random.Range (0, 4);
        }
        else if(game.level == 2)
        {
            if (fakeScript == null)
            {
                spriteColor = Random.Range (0, 4);
            }
            else
            {
                spriteColor = type - 1;
            }
        }
        else if (game.level == 3)
        {
            spriteColor = 5;
        }
        else if (game.level == 4)
        {
            spriteColor = 4;
        }

        if (spriteColor == 0)
        {
            sprite.color = Color.red;
        }
        else if (spriteColor == 1)
        {
            sprite.color = Color.green;
        }
        else if (spriteColor == 2)
        {
            sprite.color = Color.blue;
        }
        else if (spriteColor == 3)
        {
            sprite.color = Color.purple;
        }
        else if (spriteColor == 4)
        {
            sprite.color = Color.white;
        }
        else
        {
            sprite.color = Random.ColorHSV(0, 1, 0.1f, 1,0.8f,1);
        }
    }
}
