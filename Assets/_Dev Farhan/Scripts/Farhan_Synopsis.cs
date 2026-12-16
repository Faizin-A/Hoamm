using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Farhan_Synopsis : MonoBehaviour
{
    public TMP_Text synopsisText;

    [TextArea(5, 15)]
    public string story =
        "Dunia runtuh dalam semalam.\n\n" +
        "Wabah misterius mengubah penduduk kota menjadi zombie. " +
        "Kamu salah satu dari sedikit yang selamat.\n\n" +
        "Untuk bertahan, kumpulkan supplies, habisi zombie yang menghalangi, " +
        "dan lari ke zona evakuasi sebelum terlambat.";

    public float charDelay = 0.04f;
    public string gameScene = "Game Gw";

    private bool finished;
    private Coroutine routine;

    void Start()
    {
        routine = StartCoroutine(Type());
    }

    IEnumerator Type()
    {
        synopsisText.text = "";
        foreach (char c in story)
        {
            synopsisText.text += c;
            yield return new WaitForSeconds(charDelay);
        }
        finished = true;
    }

    public void OnContinue()
    {
        if (!finished)
        {
            StopCoroutine(routine);
            synopsisText.text = story;
            finished = true;
        }
        else
        {
            SceneManager.LoadScene(gameScene);
        }
    }
}