using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsopodManagerScript : MonoBehaviour
{
    public Transform target;
    public GameObject prefab;

    public void CreateIsopods(Isopod isopod)
    {
        var copy = Instantiate(isopod, new Vector3(-1.45f, -0.19f, 0), Quaternion.identity);

        copy.target = target;

        var spawn = Random.onUnitSphere * 200f;
        spawn.z = 0;
        spawn.y += 120;
        spawn.x += 250;
        copy.transform.position = spawn;
    }
}
