using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField NameInput;

    public void Start() 
    {
        NameInput.onEndEdit.AddListener(NewNameEntered);
        NameInput.text = DataManager.Instance.PlayerName;
    }

    public void StartNew()
    {
        SceneManager.LoadScene(1);
    }

    public void Exit()
    { 
        DataManager.Instance.SaveHighScore(); 
            
        #if UNITY_EDITOR
                EditorApplication.ExitPlaymode();
        #else
                Application.Quit();
        #endif
    }

    public void NewNameEntered(string name)
    {
        DataManager.Instance.PlayerName = name;
    }
    
   public void SaveHighScore()
    {
        DataManager.Instance.SaveHighScore();
    }

}
