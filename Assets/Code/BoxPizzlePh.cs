using UnityEngine;

public class BoxPizzlePh : Interactable
{
    [SerializeField] private DialogBlock _dialog;

    protected override void Start()
    {
        this.interactionStage = 0;

        base.Start();
    }

    public override bool Interact()
    {
        GameManager.Instance.StartDialog(this._dialog);
        return true;
    }
}
