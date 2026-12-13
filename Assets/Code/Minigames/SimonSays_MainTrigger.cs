using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SimonSays_MainTrigger : Interactable
{
    private SimonSaysController _simonSaysController;

    [SerializeField] private ProgressionTier _targetQuest;
    [SerializeField] private int _minQuestStage;
    [SerializeField] private int _targetQuestStage;
    [SerializeField] private DialogBlock _dialog;

    private LevelSaveData _level;

    private void Awake()
    {
        this._simonSaysController = GameObject.FindAnyObjectByType<SimonSaysController>();
    }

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

        this.interactionStage = (stage >= this._minQuestStage && stage < this._targetQuestStage) ? (this.interactionStage < 0 ? 0 : this.interactionStage) : -1;

        return base.CheckInteractable();
    }

    public override bool Interact()
    {
        switch (this.interactionStage)
        {
            default:
                return false;

            case 0:
                Debug.Log("Creating Sequence");
                this._simonSaysController.InitSequence();
                this.interactionStage = 1;
                return true;

            case 1:
                Debug.Log("Game in Progress");
                if (this._simonSaysController.SimonSaysStage == SimonSaysStage.Done)
                {
                    this.AHSDSA();
                    this.interactionStage = -1;
                }
                return true;
        }
    }

    private bool AHSDSA()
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
                GameManager.Instance.StartDialog(this._dialog);
            }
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
