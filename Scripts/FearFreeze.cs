using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
 
public class FearFreeze : MonoBehaviour
{
    public float minTimeBetweenFreezes = 8f;
    public float maxTimeBetweenFreezes = 20f;
    public int pressesRequired = 6;
    public bool IsFrozen { get; private set; }
 
    Animator     m_Animator;
    Rigidbody    m_Rigidbody;
    int          m_PressCount;
    float        m_NextFreezeTime;
    bool         m_WasPressed;
 
    void Start()
    {
        m_Animator   = GetComponent<Animator>();
        m_Rigidbody  = GetComponent<Rigidbody>();
 
        ScheduleNextFreeze();
    }
 
    void Update()
    {
        if (!IsFrozen)
        {
            if (Time.time >= m_NextFreezeTime)
                StartFreeze();
 
            return;
        }
 
        bool isPressed = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
 
        if (isPressed && !m_WasPressed)
        {
            m_PressCount++;
 
            if (m_PressCount >= pressesRequired)
                EndFreeze();
        }
 
        m_WasPressed = isPressed;
    }
 
    void FixedUpdate()
    {
        if (IsFrozen && m_Rigidbody != null)
        {
            m_Rigidbody.linearVelocity = Vector3.zero;
            m_Rigidbody.angularVelocity = Vector3.zero;
        }
    }
 
    void StartFreeze()
    {
        IsFrozen     = true;
        m_PressCount = 0;
        m_WasPressed = false;
 
        if (m_Animator != null)
        {
            m_Animator.SetBool("IsWalking", false);
            m_Animator.speed = 0f;
        }
    }
 
    void EndFreeze()
    {
        IsFrozen = false;
 
        if (m_Animator != null)
            m_Animator.speed = 1f;
 
        ScheduleNextFreeze();
    }
 
    void ScheduleNextFreeze()
    {
        m_NextFreezeTime = Time.time + Random.Range(minTimeBetweenFreezes, maxTimeBetweenFreezes);
    }
}