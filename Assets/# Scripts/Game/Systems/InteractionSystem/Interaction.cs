using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class Interaction : MonoBehaviour, IInteraction
{
    [Header("Visual Feedback")]
    [SerializeField] private Material _highlightMaterial;
    private Dictionary<MeshRenderer, Material> _originalMaterials = new Dictionary<MeshRenderer, Material>();
    [SerializeField] private MeshRenderer[] _meshes;

    [Header("Settings")]
    // [SerializeField] private string _hint;
    [SerializeField] private bool _useMultiply;
    

    public abstract string Hint { get; }

    [SerializeField] private bool _isDeactivated = false;
    public bool IsDeactivated { get { return _isDeactivated; } private set { _isDeactivated = value; } }

    private void Start()
    {
        if (_meshes != null)
        {
            foreach (MeshRenderer mesh in _meshes) _originalMaterials[mesh] = mesh.material;
        }
    }

    public void SetHighlight(bool state)
    {
        if (_meshes == null || IsDeactivated) return;
        foreach (MeshRenderer mesh in _meshes) mesh.material = state ? _highlightMaterial : _originalMaterials[mesh];
    }

    public virtual void Interact()
    {
        if (IsDeactivated) return;

        Debug.Log($"Interacted with {gameObject.name}");

        foreach (MeshRenderer mesh in _meshes) mesh.material = _originalMaterials[mesh];

        if (!_useMultiply) IsDeactivated = true;
    }
}
