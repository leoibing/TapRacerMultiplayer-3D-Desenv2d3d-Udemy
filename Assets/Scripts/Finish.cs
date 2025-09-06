using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    public GameObject panelGameOver;
    public static bool finish;
    public TextMeshProUGUI text;

    void Start()
    {
        finish = false;
    }

    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            finish = true;
            panelGameOver.SetActive(true);
            text.text = "The Winner is " + other.gameObject.GetComponent<Move>().textName.text;
            Invoke("ShowGameOver",5f);
        }
    }

    public void ShowGameOver()
    {
        SceneManager.LoadScene(0);
    }
}
