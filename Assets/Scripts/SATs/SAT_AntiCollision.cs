using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SAT_AntiCollision : MonoBehaviour
{
    private GameObject m_Player;
    public  GameObject m_Background;
    public  float proximityDistance = 2f;
    private float distance; 

    private void Start()
    {
        m_Player = GameObject.FindGameObjectWithTag("Player");
        if (m_Background != null)
        {
            m_Background.SetActive(false);
        }
    }

    private void Update()
    {
        if (m_Player == null || m_Background == null) return;

        distance = Vector3.Distance(transform.position, m_Player.transform.position);

        if(distance <= proximityDistance)
        {
            m_Background.SetActive(true);

        } else if(m_Background.activeSelf)
        {
            m_Background.SetActive(false);
        }

    }
}
