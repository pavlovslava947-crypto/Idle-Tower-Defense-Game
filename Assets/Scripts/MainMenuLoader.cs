using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenuLoader : MonoBehaviour
{
    private bool _isLoad = false;
    [SerializeField] private string _menu = "MainMenuScene";
    [SerializeField] private string _gamePlay = "GamePlay";
    [SerializeField] private string _designScene = "Enviroment";

    public void OnMainMenuLoad()
    {
        if (_isLoad) return;
        StartCoroutine(MainMenuLoad());
    }

    public void OnRepeatSassion()
    {
        if (_isLoad) return;
        StartCoroutine(RepeatGameSassion());
    }

    private IEnumerator MainMenuLoad()
    {
        _isLoad = true;

        yield return new WaitForSeconds(1f);

        SceneManager.LoadSceneAsync(_menu);
    }

    private IEnumerator RepeatGameSassion()
    {
        _isLoad = true;

        yield return new WaitForSeconds(1f);

        SceneManager.LoadSceneAsync(_gamePlay);
        SceneManager.LoadSceneAsync(_designScene, LoadSceneMode.Additive);
    }
}
