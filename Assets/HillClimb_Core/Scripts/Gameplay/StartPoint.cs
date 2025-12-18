using UnityEngine;
using System.Collections;

public class StartPoint : MonoBehaviour {

	public GameObject[] cars;

	void Start () {
		Instantiate (cars [PlayerPrefs.GetInt ("SelectedCar")], transform.position, transform.rotation);
		//Instantiate (cars [10], transform.position, transform.rotation);
	}
}
