using UnityEngine;

public class Npc : MonoBehaviour
{
   public int level = 1;
  public int health = 100;
  public float speed =  1.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {health = health + level;
      
        print(health);


    }

    // Update is called once per frame
    void Update()
    {
    //Creating a Vector3-type variable and save the NPC position in it
        Vector3 newPosition = transform.position;
 
        //Changing the position of the NPC on the Z axis according to the speed of the NPC and the time between frames
        newPosition.z += speed * Time.deltaTime;
 
        //Changing the NPC position to the new value calculated above
        transform.position = newPosition;


    }
}
