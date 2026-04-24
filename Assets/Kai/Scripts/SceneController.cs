using UnityEngine;
using UnityEngine.SceneManagement;

// シーンの列挙体.
public enum SceneType
{
    TitleScene,
    GameScene,
}

public class SceneControler : MonoBehaviour
{
    // シーン移動を他スクリプトで呼び出す関数 引数.
    public void GoTo(SceneType scene)
    {
        switch (scene)
        {
            case SceneType.GameScene:
                LoadScene("K_GameScene");
                break;
        }
    }

    // このシーン内で使うシーン移動の関数.
    private void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
