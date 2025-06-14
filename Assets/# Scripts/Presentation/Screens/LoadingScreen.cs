using FriendNote.UI;
using TMPro;
using UnityEngine;

public class LoadingScreen : ScreenBase, IDataUpdatable<float>
{
    [Header("Settings")]
    [SerializeField] private string ConfirmLabel;
    [Header("Bindings")]
    [SerializeField] private GameObject progressLogo;
    [SerializeField] private ProgressBar progressBar;
    [SerializeField] private TMP_Text textNeedConfirm;


    protected override void Awake()
    {
        base.Awake();
        textNeedConfirm?.SetText(ConfirmLabel);
    }

    private void Start()
    {
        progressBar?.Refresh();

        progressLogo?.gameObject.SetActive(true);
        textNeedConfirm?.gameObject.SetActive(false);
    }

    private void OnEnable() => ShowConfirmLabel(false);
    private void OnDisable() => ShowConfirmLabel(false);


    public void UpdateData(float data)
    {
        progressBar?.UpdateData(data);
    }

    /// <summary>
    /// Переключение бара загрузки на надпись о подтверждении
    /// </summary>
    public void ShowConfirmLabel(bool isShow)
    {
        progressLogo?.gameObject.SetActive(!isShow);
        textNeedConfirm?.gameObject.SetActive(isShow);
    }
}
