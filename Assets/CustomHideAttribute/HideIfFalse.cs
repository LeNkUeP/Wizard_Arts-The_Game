using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor;

namespace CustomAttributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property |
        AttributeTargets.Class | AttributeTargets.Struct, Inherited = true)]
    public class HideIfFalse : PropertyAttribute
    {
        public string boolProperty;

        public HideIfFalse(string boolProperty)
        {
            this.boolProperty = boolProperty;
        }
    }
}

