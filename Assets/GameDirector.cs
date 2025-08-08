using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    GameObject timerText;
    GameObject pointText;
    float time = 30.0f;
    int point;
    GameObject generator;

    // Start is called before the first frame update

    public void GetApple()
    {
        point += 100;
    }

    public void GetBomb()
    {
        point /= 2;
    }

    void Start()
    {
        timerText = GameObject.Find("Time");
        pointText = GameObject.Find("Point");
        generator = GameObject.Find("ItemGenerator");
    }


    // Update is called once per frame
    void Update()
    {
        time -= Time.deltaTime;

        if (time < 0)
        {
            time = 0;
            generator.GetComponent<ItemoGenertor>().SetParameter(1000.0f, 0, 0);
        }
        else if (0 <= time && time < 4)
        {
            generator.GetComponent<ItemoGenertor>().SetParameter(0.3f, -0.06f, 0);
        }
        else if (4 <= time && time < 12)
        {
            generator.GetComponent<ItemoGenertor>().SetParameter(0.5f, -0.05f, 6);
        }
        else if (12 <= time && time < 23)
        {
            generator.GetComponent<ItemoGenertor>().SetParameter(0.8f, -0.04f, 4);
        }
        else if (23 <= time && time < 30)
        {
            generator.GetComponent<ItemoGenertor>().SetParameter(1.0f, -0.03f, 2);
        }

        timerText.GetComponent<TextMeshProUGUI>().text = time.ToString("F1");
        pointText.GetComponent<TextMeshProUGUI>().text = point.ToString() + "point";
    }
}
