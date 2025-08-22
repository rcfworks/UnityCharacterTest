using UnityEngine;
using System.Reflection;
using System.ComponentModel;
using System;

public class ButtonManager : MonoBehaviour
{
    public enum AnimStates
    {
        [Description("idle")]
        idle,

        [Description("spawn")]
        spawn,

        [Description("attack1")]
        attack1,

        [Description("attack2")]
        attack2,

        [Description("attack3")]
        attack3,

        [Description("die1")]
        die1,

        [Description("die2")]
        die2,

        [Description("die3")]
        die3,

        [Description("jump")]
        jump,

        [Description("walk")]
        walk
    }

    [SerializeField] private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClick(string value)
    {
        if (Enum.TryParse(typeof(AnimStates), value, out var result))
        {
            string anim_trigger = GetDefinition((Enum)result);
            Debug.Log($"Triggering: {anim_trigger}");
            animator.SetTrigger(anim_trigger); // Uncomment if you have an Animator
        }
        else
        {
            Debug.LogWarning($"Invalid AnimState value: {value}");
        }

        
    }
    private string GetDefinition(Enum value)
    {
        FieldInfo field = value.GetType().GetField(value.ToString());

        if (field != null &&
            Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
        {
            return attribute.Description;
        }

        return value.ToString();
    }
}
