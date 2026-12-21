using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreenManager : MonoBehaviour
{
    public static LoadingScreenManager Instance { get; private set; }

    [SerializeField] private GameObject loadingObject;
    [SerializeField] private GameObject loadingUI;

    // 1秒間に1回転（時計回り）
    [SerializeField] private float rotationSpeed = -360f;
    // ロードが一瞬で終わった時のチラつき防止用の最低表示時間（秒）
    [SerializeField] private float minLoadingTime = 0.5f;

    private AsyncOperation asyncOperation;

    private void Awake()
    {
        // シーンをまたいでも破棄されないようにする（重複防止付き）
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ロードを開始するメソッド
    public void StartLoad(string sceneName)
    {
        StartCoroutine(Load(sceneName));
    }

    // コルーチンを使用してロードを実行するメソッド
    private IEnumerator Load(string sceneName)
    {
        // ロード画面を表示する
        loadingUI.SetActive(true);

        float elapsedTime = 0f;

        // シーンを非同期でロードする
        asyncOperation = SceneManager.LoadSceneAsync(sceneName);

        // ロードが完了するまで待機する
        while (!asyncOperation.isDone || elapsedTime < minLoadingTime)
        {
            // ポーズ中でも回るように unscaledDeltaTime を使用
            float dt = Time.unscaledDeltaTime;
            elapsedTime += dt;

            if (loadingObject != null)
            {
                loadingObject.transform.Rotate(0, 0, rotationSpeed * dt);
            }

            yield return null;
        }

        // 新しいシーンの描画が落ち着くまで1フレーム待機
        yield return null;

        // ロード画面を非表示にする
        loadingUI.SetActive(false);
    }
}