using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class SpeedBoost : MonoBehaviour
{
    public float speedMultiplier = 2.5f;
    public float boostDuration = 3f;
    public float rechargeDuration = 5f;
    public UIDocument uiDocument;

    PlayerMovement m_PlayerMovement;

    float m_BoostCharge;  
    float m_CooldownTimer;
    bool  m_IsBoosting;
    bool  m_IsOnCooldown;

    VisualElement m_BoostIcon;

    const string k_ClassReady    = "boost-ready";
    const string k_ClassActive   = "boost-active";
    const string k_ClassCooldown = "boost-cooldown";

    void Start()
    {
        m_PlayerMovement = GetComponent<PlayerMovement>();
        if (m_PlayerMovement == null)
            Debug.LogError("SpeedBoost requires a PlayerMovement component on the same GameObject.");

        m_BoostCharge = boostDuration;

        if (uiDocument != null)
        {
            m_BoostIcon = uiDocument.rootVisualElement.Q<VisualElement>("BoostIcon");
            if (m_BoostIcon == null)
                Debug.LogWarning("SpeedBoost: No VisualElement named 'BoostIcon' found in UIDocument.");
        }

        SetIconClass(k_ClassReady);
    }

    void Update()
    {
        bool boostHeld = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;

        if (boostHeld && !m_IsOnCooldown && m_BoostCharge > 0f)
        {
            if (!m_IsBoosting)
                StartBoost();

            m_BoostCharge -= Time.deltaTime;

            if (m_BoostCharge <= 0f)
            {
                m_BoostCharge = 0f;
                StopBoost();
                BeginCooldown();
            }
        }
        else if (m_IsBoosting)
        {
            StopBoost();
            BeginCooldown();
        }

        if (m_IsOnCooldown)
        {
            m_CooldownTimer -= Time.deltaTime;

            if (m_CooldownTimer <= 0f)
            {
                m_IsOnCooldown = false;
                m_BoostCharge  = boostDuration;
                SetIconClass(k_ClassReady);
            }
        }
    }

    void StartBoost()
    {
        m_IsBoosting = true;
        m_PlayerMovement.walkSpeed *= speedMultiplier;
        SetIconClass(k_ClassActive);
    }

    void StopBoost()
    {
        if (!m_IsBoosting) return;
        m_IsBoosting = false;
        m_PlayerMovement.walkSpeed /= speedMultiplier;
    }

    void BeginCooldown()
    {
        m_IsOnCooldown  = true;
        m_CooldownTimer = rechargeDuration;
        SetIconClass(k_ClassCooldown);
    }

    void SetIconClass(string newClass)
    {
        if (m_BoostIcon == null) return;

        m_BoostIcon.RemoveFromClassList(k_ClassReady);
        m_BoostIcon.RemoveFromClassList(k_ClassActive);
        m_BoostIcon.RemoveFromClassList(k_ClassCooldown);
        m_BoostIcon.AddToClassList(newClass);
    }
}