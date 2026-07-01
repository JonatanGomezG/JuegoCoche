using System.Collections;
using UnityEngine;

public class CuentaAtras : MonoBehaviour
{

    public GameObject motorCarreteraGO;
    public MotorCarreteras motorCarreteraScript;
    public Sprite[] numeros;

    public GameObject contadorNumeroGO;
    public SpriteRenderer contadorNumerosComp;

    public GameObject controladorCocheGO;
    public GameObject cocheGO;

    void Start()
    {
        InicioComponentes();
    }

    void InicioComponentes()
    {
        motorCarreteraGO = GameObject.Find("MotorCarreteras");
        motorCarreteraScript = motorCarreteraGO.GetComponent<MotorCarreteras>();

        contadorNumeroGO = GameObject.Find("ContadorNumeros");
        contadorNumerosComp = contadorNumeroGO.GetComponent<SpriteRenderer>();

        cocheGO = GameObject.Find("Coche");
        controladorCocheGO = GameObject.Find("ControladorCoche");
        InicioCuentaAtras();
    }

    void InicioCuentaAtras()
    {
        StartCoroutine(Contando());
    }

    IEnumerator Contando()
    {
        controladorCocheGO.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(2);

        contadorNumerosComp.sprite = numeros[1];
        this.gameObject.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(1);

        contadorNumerosComp.sprite = numeros[2];
        this.gameObject.GetComponent <AudioSource>().Play();
        yield return new WaitForSeconds (1);

        contadorNumerosComp.sprite = numeros[3];
        motorCarreteraScript.inicioJuego = true;
        contadorNumeroGO.GetComponent<AudioSource>().Play();
        cocheGO.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(2);

        contadorNumeroGO.SetActive(false);
         
    }

    void Update()
    {
        
    }
}
