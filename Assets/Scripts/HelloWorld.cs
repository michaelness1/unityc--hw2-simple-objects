using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using TMPro;

public class HelloWorld : MonoBehaviour
{
    public string FirstName;
    private TextMeshProUGUI textMeshPro;

    void Start()
    {
        textMeshPro = GetComponent<TextMeshProUGUI>();
        textMeshPro.text = $"Hello{FirstName}!";
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
