using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TMP_Text ScoreTextbox;
    public int score {get; private set;}

    public static ScoreManager instance;


    private void Awake()
    {
        if(instance != null)
        {
            Debug.LogError("Multiple ScoreManagers exist!!!");
        }
        instance = this;
    }
    public void AddScore(int score)
    {
        this.score += score;
    }
}
