using System.Collections.Generic;
using UnityEngine;

public interface IPathModifier
{
    List<Vector3> ModifyPath(List<Vector3> originalPath);
    void DrawGizmos(List<Vector3> modifiedPath);
}