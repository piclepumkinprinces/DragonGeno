using UnityEngine;
using UnityEngine.UI;

public class DragonIndex : MonoBehaviour
{
    public bool dragon1, dragon2, dragon3, dragon4, dragon5, dragon6, dragon7;

    public GameObject[] dragons;

    public int isDragon;

    void Update()
    {
        dragons[0].GetComponent<Image>().color = dragon1 ? Color.red : Color.white;
        dragons[1].GetComponent<Image>().color = dragon2 ? Color.red : Color.white;
        dragons[2].GetComponent<Image>().color = dragon3 ? Color.red : Color.white;
        dragons[3].GetComponent<Image>().color = dragon4 ? Color.red : Color.white;
        dragons[4].GetComponent<Image>().color = dragon5 ? Color.red : Color.white;
        dragons[5].GetComponent<Image>().color = dragon6 ? Color.red : Color.white;
        dragons[6].GetComponent<Image>().color = dragon7 ? Color.red : Color.white;

        if (dragons[dragons.Length].GetComponent<Image>().color == Color.white)
        {
            isDragon = 0;
        }
        else
        {
            isDragon = 1;
        }
    }
}
