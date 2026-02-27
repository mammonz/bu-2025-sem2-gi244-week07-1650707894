using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10f;
    private PlayerController script;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         script = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (script.isGameOver == false)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed);
        }

      //if (playerControllerScript.isGameOver)
      //{
      //    speed = 0;
      //}
    }
}
