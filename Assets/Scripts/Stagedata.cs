using UnityEngine;

[CreateAssetMenu(fileName = "NewStage", menuName = "Supermarket Rush/Stage Data")]
public class StageData : ScriptableObject
{
    [Header("Stage Information")]
    public string stageName;

    [Header("Shopping List")]
    public string[] requiredItems;

    [Header("Game Settings")]
    public float timeLimit = 60f;
    public int startingLives = 3;

    [Header("Star Thresholds (Time Remaining)")]
    public float threeStarsTime = 40f;
    public float twoStarsTime = 20f;
    public float oneStarTime = 5f;
}
