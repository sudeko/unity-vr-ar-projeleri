using UnityEngine;

public class WeatherSwitcher : MonoBehaviour
{
    public GameObject dayGroup;
    public GameObject nightGroup;
    public GameObject rainGroup;

    public void SetDay()
    {
        if (dayGroup != null)
            dayGroup.SetActive(true);

        if (nightGroup != null)
            nightGroup.SetActive(false);
    }

    public void SetNight()
    {
        if (dayGroup != null)
            dayGroup.SetActive(false);

        if (nightGroup != null)
            nightGroup.SetActive(true);
    }

    public void ToggleRain()
    {
        if (rainGroup != null)
            rainGroup.SetActive(!rainGroup.activeSelf);
    }
}