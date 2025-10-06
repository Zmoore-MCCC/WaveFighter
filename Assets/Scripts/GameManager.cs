using UnityEngine;


//we will only have one instance of this class
//it will be a singleton which will allow it be accessed
//from all scripts in the project
//This script will keep track of the following:
//-time (paused, playing, time left for level)
//-score (player score, GUI score)
//-levels (what level we are on, if all enemies are gone)
public class GameManager : MonoBehaviour
{
    //make a static reference to the single instance of the GameManage
    public static GameManager instance { get; private set; }

    private void Awake()
    {
        //check if there is an instance of GameManger that has already been created
        if(instance != null && instance != this)
        {
            //destroy the old instance
            Destroy(this.gameObject);
        }
        else
        {
            //In all other cases make an instance of GameManager
            instance = this;
        }
    }

    private int score = 23;

    public int getScore()
    {
        return score;
    }
    public void setScore(int s)
    {
        score = s;
    }
}
