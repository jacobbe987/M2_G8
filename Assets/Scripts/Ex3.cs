using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex3 : MonoBehaviour
{
    [SerializeField] int num = 30;
    void Start()
    {
        for(int i=1; i<num; i++)
        {
            if (i%3==0 && i % 5 == 0)
            {
                Debug.Log("FizzBuzz");
            }

            else if (i % 3 == 0)
            {
                Debug.Log("Fizz");
            }

            else if (i % 5 == 0)
            {
                Debug.Log("Buzz");
            }
            else
            {
                Debug.Log(i);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
