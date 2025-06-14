using UnityEngine;
using UnityEngine.Events;

public class Interaction : MonoBehaviour
{
    [Header("Visual Feedback")]
    [SerializeField] private Material _highlightMaterial;
    private Material _originalMaterial;
    private MeshRenderer _meshRenderer;
    [Header("Actions")]
    [SerializeField] private UnityEvent OnInteract;

    private void Start()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        if (_meshRenderer != null)
        {
            _originalMaterial = _meshRenderer.material;
        }
    }

    public void SetHighlight(bool state)
    {
        if (_meshRenderer == null) return;

        _meshRenderer.material = state ? _highlightMaterial : _originalMaterial;
    }

    public void Interact()
    {
        Debug.Log($"Interacted with {gameObject.name}");

        OnInteract.Invoke();
    }
}
