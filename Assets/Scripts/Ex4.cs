using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex4 : MonoBehaviour
{
    [SerializeField] int startNumber, amount;
    void Start()
    {
        Debug.Log(startNumber);

        for (int i=1; i<=amount; i++)
        {
            int valoreDaStamp = startNumber + i;
            Debug.Log(valoreDaStamp);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
