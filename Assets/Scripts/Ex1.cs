using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex1 : MonoBehaviour
{
    [SerializeField] int index=10, num;
    void Start()
    {
     
        while (index > 0)
        {
            num++;
            Debug.Log(num);
            index--;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
