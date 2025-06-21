using UnityEngine;

public class FenceDoor : MonoBehaviour
{
    [SerializeField] private DoubleStateINteraction interaction;

    public void Lock()
    {
        interaction.IsDeactivated = true;
    }
    public void UnLock()
    {
        interaction.IsDeactivated = false;
    }
}