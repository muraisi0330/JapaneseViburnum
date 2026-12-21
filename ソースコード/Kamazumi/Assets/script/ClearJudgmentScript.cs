using UnityEngine;

public class ClearJudgmentScript : MonoBehaviour
{
    //タイトルに戻るためのスクリプト
    // ロードするシーンの名前
    public string sceneName;

   

 

    //貫通タイプの当たり判定の関数
    private void OnTriggerEnter(Collider other)
    {
        //当たり判定の処理
        if (other.gameObject.tag == "Player")
        {
            LoadingScreenManager.Instance.StartLoad(sceneName);
        }
    }
}
