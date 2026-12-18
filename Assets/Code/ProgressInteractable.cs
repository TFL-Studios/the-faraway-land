using UnityEngine;

public class ProgressInteractable : Interactable
{
    [SerializeField] private ProgressionTier _targetQuest;
    [SerializeField] private int _minQuestStage;
    [SerializeField] private int _targetQuestStage;
    [SerializeField] private DialogBlock _beforeDialog;
    [SerializeField] private DialogBlock _dialog;
    [SerializeField] private GameObject _sla;

    private LevelSaveData _level;

    public override bool CheckInteractable()
    {
        this._level = GameManager.Instance.SaveSystem.FetchLevel();
        int stage = -1;

        switch (this._targetQuest)
        {
            case ProgressionTier.MIN:
                stage = this._level.minProgress;
                break;

            case ProgressionTier.MED:
                stage = this._level.medProgress;
                break;

            case ProgressionTier.MAX:
                stage = this._level.maxProgress;
                break;
        }

        this.interactionStage = (stage >= this._minQuestStage && stage < this._targetQuestStage) || this._beforeDialog != null ? 0 : -1;

        return base.CheckInteractable();
    }

    public override bool Interact()
    {
        bool flag = false;

        switch (this._targetQuest)
        {
            case ProgressionTier.MIN:
                flag = this.AHJ(ref this._level.minProgress);
                break;

            case ProgressionTier.MED:
                flag = this.AHJ(ref this._level.medProgress);
                break;

            case ProgressionTier.MAX:
                flag = this.AHJ(ref this._level.maxProgress);
                break;
        }

        if (flag)
        {
            GameManager.Instance.SaveSystem.SaveLevel(this._level);
            if (this._dialog != null)
            {
                if (this._sla)
                {
                    this._sla.SetActive(false);
                }
                GameManager.Instance.StartDialog(this._dialog);
            }
        }
        else
        {
            GameManager.Instance.StartDialog(this._beforeDialog);
        }

        return flag;
    }

    private bool AHJ(ref int stage)
    {
        if (stage >= this._minQuestStage && stage < this._targetQuestStage)
        {
            stage = this._targetQuestStage;
            return true;
        }
        return false;
    }
}
