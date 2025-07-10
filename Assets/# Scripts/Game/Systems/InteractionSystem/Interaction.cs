using Gameplay.Abstaction;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Gameplay
{
    public abstract class Interaction : MonoBehaviour, IInteraction
    {
        [Header("Visual Feedback")]
        [FormerlySerializedAs("_highlightMaterial")]
        [SerializeField] private Material highlightMaterial;
        [FormerlySerializedAs("_meshes")]
        [SerializeField] private MeshRenderer[] meshes;
        [Header("Settings")]
        [FormerlySerializedAs("_useMultiply")]
        [SerializeField] private bool useMultiply;
        [FormerlySerializedAs("_isDeactivated")]
        [SerializeField] private bool isDeactivated = false;

        private Dictionary<MeshRenderer, Material> originalMaterials
            = new Dictionary<MeshRenderer, Material>();

        public abstract string Hint { get; }
        public bool IsDeactivated
        {
            get => isDeactivated;
            set => isDeactivated = value;
        }

        private void Start()
        {
            if (meshes != null)
            {
                foreach (MeshRenderer mesh in meshes)
                    originalMaterials[mesh] = mesh.material;
            }
        }

        public void SetHighlight(bool state)
        {
            if (meshes == null || IsDeactivated) return;

            foreach (MeshRenderer mesh in meshes) 
                mesh.material = state
                    ? highlightMaterial
                    : originalMaterials[mesh];
        }

        public virtual void Interact()
        {
            if (IsDeactivated) return;

            Debug.Log($"Interacted with {gameObject.name}");

            foreach (MeshRenderer mesh in meshes)
                mesh.material = originalMaterials[mesh];

            if (!useMultiply) IsDeactivated = true;
        }
    }
}
