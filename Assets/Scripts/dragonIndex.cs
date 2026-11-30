
using UnityEngine;
using UnityEngine.UI;

public class dragonIndex : MonoBehaviour
{
    public bool dragon1;
    public bool dragon2;
    public bool dragon3;
    public bool dragon4;
    public bool dragon5;
    public bool dragon6;
    public bool dragon7;

    public GameObject[] dragons;

    void Update()
    {
        dragons[0].GetComponent<Image>().color = dragon1 ? Color.red : Color.white;
        dragons[1].GetComponent<Image>().color = dragon2 ? Color.red : Color.white;
        dragons[2].GetComponent<Image>().color = dragon3 ? Color.red : Color.white;
        dragons[3].GetComponent<Image>().color = dragon4 ? Color.red : Color.white;
        dragons[4].GetComponent<Image>().color = dragon5 ? Color.red : Color.white;
        dragons[5].GetComponent<Image>().color = dragon6 ? Color.red : Color.white;
        dragons[6].GetComponent<Image>().color = dragon7 ? Color.red : Color.white;
    }
}
