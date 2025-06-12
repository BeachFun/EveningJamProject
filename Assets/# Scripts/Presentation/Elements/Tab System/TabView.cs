using UnityEngine;

namespace Presentation
{
    [AddComponentMenu("UI/Tabs/Tab View")]
    public class TabView : MonoBehaviour
    {
        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);
    }
}
