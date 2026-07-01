using UnityEngine;

public class MotorCarreteras : MonoBehaviour
{
    public GameObject contendorCallesGO;
    public GameObject[] contendorCallesArray;

    public float velocidad;
    public bool inicioJuego;
    public bool juegoTerminado;

    int contadorCalles = 0;
    int numeroSelectorCalles;

    public GameObject calleAnterior;
    public GameObject calleNueva;

    public float tamanoCalle;

    public Vector3 medidaPantalla;
    public bool salioPantalla;
    public GameObject mCamGO;
    public Camera mCamComp;

    public GameObject cocheGO;
    public GameObject audioFXGO;
    public AudioFX audioFXScript;
    public GameObject bgFinalGO;

    void Start()
    {
        InicioJuego();
        
    }

    void InicioJuego()
    {
        contendorCallesGO = GameObject.Find("ContenedorCalles");
        mCamGO = GameObject.Find("Main_Camera");
        mCamComp = mCamGO.GetComponent<Camera>();

        bgFinalGO = GameObject.Find("PanelGameOver");
        bgFinalGO.SetActive(false);

        audioFXGO = GameObject.Find("AudioFX");
        audioFXScript = audioFXGO.GetComponent<AudioFX>();

        cocheGO = FindFirstObjectByType<Coche>().gameObject;

        VelocidadMotorCarretera();
        MedirPantalla();
        BuscoCalles();
    }

    public void JuegoTerminadoEstados()
    {
        cocheGO.GetComponent<AudioSource>().Stop();
        audioFXScript.FXMusic();
        bgFinalGO.SetActive(true);
    }

    void VelocidadMotorCarretera()
    {
        velocidad = 10;
    }

    void BuscoCalles()
    {
        contendorCallesArray = GameObject.FindGameObjectsWithTag("Calle");
        for (int i = 0; i < contendorCallesArray.Length; i++) {
            contendorCallesArray[i].gameObject.transform.parent = contendorCallesGO.transform;
            contendorCallesArray[i].gameObject.SetActive(false);
            contendorCallesArray[i].gameObject.name = "CalleOFF_"+i;
        }
        CrearCalles();
    }

    void CrearCalles()
    {
        contadorCalles++;
        numeroSelectorCalles = Random.Range(0, contendorCallesArray.Length);
        GameObject Calle = Instantiate(contendorCallesArray[numeroSelectorCalles]);
        Calle.SetActive(true);
        Calle.name = "Calle" + contadorCalles;
        Calle.transform.parent = gameObject.transform;
        PosicionoCalles();
    }
    void PosicionoCalles()
    {
        calleAnterior = GameObject.Find("Calle" + (contadorCalles - 1));
        calleNueva = GameObject.Find("Calle" + contadorCalles);
        MidoCalle();
        calleNueva.transform.position = new Vector3(calleAnterior.transform.position.x,
            calleAnterior.transform.position.y + tamanoCalle,0
            );
        salioPantalla = false;
    }

    void MidoCalle()
    {
        for (int i = 0; i < calleAnterior.transform.childCount; i++)
        {
            if (calleAnterior.transform.GetChild(i).gameObject.GetComponent<Pieza>() != null)
            {

                float tamanoPieza = calleAnterior.transform.GetChild(i).gameObject.GetComponent<SpriteRenderer>().bounds.size.y;
                tamanoCalle = tamanoCalle + tamanoPieza;
            }
        }
    }

    void MedirPantalla()
    {
        medidaPantalla = new Vector3(0,mCamComp.ScreenToWorldPoint(new Vector3(0, 0, 0)).y-0.5f,0);
    }

    void Update()
    {
        if (inicioJuego == true && juegoTerminado == false)
        {
            transform.Translate(Vector3.down * velocidad * Time.deltaTime);
            if (calleAnterior.transform.position.y + tamanoCalle < medidaPantalla.y && salioPantalla == false)
            {
                salioPantalla = true;
                DestruyoCalles();
            }
        }
    }
    void DestruyoCalles()
    {
        Destroy(calleAnterior);
        tamanoCalle = 0;
        calleAnterior = null;
        CrearCalles();
    }
}
