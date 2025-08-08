using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasketController : MonoBehaviour
{
    public AudioClip appleSE;
    public AudioClip bombSE;
    AudioSource aud;
    GameObject director;

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;
        this.aud = GetComponent<AudioSource>();
        director = GameObject.Find("GameDirector");
    }

    // other:ぶつかったもの
    void OnTriggerEnter(Collider other)
    {
        // 教科書のは古いやり方
        if (other.CompareTag("Apple"))
        {
            aud.PlayOneShot(this.appleSE);
            director.GetComponent<GameDirector>().GetApple();
        }
        else
        {
            aud.PlayOneShot(this.bombSE);
            director.GetComponent<GameDirector>().GetBomb();
        }
        Debug.Log("キャッチ！");
        Destroy(other.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // クリックされた位置に光線を出す
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            // RaycastHit構造体：hitはnull
            RaycastHit hit;
            // Physics.Raycast():長さ無限の光線を照射して、遮るものがあればTrueを返す
            // →同時にぶつかった光線の情報をもとに参照渡しされたRaycastHit構造体が完成する
            if (Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                // RaycastHit構造体がもつ情報によって、光があたった位置がわかる
                float x = Mathf.RoundToInt(hit.point.x);
                float z = Mathf.RoundToInt(hit.point.z);
                transform.position = new Vector3(x, 0, z);
            }
        }
    }
}
