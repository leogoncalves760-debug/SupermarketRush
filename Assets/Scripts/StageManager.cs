
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageManager : MonoBehaviour
{
    [Header("Stage Configuration")]
    [SerializeField] private StageData[] stages;
    [SerializeField] private int currentStageIndex = 0;

    [Header("Scene Progression")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("References")]
    [SerializeField] private HUDController hud;
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource timerSource;
    [SerializeField] private float warningTime = 10f;
    [SerializeField] private AudioClip timerClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip threeStarsClip;
    [SerializeField] private AudioClip loseClip;
    [SerializeField] private AudioClip grabClip;
    [SerializeField] private AudioClip errorClip;
    
    private bool timerSoundStarted;
    

    private float timeRemaining;
    private int lives;
    private int stars;
    private bool stageFinished;

    private HashSet<string> collectedItems = new HashSet<string>();
    private CollectibleItem[] allProducts;

    public StageData CurrentStage => stages[currentStageIndex];

    private void Start()
    {
        allProducts = FindObjectsByType<CollectibleItem>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        LoadStage();
    }

    private void Update()
    {
        if (stageFinished)
            return;

        timeRemaining -= Time.deltaTime;
        timeRemaining = Mathf.Max(0, timeRemaining);
        
        if (!timerSoundStarted && timeRemaining <= warningTime && timeRemaining > 0f)
        {
            timerSoundStarted = true;
            timerSource.clip = timerClip;
            timerSource.Play();
        }

        UpdateStars();
        hud.UpdateTimer(timeRemaining);

        if (timeRemaining <= 0)
        {
            FinishStage(false);
        }
    }

    public void LoadStage()
    {
        if (stages == null || stages.Length == 0 ||
            currentStageIndex < 0 ||
            currentStageIndex >= stages.Length)
        {
            Debug.LogError("Invalid stage configuration!");
            return;
        }

        StageData stage = CurrentStage;

        stageFinished = false;
        timeRemaining = stage.timeLimit;
        lives = stage.startingLives;
        collectedItems.Clear();

        foreach (CollectibleItem product in allProducts)
        {
            if (product != null)
                product.gameObject.SetActive(true);
        }

        hud.HideResult();
        hud.CreateChecklist(stage.requiredItems);
        hud.UpdateLives(lives, stage.startingLives);
        hud.UpdateTimer(timeRemaining);

        UpdateStars();

        Debug.Log("Loaded: " + stage.stageName);
    }

    public void TryCollectItem(CollectibleItem item)
    {
        if (stageFinished || item == null)
            return;

        string itemName = item.itemName;

        bool isRequired = System.Array.Exists(
            CurrentStage.requiredItems,
            requiredItem => requiredItem == itemName
        );

        if (isRequired && !collectedItems.Contains(itemName))
        {
            audioSource.PlayOneShot(grabClip);
            collectedItems.Add(itemName);

            hud.CheckItem(itemName);
            item.gameObject.SetActive(false);

            if (collectedItems.Count == CurrentStage.requiredItems.Length)
            {
                FinishStage(true);
            }
        }
        else if (!isRequired)
        {
            audioSource.PlayOneShot(errorClip);
            lives = Mathf.Max(0, lives - 1);
            hud.UpdateLives(lives, CurrentStage.startingLives);

            if (lives <= 0)
            {
                FinishStage(false);
            }
        }
    }

    private void UpdateStars()
    {
        StageData stage = CurrentStage;

        if (timeRemaining >= stage.threeStarsTime)
            stars = 3;
        else if (timeRemaining >= stage.twoStarsTime)
            stars = 2;
        else if (timeRemaining >= stage.oneStarTime)
            stars = 1;
        else
            stars = 0;

        hud.UpdateStars(stars);
    }

    private void FinishStage(bool success)
    {
        if (stageFinished)
            return;

        stageFinished = true;

        if (success)
        {
            bool isLastStage = string.IsNullOrEmpty(nextSceneName);
            audioSource.PlayOneShot(stars == 3 ? threeStarsClip : winClip);
            

            hud.ShowResult(
                "Congratulations!",
                stars,
                isLastStage ? "Finish" : "Next Level",
                isLastStage ? FinishGame : NextStage,
                stars < 3,
                RetryStage
            );
        }
        else
        {
            audioSource.PlayOneShot(loseClip);
            hud.ShowResult(
                "Oh no! Try again!",
                stars,
                "Retry",
                RetryStage,
                false,
                null
            );
        }
    }

    private void NextStage()
    {
        if (string.IsNullOrEmpty(nextSceneName))
            return;

        SceneManager.LoadScene(nextSceneName);
    }

    private void RetryStage()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
    private void FinishGame()
    {
        Debug.Log("Supermarket Rush completed!");
        SceneManager.LoadScene(mainMenuSceneName);
    }
}




