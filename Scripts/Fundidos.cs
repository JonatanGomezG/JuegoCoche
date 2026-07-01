using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Fundidos : MonoBehaviour
{

    public Image fundido;
    public string[] escenas;

    void Start()
    {
        fundido.CrossFadeAlpha(0, 0.5f, false);
        fundido.gameObject.SetActive(false);
    }
    public void FadeOut(int s)
    {
        fundido.gameObject.SetActive(true);
        fundido.CrossFadeAlpha(1, 0.5f, false);
        StartCoroutine(CambioEscena(escenas[s]));
    }
    public IEnumerator CambioEscena(string escena)
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(escena);
    }
}
