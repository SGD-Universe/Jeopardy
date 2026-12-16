using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Globalization;

public class GamePanel : MonoBehaviour
{
    public enum PanelType
    {
        Category,
        Question
    }

    [Header("Game Manager Component")]
    [SerializeField] private GameManager gameManager; // This will get the game mode set by the script

    [Header("Panel Object Groups")]
    [SerializeField] private GameObject questionEditorGroup; // The GameObject that groups all objects related to the Create and Edit Quiz mode
    [SerializeField] private GameObject inGameGroup; // The GameObject that groups all objects related to the in-game mode
    [SerializeField] private GameObject panelContentsGroup; // The GameObject that contains all contents of a panel (except the background).

    // By getting the group GameObject, enabling/disabling it will cause it and its children to be enabled/disabled

    [Header("Screens")]
    [SerializeField] private QuestionPanelScreen questionScreen;

    [Header("Panel Buttons")]
    [SerializeField] private Button editCategoryButton;
    [SerializeField] private Button editQuestionButton;
    [SerializeField] private Button inGameButton; // The button used for showing the point value and question during a game

    [Header("Panel Text")]
    [SerializeField] private TextMeshProUGUI pointValueText;
    [SerializeField] private TextMeshProUGUI categoryNameText;

    [Header("Panel Input Fields")]
    private int nothing; // What purpose does this serve?
    
    [Header("Panel Properties")]
    // GP2: [SerializeField] private GameManager.QuizPlayMode quizPlayMode;
    public PanelType panelType;
    public int panelPointValue = 200;

    [Header("Panel Toggles")]
    public bool isDailyDouble;

    [Header("Panel States")]
    public bool isClosed; // This state should only be used when the quiz play mode is set to Quiz

    [Header("Panel Save Data")]
    public int panelGroup; // Determines whether it is a category or question, only here to prevent moving the 'panelType' variable around
    public int panelNum; // Determines the order in which it belongs in the panels system, which allows the system to know what data to put where
    public string panelText_Primary;
    public string panelText_Secondary; // Only for question panels

    public GameObject SaveSystem; // Should be set to whatever object the 'SaveQuiz' script is attached to
    public GameObject LoadSystem; // Should be set to whatever object the 'LoadQuiz' script is attached to

    /// <summary>
    /// Injects scene-object references that cannot live on a prefab
    /// <br> Must be called while the instance is still disabled (before OnEnable fires) </br>
    /// </summary>
    public void Initialize(GameManager manager, QuestionPanelScreen qScreen, GameObject saveSystem, GameObject loadSystem)
    {
        gameManager = manager;
        questionScreen = qScreen;
        SaveSystem = saveSystem;
        LoadSystem = loadSystem;
    }

    /// <summary>
    /// Re-reads quiz data from the LoadQuiz component and updates the panel text
    /// <br> Call this after quiz data has been loaded to populate category names, </br>
    /// <br> questions, and answers on panels that were already created </br>
    /// </summary>
    public void RefreshFromLoadData()
    {
        if (LoadSystem == null)
        {
            Debug.LogWarning("RefreshFromLoadData: LoadSystem is null on panel " + gameObject.name);
            return;
        }

        LoadQuiz loadQuiz = LoadSystem.GetComponent<LoadQuiz>();
        RefreshFromLoadData(loadQuiz);
    }

    /* Overload that accepts a pre-resolved LoadQuiz reference, avoiding the
    need for each panel to look it up through its own LoadSystem field */
    public void RefreshFromLoadData(LoadQuiz loadQuiz)
    {
        if (loadQuiz == null || !loadQuiz.quizLoaded) return;

        if (panelGroup == 0)
        {
            panelText_Primary = loadQuiz.LoadData.Category[panelNum];
        }
        else
        {
            panelText_Primary = loadQuiz.LoadData.Question[panelNum];
            panelText_Secondary = loadQuiz.LoadData.Answer[panelNum];
        }

        /* Ensure the panel visual mode is set up (Quiz vs Editor) so that
        the correct UI elements are visible. This is needed because
        OnEnable may not have configured the mode successfully */
        if (gameManager != null)
        {
            switch (gameManager.quizPlayMode)
            {
                case GameManager.QuizPlayMode.Quiz:
                    SetPanelContentsToQuiz();
                    break;
                case GameManager.QuizPlayMode.Editor:
                    SetPanelContentsToEditor();
                    break;
            }
        }

        // Update the visible UI text
        if (panelType == PanelType.Category && categoryNameText != null)
        {
            categoryNameText.text = panelText_Primary;
        }
    }

    void OnEnable()
    {
        /* Have code set for the following combinations:
        Quiz, category
        Quiz, question
        Editor, category
        Editor, question

        Loads panel data if there is panel data to be loaded.
        Shouldn't matter whether it's in the quiz editor or elsewhere,
        just use the  variables to access relevant data */
        if (LoadSystem != null && LoadSystem.GetComponent<LoadQuiz>().quizLoaded == true)
        {
            if (panelGroup == 0)
            {
                panelText_Primary = LoadSystem.GetComponent<LoadQuiz>().LoadData.Category[panelNum];
            }
            else
            {
                panelText_Primary = LoadSystem.GetComponent<LoadQuiz>().LoadData.Question[panelNum];
                panelText_Secondary = LoadSystem.GetComponent<LoadQuiz>().LoadData.Answer[panelNum];
            }
        }
        else
        {
            // Fill with default information. May need to distinguish category from question
        }

        // Check the quiz play mode to display the proper elements
        switch (gameManager.quizPlayMode)
        {
            case GameManager.QuizPlayMode.None:

                break;
            case GameManager.QuizPlayMode.Quiz:
                SetPanelContentsToQuiz();
                
                break;
            case GameManager.QuizPlayMode.Editor:
                SetPanelContentsToEditor();
                
                break;
        }

        // Check the panel type
        switch (panelType)
        {
            case PanelType.Category:
                
                break;
            case PanelType.Question:

                break;
        }

        inGameButton.onClick.AddListener(OpenQuestion); // In-game, question
        inGameButton.onClick.AddListener(CheckIfDailyDouble);
    }

    void OnDisable()
    {
        editCategoryButton.onClick.RemoveAllListeners();
        editQuestionButton.onClick.RemoveAllListeners();

        inGameButton.onClick.RemoveAllListeners();
    }

    void Awake()
    {
        if (panelType == PanelType.Question)
        {
            pointValueText.text = "$" + string.Format(CultureInfo.InvariantCulture, "{0:N0}", panelPointValue); // This will format the text with comma separators

            Debug.Log("AWAKE GAME PANEL: Panel's point value set and formatted!");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        switch (gameManager.quizPlayMode)
        {
            case GameManager.QuizPlayMode.None:
                Debug.LogWarning("AWAKE PLAY MODE WARNING: The play mode of the game is set to None!");
                break;
            case GameManager.QuizPlayMode.Quiz: // POPULATE!
                break;
            case GameManager.QuizPlayMode.Editor: // POPULATE!
                break;
        }
    }

    public void SetPanelContentsToQuiz()
    {
        if (questionEditorGroup.activeInHierarchy)
        {
            Debug.Log("PANEL CONTENTS - QUIZ: Question Editor group is active in Hierarchy. Disabling object!");

            questionEditorGroup.SetActive(false);
        }

        switch (panelType)
        {
            case PanelType.Category:
                inGameButton.gameObject.SetActive(false);
                categoryNameText.gameObject.SetActive(true);
                Debug.Log("PANEL CONTENTS - QUIZ: Panel type is Category. Showing Category text!");
                break;
            case PanelType.Question:
                categoryNameText.gameObject.SetActive(false);
                inGameButton.gameObject.SetActive(true);
                Debug.Log("PANEL CONTENTS - QUIZ: Panel type is Question: Showing Question Button!");
                break;
        }

        inGameGroup.SetActive(true);

        Debug.Log("PANEL CONTENTS - QUIZ: Panel contents set to Quiz mode!");
    }

    public void SetPanelContentsToEditor()
    {
        if (inGameGroup.activeInHierarchy)
        {
            Debug.Log("PANEL CONTENTS - EDITOR: Quiz group is active in Hierarchy. Disabling object!");

            inGameGroup.SetActive(false);
        }

        switch (panelType)
        {
            case PanelType.Category:
                editCategoryButton.gameObject.SetActive(true);
                editQuestionButton.gameObject.SetActive(false);
                Debug.Log("PANEL CONTENTS - EDITOR: Panel type is Category. Showing Edit Category Button!");
                break;
            case PanelType.Question:
                editCategoryButton.gameObject.SetActive(false);
                editQuestionButton.gameObject.SetActive(true);
                Debug.Log("PANEL CONTENTS - EDITOR: Panel type is Question. Showing Edit Question Button!");
                break;
        }

        questionEditorGroup.SetActive(true);

        Debug.Log("PANEL CONTENTS - EDITOR: Panel contents set to Editor mode!");
    }

    // This function is for opening the question panel screen when a panel is clicked on
    public void OpenQuestion()
    {
        questionScreen.gameObject.SetActive(true); // NullError
    }

    // This function is for exiting the question panel screen, but does not close the question
    public void ExitQuestion()
    {
        questionScreen.gameObject.SetActive(false);
    }

    // This function is for closing a question, meaning that in Quiz mode, the question will no longer be accessed for the remainder of a round
    public void CloseQuestion()
    {
        if (gameManager.quizPlayMode == GameManager.QuizPlayMode.Quiz)
        {
            HideGamePanelContents();

            isClosed = true;
        }
    }

    public void CheckIfDailyDouble()
    {
        if (isDailyDouble)
            Debug.Log("This panel contains a Daily Double!");
        else
            Debug.Log("This panel does NOT contain a Daily Double!");
    }

    public void AddPoints(int points, Team targetTeam)
    {
        targetTeam.teamScore += points;
    }

    public void SubtractPoints(int points, Team targetTeam)
    {
        targetTeam.teamScore -= points;
    }

    // This function will disable the panel's contents
    void HideGamePanelContents()
    {
        panelContentsGroup.SetActive(false);
    }
}