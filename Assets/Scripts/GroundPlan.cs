using System.Collections;
using System.Collections.Generic;

using UnityEngine;
[ExecuteInEditMode]

public class GroundPlan : MonoBehaviour
{
    public List<GameObject> planes;
    [Range(0, 1)]
    public int whichplane;
    public GameObject pop;
    public bool popit;
    void Start()
    {
        transform.GetChild(0).GetComponent<MeshRenderer>().receiveShadows = false;
        transform.GetChild(0).GetChild(0).GetComponent<MeshRenderer>().receiveShadows = false;
        if(whichplane==1)
        {
           Destroy(GetComponent<GroundPlan>());
        }
    }

    // Update is called once per frame
    void Update()
    {
      
        for (int i = 0; i < planes.Count; i++)
        {
            planes[i].SetActive(false);
        }
        planes[whichplane].SetActive(true);
        if (whichplane == 0)
        {
            pop = planes[whichplane].transform.GetChild(1).gameObject;

        }
        if (whichplane==0)
        {
            gameObject.name = "POP";
            planes[whichplane].transform.GetChild(0).gameObject.layer = 2;
            planes[whichplane].transform.GetChild(0).tag = "POP";
            transform.parent = GameObject.Find("POP Holder").transform;
        }
        else
        {                                             
            gameObject.name = "Plane";
            planes[whichplane].tag = "Wall";
            transform.parent = GameObject.Find("Plane Holder").transform;
        }
        if (popit)
        {
            pop.gameObject.transform.localScale = Vector3.MoveTowards(pop.gameObject.transform.localScale, new Vector3(1.1f, -1, 1.1f), 5f * Time.deltaTime);
        }
    }
}
