using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

public class HandsButton : MonoBehaviour
{
    public string pid = "";
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<XRDirectInteractor>() != null)
        {
            ProcessHandler.Instance.SetProcessIndex(int.Parse("1" + pid));
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
