using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    // HAVE A GLOBAL VARIABLE WHICH IS EITHER 1 OR 2 (SET BY DIFFERENT BUTTONS)
    // 1 = OBSERVER
    // 2 = PARTICIPANT
    // THE ACCORDINGLY MAKE SOME CHANGES USING A PUBLIC FUNCTION WHICH WE CAN CALL AFTER SCENE LOAD
    // OR DO WE HAVE A DIFF SCRIPT IN THAT SCENE THAT WILL DO THE CHANGES ACCORDING TO THE GLOBAL VAR AT START OF SCENE?
    // OH THIS SCRIPT CAN BE THE ONE WHERE WE DO THE CHANGES
    // IN THE MENU SCENE WE CAN HAVE A SCRIPT WHICH CHANGES THE GLOBAL VARIABLE OF THIS SCRIPT (WHICH IS IN THE GAME SCENE) - OR WE CAN DIRECTLY DO IT FROM A BUTTON PRESS IF POSSIBLE


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
