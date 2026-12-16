# Jeopardy Game
To open in Unity, use the Unity 2023.2 version.

If you get the following error: `CS0234: The type or namespace name 'Android' does not exist in the namespace 'Unity' (are you missing an assembly reference?)`
  
Then do the following:

1) Go to Edit > Project Settings
2) Go to Player
3) Select the Android icon below the Cursor Hotspot fields
4) Deselect Identification > Override Default Package Name

To see the main scene, go to Assets > Scenes > Main (not the folder)

See CSharpTutorial for information about if you're new to or need a refresher in C# & Unity

To check off on the to-do list, replace the space between brackets with an x

## To-Do
- [ ] Game UI
    - [ ] New Game
        - [ ] Select quiz to play instead of panning to players (do that afterward?)
    - [ ] Load Game
        - [ ] Select existing session to resume (currently identical to `Import Quiz File`)
        - [ ] Game can only be selected through `Create or Edit Quiz` > `Import Quiz File` > [quiz name]
        - [ ] Add logic to `LoadGame.cs`
    - [ ] Create or Edit Quiz
        - [ ] Create New Quiz
            - [ ] Add border & opacity in quiz edit UI for entering info
            - [ ] Unable to click off of Q/A input
            - [ ] Clicking Q/A fields is inconsistent
            - [ ] Underlined text is covered somehow by blue?
            - [ ] Should be able to hit Enter/button to swap from Q to A
            - [ ] Edit Existing Quiz pans camera to contestants instead of going to quiz edit mode
            - [ ] Error msgs in Edit/Create Quiz go off-screen
            - [ ] See if SaveQuiz needs to be implemented or modified
            - [x] Add music
    - [ ] Edit Existing Quiz
        - [ ] Implement once `Create New Quiz` is decent
    - [ ] Import Quiz File
        - [x] `Load Game` & `Import Quiz File` show weird visuals & do nothing
        - [ ] Should be located in `New Game`?
    - [ ] Settings
        - [x] Play music in main menu to test music volume
        - [ ] Play SFX periodically when `SFX Volume` slider is selected
    - [ ] Pause/Return screen
        - [ ] Implement
        - [ ] Esc during game pans back instead?
        - [ ] Need to be able to save game in order to load game!
    - [ ] Game board
        - [x] [Quiz title] appears instead of quiz name
    - [ ] Score default should be $0, not $##,###
    - [ ] `GameScreenCanvas` prefab text can only be seen from certain angles; is this a problem in-game?
    - [ ] `QuestionPanelScreen` object requires Confirm/Cancel Close Button thingies
    - [ ] `TeamButton` requires `linkedTeam` & `teamOptionsScreen`
    - [ ] Team Options Screen panel & button are currently null
    - [x] Move all `CreationScreenController` dependencies from `test-creation-mode` to `CreateQuiz`
- [ ] Game Logic
    - [ ] Can't do anything to proceed game once question is selected (question/answer don’t appear, no scoring system)
    - [ ] `Exit Question` doesn't do anything (needs `CloseQuestion()` or something?)
    - [ ] Default team names are literally "TEAM #"
        - [ ] UI > Scenes > Main > World Space > Game Screen > Individual Screens > Question Panel Screen > `Team Button` is displaying default text "Team #" instead of actual team number
    - [ ] Only 2 team numbers in `TeamManager` (should be 3?)
    - [ ] Populate switch() in `GamePanel.cs` > `OnEnable()` > switch (panelType) ~Line 175
- [ ] Other Features
    - [ ] Allow edit of team names in-game
    - [ ] Consider turning JSON viewer thing from array to [matrix](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/object-and-collection-initializers) “[,]” or tuple-based enum “(,) , string”
- [ ] File Management
    - [x] Recover usage comments
    - [x] Folder paths are too long (A > B > C > D…)
    - [x] Consolidate `scripts` & `Scripts` folders
    - [x] Edit example questions
    - [ ] Populate/Apply/Delete
        - [ ] `LoadGame.cs`
        - [ ] `TeamManager.cs`
        - [x] `GameScreenController.cs` (used in CreateQuiz scene?)
        - [ ] `ExperimentalCategoryIntroduction.cs`
            - [ ] Referenced in `Main` scene, `CreateQuiz`, & `GameScreenCanvas.prefab`
            - [ ] Multiple? references to `OpenQuestionPanel()` & `.ReturnToOverviewScreen()` methods, which don’t exist
    - [x] Get rid of/re-pair unpaired .meta files
    - [ ] Why does `OpenFile.cs` begin with : EditorWindow instead of : MonoBehaviour?
    - [ ] Check sound & music
        - [x] Add SandboxSerenadeNormalized & others
        - [x] Credit the artists in-game
        - [ ] Get better clapping?
    - [ ] DELETE
        - [x] `GameScreenController.cs`
        - [ ] `SaveQuiz.cs`
        - [x] `GamePTwo.cs`
- [ ] Environment/Models
    - [ ] Contestants' faces aren't syncing with bodies
    - [ ] Contestants are just white—ability to choose 1 of, say, 12 colors?
        - [ ] Should be able to change instance-specific color using [this method](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/MaterialPropertyBlock.html)
    - [ ] Assign different songs to menus/scenes
- [ ] CSharpTutorial
    - [x] Go through the first [~28 videos](https://www.youtube.com/watch?v=lgUIx75fJ_E&list=PLFgjYYTq6xyhtVK6VzLiFe3pmBu-XSNlX&index=1) (review if examples unclear)
    - [x] Const vs Read-Only
    - [x] Parameters
        - https://www.luisllamas.es/en/csharp-function-parameters/
    - [ ] `as`, `from` keywords
    - [ ] `sealed`, `unsafe` keywords?
    - [x] Get & Set
    - [x] Access Modifiers
    - [x] Void & Other Keywords/Return, Out, etc.
    - [x] Ref, etc. for value types
    - [ ] Yield, coroutine: do code later, timer, yield return
    - [ ] Struct vs Record vs Class
    - [ ] Throw, try-catch, try-finally, try-catch-finally: [MS C# link](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/exception-handling-statements#the-try-finally-statement)
    - [x] _varName as private member variable should instead be this.varName to distinguish b/w param
    - [ ] IEnumerator, ArrayList, Hashtable, etc.
    - [ ] List<string>, Dictionary<TKey>, Queue<string>, T<Value>, etc. (collection data types)
        - [x] Add()
    - [x] (Color)colorValues syntax
    - [ ] Method<T>
        - [ ] Include Task.Delay() for async Task Method()
    - [x] Serialize Field
    - [ ] Math after const
    - [ ] Is operator: expression is type, expression matches property pattern, is (not) null
        - [ ] Add to IfBooleanOperators
    - [ ] Lambda
        - [ ] Add more examples
    - [ ] `Instantiate()` instead of constructors?! [Search here](https://www.bing.com/search?q=monobehaviour+constructors)
    - [ ] Make Unity store/access the child class data: [Serialize reference](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/SerializeReference.html)
    - [ ] `if (gameObject.TryGameComponent(out Class instance)) { instance.Method(); }`
    - [x] Make a safe list/array handler
    - [ ] [Mouse functions](https://sgd-hub.notion.site/Mouse-Functions-0681bcd43e3540eaa39b2602102623df)
    - [ ] [Components](https://sgd-hub.notion.site/Components-bb3f85cdbee342b18d07aa17432a5d7d)
    - [ ] Misc
        - [ ] Each method/class should have only 1 reason to change (single responsibility)
        - [ ] Separate functions which calculate/produce data from those that do/act on them
        - [ ] No raw loops?
        - [ ] Each method should exist at one level of abstraction
        - [ ] TimeSpan for duration
        - [ ] Unit type for gameObjects
        - [ ] Mark all relevant as // Unity-Specific!

Random VSC Keybinds (Windows)
| Action                        | Shortcut                          |
|-------------------------------|-----------------------------------|
| Delete entire line            | Ctrl+Shft+K                       |
| Select entire line            | Ctrl+L                            |
| Move line up/down             | Alt+Arrow                         |
| Duplicate line up/down        | Shft+Alt+Arrow                    |
| Dupe cursor to hovered        | Alt+LMB                           |
| Dupe cursor to other lines    | Ctrl+Alt+Arrow                    |
| Add braces around text        | Select text ⇒ “, ‘, (, [, {, or < |
| Edit all occurances of select | Select text ⇒ Ctrl+Shft+L         |
