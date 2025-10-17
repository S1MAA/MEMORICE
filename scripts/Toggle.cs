using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Switch : MonoBehaviour
{

	public Image On;
	public Image Off;
	public Image img;
	int index;

	void Start()
	{

	}


	void Update()
    {
        if (index == 1)
        {
            // El Toggle está en ON (volumen activo)
            img.gameObject.SetActive(false);
            AudioListener.volume = 0f;
        }
        else if (index == 0)
        {
            // El Toggle está en OFF (volumen mute)
            img.gameObject.SetActive(true);
			AudioListener.volume = 1f;
        }
    }

	public void ON()
	{

		index = 1;
		Off.gameObject.SetActive(true);
		On.gameObject.SetActive(false);
	}


	public void OFF()
	{

		index = 0;
		On.gameObject.SetActive(true);
		Off.gameObject.SetActive(false);
	}
}