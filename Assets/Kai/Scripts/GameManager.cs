using UnityEngine;

public class GameManager : MonoBehaviour
{
    // GameManagerシングルトン化.
    public static GameManager instance { get; private set; }

    #region variable
    // FPS設定用.
    [SerializeField] private int fps = 60;
    #endregion

    private void Awake()
    {
        // シングルトン化.
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // 追加したコントローラーを追加するように.
        }
        else
        {
            Destroy(gameObject);
        }

        // FPS設定.
        Application.targetFrameRate = fps;
    }
}
