using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class Colorholder : MonoBehaviour
{
    public GameObject holder;
    public List<Material> AllMaterials;
    public Material m2;
    private void Awake()
    {
        m2 = AllMaterials[Random.Range(0, AllMaterials.Count)];
        holder = GameObject.Find("POP Holder");
        for (int i = 0; i < holder.transform.childCount; i++)
        {
            MeshRenderer[] m1 = holder.transform.GetChild(i).GetComponentsInChildren<MeshRenderer>();
            for (int j = 0; j < m1.Length; j++)
            {
                m1[j].material = m2;
            }
            SkinnedMeshRenderer S1 = holder.transform.GetChild(i).GetComponentInChildren<SkinnedMeshRenderer>();
            S1.material = m2;
        }
        AllMaterials.Remove(m2);
        GameObject.FindObjectOfType<PlayerController>().transform.gameObject.GetComponent<MeshRenderer>().material = AllMaterials[Random.Range(0, AllMaterials.Count)];
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
