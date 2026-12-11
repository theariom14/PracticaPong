using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class GestorPuntuacion : MonoBehaviour
{
    public int puntA;
    public TMP_Text puntAtext;
    public int puntB;
    public TMP_Text puntBtext;

    void Update()
    {
        puntAtext.text = puntA.ToString("00");
        puntBtext.text = puntB.ToString("00");
        if (puntA > 10)
        {
            Debug.Log("Has ganado");
        }
    }


}
