
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class HUDController : MonoBehaviour
{
    // HUD elements
    private Label heartsLabel;
    private Label timerLabel;
    private Label starsLabel;
    private VisualElement checklistItems;

    private readonly Dictionary<string, Label> itemLabels =
        new Dictionary<string, Label>();

    // Result screen
    private VisualElement resultOverlay;
    private Label resultTitle;
    private Label resultStars;

    private Button resultButton;
    private Button retryButton;

    // Button actions
    private Action resultButtonAction;
    private Action retryButtonAction;

    private void Awake()
    {
        VisualElement root =
            GetComponent<UIDocument>().rootVisualElement;

        // Find gameplay HUD elements
        heartsLabel = root.Q<Label>("HeartsLabel");
        timerLabel = root.Q<Label>("TimerLabel");
        starsLabel = root.Q<Label>("StarsVisualLabel");
        checklistItems = root.Q<VisualElement>("ChecklistItems");

        // Find result screen elements
        resultOverlay = root.Q<VisualElement>("ResultOverlay");
        resultTitle = root.Q<Label>("ResultTitle");
        resultStars = root.Q<Label>("ResultStars");

        resultButton = root.Q<Button>("ResultButton");
        retryButton = root.Q<Button>("RetryButton");

        // Connect buttons
        resultButton.clicked += OnResultButtonClicked;
        retryButton.clicked += OnRetryButtonClicked;

        // Hide result screen when the game starts
        HideResult();

        // Esc pause menu (lives in this HUD's UXML)
        if (!GetComponent<PauseMenu>()) gameObject.AddComponent<PauseMenu>();
    }

    // Create the shopping list for the current stage
    public void CreateChecklist(string[] items)
    {
        checklistItems.Clear();
        itemLabels.Clear();

        foreach (string item in items)
        {
            Label label = new Label("☐ " + item);

            label.AddToClassList("shopping-item");

            checklistItems.Add(label);
            itemLabels.Add(item, label);
        }
    }

    // Check off a collected product
    public void CheckItem(string itemName)
    {
        if (itemLabels.TryGetValue(itemName, out Label label))
        {
            label.text = "☑ " + itemName;

            label.AddToClassList(
                "shopping-item-collected"
            );
        }
    }

    // Display remaining hearts
    public void UpdateLives(int lives, int maxLives)
    {
        string result = "";

        for (int i = 0; i < maxLives; i++)
        {
            result += i < lives ? "♥ " : "♡ ";
        }

        heartsLabel.text = result.TrimEnd();
    }

    // Display remaining time
    public void UpdateTimer(float remainingTime)
    {
        timerLabel.text =
            "Time: " + Mathf.CeilToInt(remainingTime);
    }

    // Display remaining stars
    public void UpdateStars(int stars)
    {
        string result = "";

        for (int i = 0; i < 3; i++)
        {
            result += i < stars ? "★ " : "☆ ";
        }

        starsLabel.text = result.TrimEnd();
    }

    // Show the stage result screen
    public void ShowResult(
        string title,
        int stars,
        string buttonText,
        Action buttonAction,
        bool showRetry,
        Action retryAction)
    {
        resultTitle.text = title;

        resultStars.text =
            new string('★', stars) +
            new string('☆', 3 - stars);

        // Main button: Next Level, Finish or Retry
        resultButton.text = buttonText;
        resultButtonAction = buttonAction;

        // Optional second button: Try Again
        retryButton.style.display =
            showRetry ? DisplayStyle.Flex : DisplayStyle.None;

        retryButtonAction = retryAction;

        // Display the overlay
        resultOverlay.style.display = DisplayStyle.Flex;
    }

    // Hide the result screen during gameplay
    public void HideResult()
    {
        resultOverlay.style.display = DisplayStyle.None;
        retryButton.style.display = DisplayStyle.None;

        resultButtonAction = null;
        retryButtonAction = null;
    }

    private void OnResultButtonClicked()
    {
        resultButtonAction?.Invoke();
    }

    private void OnRetryButtonClicked()
    {
        retryButtonAction?.Invoke();
    }

    private void OnDestroy()
    {
        if (resultButton != null)
            resultButton.clicked -= OnResultButtonClicked;

        if (retryButton != null)
            retryButton.clicked -= OnRetryButtonClicked;
    }
}

