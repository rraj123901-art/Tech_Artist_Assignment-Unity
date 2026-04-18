using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject[] vehicles;

    void Start()
    {
        int index = PlayerPrefs.GetInt("SelectedVehicle", 0);

        GameObject player = Instantiate(
            vehicles[index],
            Vector3.zero,
            Quaternion.identity
        );

        player.tag = "Player";
    }
}