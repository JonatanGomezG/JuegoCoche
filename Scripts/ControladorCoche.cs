using Unity.VisualScripting;
using UnityEngine;

public class ControladorCoche : MonoBehaviour
{

    public GameObject cocheGO;

    public float anguloDeGiro;
    public float velocidad;

    void Start()
    {
        cocheGO = FindFirstObjectByType<Coche>().gameObject;
        velocidad = 15;
        anguloDeGiro = 45;
    }

    void Update()
    {
        float giroenZ = 0;
        transform.Translate(Vector2.right * Input.GetAxis("Horizontal") * velocidad * Time.deltaTime);
        giroenZ = Input.GetAxis("Horizontal") * anguloDeGiro;
        cocheGO.transform.rotation = Quaternion.Euler(0,0,-giroenZ);
    }
}
