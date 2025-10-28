using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExExtra : MonoBehaviour
{
    [SerializeField] int tabellina;
    void Start()
    {
        for(int i = 1; i <= 10; i++)
        {
            int risultato = i * tabellina;
            Debug.Log(risultato);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
