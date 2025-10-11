using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TMP_Text ScoreTextbox;
    int score = 0;

    public static ScoreManager instance;


    private void Awake()
    {
        if(instance != null)
        {
            Debug.LogError("Multiple ScoreManagers exist!!!");
        }
        instance = this;
    }

    void Update()
    {
        ScoreTextbox.text = $"Score: {score}";
    }

    public void AddScore(int score)
    {
        this.score += score;
    }
}
