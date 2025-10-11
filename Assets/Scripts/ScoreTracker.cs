using UnityEngine;

public class ScoreTracker : StatTracker
{
    protected override int GetTargetValue()
    {
        return ScoreManager.instance.score;
    }
}
