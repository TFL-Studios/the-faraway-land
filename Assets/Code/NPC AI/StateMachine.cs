using UnityEngine;

public class StateMachine : MonoBehaviour
{
    protected interface IState
    {
        public void OnEnter();
        public int OnUpdate();
        public void OnExit();

        public DialogBlock OnInteract();
        public void OnEndDialog(DialogBlock dialogBlock, int dialogOutcome);
    }

    protected IState[] _states;

    protected int _currentState;
    public int CurrentStateIndex { get { return this._currentState; } }

    protected string _characterName = "";

    private void OnEnable()
    {
        DialogController.OnEndDialog += OnEndDialog_Callback;
    }

    private void OnDisable()
    {
        DialogController.OnEndDialog -= OnEndDialog_Callback;
    }

    public virtual void InitStateMachine(CharacterData characterData)
    {
        this._characterName = characterData.characterName;
        this._currentState = GameManager.Instance.SaveSystem.FetchCharacterState(this._characterName);
        if (this._states == null) return;
        this._states[this._currentState].OnEnter();
    }

    protected virtual void Update()
    {
        if (this._states == null) return;
        
        int nextState = this._states[this._currentState].OnUpdate();

        if (this._currentState != nextState)
        {
            this._states[this._currentState].OnExit();
            this._currentState = nextState;
            this._states[this._currentState].OnEnter();
            if (this._characterName == "") return;
            GameManager.Instance.SaveSystem.SaveCharacterState(this._characterName, this._currentState);
        }
    }

    public virtual bool Interact(out DialogBlock dialogBlock)
    {
        dialogBlock = null;
        return false;
    }

    public virtual void OnEndDialog_Callback(DialogBlock dialogBlock, int dialogOutcome) { }
}
