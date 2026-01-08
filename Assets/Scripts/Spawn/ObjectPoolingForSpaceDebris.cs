using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;
using UnityEngine.Pool;


[Serializable]
public class Pool
{
    public string m_Name;
    public List<GameObject> m_Object = new List<GameObject>();
}

public class ObjectPoolingForSpaceDebris : MonoBehaviour
{
    public List<Pool> m_Piscinas = new List<Pool>();

    public static ObjectPoolingForSpaceDebris SharedInstance;
 
    public void CreatePool(GameObject objectToPool, int amountToPool)
    {
        GameObject folder = new GameObject(objectToPool.name);
        folder.transform.SetParent(transform);
        folder.transform.localScale = Vector3.one;

        Pool p      = new Pool();
        p.m_Name    = objectToPool.name;

        for (int i = 0; i < amountToPool; i++)
        {
            GameObject tmp = Instantiate(objectToPool);
            tmp.transform.SetParent(folder.transform);
            tmp.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            tmp.SetActive(false);
            p.m_Object.Add(tmp);
        }

        m_Piscinas.Add(p);
    }

    void Awake()
    {
        SharedInstance = this;
    }

    public GameObject GetItemFromPool(string name)
    {
        Debug.Log($"[ObjectPooling] GetItemFromPool chamado para: {name}");
        
        Pool p = m_Piscinas.Find(pool => pool.m_Name == name);

        if (p == null)
        {
            Debug.LogError($"[ObjectPooling] Pool não encontrado para: {name}");
            return null;
        }

        Debug.Log($"[ObjectPooling] Pool encontrado. Total de objetos: {p.m_Object.Count}");
        
        for (int i = 0; i < p.m_Object.Count; i++)
        {
            if (!p.m_Object[i].activeInHierarchy)
            {
                Debug.Log($"[ObjectPooling] Objeto inativo encontrado no índice {i}");
                return p.m_Object[i];
            }
        }

        Debug.LogWarning($"[ObjectPooling] Nenhum objeto inativo disponível no pool: {name}");
        return null;
    }
}
