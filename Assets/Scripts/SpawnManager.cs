using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] dogPrefab;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            float x = Random.Range(-10, 10);
            int index = Random.Range(0, dogPrefab.Length);
            if (dogPrefab[index] != null)
            {
                Instantiate(dogPrefab[index], new Vector3(x, 0, 20), Quaternion.Euler(0, 180, 0));
            }
            else
            {
                Debug.LogWarning("dogPrefab[" + index + "] is null")
;


        }
    }
}
