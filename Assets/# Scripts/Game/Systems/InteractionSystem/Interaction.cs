using UnityEngine;
using UnityEngine.Events;

public class Interaction : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string _hint;
    [SerializeField] private bool _useMultiply;
    [Header("Visual Feedback")]
    [SerializeField] private Material _highlightMaterial;
    private Material _originalMaterial;
    private MeshRenderer _meshRenderer;
    [Header("Actions")]
    [SerializeField] private UnityEvent OnInteract;

    public string Hint => _hint;

    public bool IsDeactived { get; private set; }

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
        if (_meshRenderer == null || IsDeactived) return;

        _meshRenderer.material = state ? _highlightMaterial : _originalMaterial;
    }

    public virtual void Interact()
    {
        if (IsDeactived) return;

        Debug.Log($"Interacted with {gameObject.name}");

        OnInteract.Invoke();

        _meshRenderer.material = _originalMaterial;

        if (!_useMultiply) IsDeactived = true;
    }
}
