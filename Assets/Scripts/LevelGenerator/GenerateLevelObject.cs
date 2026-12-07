/* 27.08.2026 Janne Sauhke
Uses LevelGenerator script to make the level when starting a new scene
03.09.2026 Now also stores current level value that will be used to determine the amount of items when generating new level.
04.09.2026 Small changes to how this works
*/
using UnityEngine;

public class GenerateLevelObject : LevelGenerator
{
    public int currentLevel;
    public void MakeLevel()
    {
        Debug.Log("Current level is: " + currentLevel);
        SetupScene(currentLevel);
        //MazeGenerator.CreateMaze();
    }
    private void Awake()
    {
        Debug.Log(PlayerPrefs.GetInt("cLevel"));
        currentLevel = PlayerPrefs.GetInt("cLevel");
        if (currentLevel == 0 || currentLevel == 1)
        {
            Debug.Log("Generator Instance != null");
            PlayerPrefs.SetInt("cLevel", 1);
            currentLevel = PlayerPrefs.GetInt("cLevel");
            MakeLevel();
            //Invoke("MakeLevel", 0.01f);
            Invoke("CreateMaze", 0.02f);
            //CreateMaze();
        }
        else
        {
            Debug.Log("Generator else");
            //currentLevel = PlayerPrefs.GetInt("cLevel");
            MakeLevel();
        }
    }
}
