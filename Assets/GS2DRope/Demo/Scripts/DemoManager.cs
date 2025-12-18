using UnityEngine;
using System.Collections;

public class DemoManager : MonoBehaviour {
    
    public void OnClickRestart()
    {
        Application.LoadLevel(Application.loadedLevel);
    }
}
