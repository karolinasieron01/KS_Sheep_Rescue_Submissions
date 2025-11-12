using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance; // Saves a reference of the script itself, which can be called from any other script.

    [HideInInspector]
    public int sheepSaved; // Amount of sheep that were saved by giving them hay.

    [HideInInspector]
    public int sheepDropped; // The number of sheep that fell down

    public int sheepDroppedBeforeGameOver; // Amount of sheep that can be dropped before the game is over.
    public SheepSpawner sheepSpawner; // Reference to a Sheep Spawner component.


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this; //This caches the current script so it can be accessed from other scripts.
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Title");
        }
    }

    public void SavedSheep()
    {
        sheepSaved++; //This increments sheepSaved to keep score every time a sheep gets saved.
        UIManager.Instance.UpdateSheepSaved(); //This updates the text that shows the amount of sheep saved.
    }

    private void GameOver() //This method will get called when too many sheep has fallen off the edge
    {
        sheepSpawner.canSpawn = false; // Stop the sheep spawner spawning.
        sheepSpawner.DestroyAllSheep(); // Destroy all sheep that are still running around.
        UIManager.Instance.ShowGameOverWindow(); //The game over window gets shown once the game is over with this method call. That should do it! Save this script and return to the editor.
    }

    public void DroppedSheep()
    {
        sheepDropped++; // Increment sheepDropped.
        UIManager.Instance.UpdateSheepDropped(); //This calls the UI Manager to update the dropped sheep text.



        if (sheepDropped == sheepDroppedBeforeGameOver) // If the amount of dropped sheep equals the amount that are allowed to be dropped before it's game over, call GameOver.
        {
            GameOver();
        }
    }
}
