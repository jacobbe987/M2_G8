using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex2 : MonoBehaviour
{
    [SerializeField] int[] arr = new int[4];
    void Start()
    {
        int somma = 0;
        int moltiplicazione = 1;

      for (int i = 0; i < arr.Length; i++)
        {
            somma += arr[i];
        }

        Debug.Log("La somma e' " + somma);

        for (int i = 0; i < arr.Length; i++)
        {
            moltiplicazione *= arr[i];
        }

        Debug.Log("La moltiplicazione e' " + moltiplicazione);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
