using UnityEngine;


public enum ProgressionTier
{
    MIN,
    MED,
    MAX
} 

public class ProgressionTrigger : MonoBehaviour
{
    [SerializeField] private ProgressionTier _targetQuest;
    [SerializeField] private int _minQuestStage;
    [SerializeField] private int _targetQuestStage;
    [SerializeField] private DialogBlock _dialog;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LevelSaveData level = GameManager.Instance.SaveSystem.FetchLevel();
            bool flag = false;
            
            switch (this._targetQuest)
            {
                case ProgressionTier.MIN:
                    flag = this.AHJ(ref level.minProgress);
                    break;

                case ProgressionTier.MED:
                    flag = this.AHJ(ref level.medProgress);
                    break;

                case ProgressionTier.MAX:
                    flag = this.AHJ(ref level.maxProgress);
                    break;
            }

            if (flag)
            {
                GameManager.Instance.SaveSystem.SaveLevel(level);
                if (this._dialog != null)
                {
                    GameManager.Instance.StartDialog(this._dialog);
                }
            }
        }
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
