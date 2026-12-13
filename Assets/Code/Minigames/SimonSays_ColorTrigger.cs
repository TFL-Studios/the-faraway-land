using UnityEngine;

public class SimonSays_ColorTrigger : Interactable
{
    [SerializeField] private SimonSaysColors color;

    private SimonSaysController _simonSaysController;

    [SerializeField] private ProgressionTier _targetQuest;
    [SerializeField] private int _minQuestStage;
    [SerializeField] private int _targetQuestStage;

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

        this.interactionStage = (stage >= this._minQuestStage && stage < this._targetQuestStage) ? 0 : -1;

        return base.CheckInteractable();
    }

    public override bool Interact()
    {
        this._simonSaysController.InputColor(color);
        return true;
    }
}
