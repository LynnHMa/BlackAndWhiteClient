using System;
using UnityEngine;

[Serializable]
public class Point : MonoBehaviour
{
    public int line { get; set; }
    public int column { get; set; }

    public Piece piece { get; set; }
}
