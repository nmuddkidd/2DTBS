using Unity.Mathematics;
using UnityEngine;

public class scaleright : MonoBehaviour
{
    public GameObject tile;
    public int distance;
    void Start()
    {
        for(int i = 0; i < distance; i++)
        {
            Instantiate(tile,gameObject.transform.position+new Vector3(i*1.2f,0,0),quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
