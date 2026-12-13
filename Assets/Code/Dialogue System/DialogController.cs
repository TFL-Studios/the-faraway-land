using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogController : InterfaceNode
{
    public static UnityAction<DialogBlock, int> OnEndDialog;

    [SerializeField] private GameObject _answerPanel;
    [SerializeField] private TextMeshProUGUI _dialogLinesBox;
    [SerializeField] private GameObject _buttonsParent;
    [SerializeField] private GameObject _answerBoxPrefab;
    [SerializeField] private Image _firstCharacter;
    [SerializeField] private Image _secondCharacter;
    [SerializeField] private DialogBlock _dialogBlock;
    private bool canAnswer = false;
    private int _indexButtons = 0;
    private Image[] _buttons;
    private int _index = 0;
    Dialog currentDialog;
    private int talking;

    private int framseElapsed = 0;

    private void Update()
    {
        if (GameManager.Instance.CurrentControlMode != ControllMode.UI_Dialog) return;

        if (this._buttons != null)
        {
            if (InputHandler.Instance.NavigationInput.Value.y > 0)
            {
                this._buttons[this._indexButtons].color = Color.white;
                this._indexButtons--;

                if (this._indexButtons < 0)
                {
                    this._indexButtons = this._buttons.Length - 1;
                }
                this._buttons[this._indexButtons].color = Color.red;
            }

            if ((InputHandler.Instance.NavigationInput.Value.y < 0))
            {
                this._buttons[this._indexButtons].color = Color.white;
                this._indexButtons++;
                if (this._indexButtons >= this._buttons.Length)
                {
                    this._indexButtons = 0;
                }
                this._buttons[this._indexButtons].color = Color.red;
            }

            if (InputHandler.Instance.SelectionInput.WasPressed)
            {
                this.ConfirmAnswer();
            }
        }


        if (framseElapsed > 1 && (Input.GetKeyDown("x") || InputHandler.Instance.SelectionInput.WasPressed))
        {
            if (canAnswer)
            {
                this.ConfirmAnswer();
            }
            else
            {
                this.NextLine();
            }



            framseElapsed = 0;
        }







        framseElapsed++;
    }

    public override void SetNodeUI(bool active)
    {
        base.SetNodeUI(active);
    }

    public void InitDialog(DialogBlock dialogBlock)
    {
        this._dialogBlock = dialogBlock;
        this._index = 0;
        currentDialog = _dialogBlock.dialog[_index];
        talking = currentDialog.talking;
        this.SpawnCharacter();
        this._dialogLinesBox.text = _dialogBlock.dialog[0].speechs;
        this.ActiveCharacter();
    }

    public bool NextLine()
    {
        if (this._index >= _dialogBlock.dialog.Length)
        {
            return false;
        }
        if (_dialogBlock.dialog[this._index].haveAnswer)
        {

            this.AnswerBox();

            return true;
        }
        this._index++;
        if (currentDialog.dialogEnd || currentDialog.answers[_index].answersEnd)
        {
            int tempDialogValor = currentDialog.dialogValor;
            int tempAnswerValor = currentDialog.answers[_index].answersValor;
            OnEndDialog.Invoke(this._dialogBlock, 0); // TODO: mudar dialogOutcome
            return false;
        }
        this._dialogLinesBox.text = _dialogBlock.dialog[this._index].speechs;
        this.ActiveCharacter();
       
        

        

        return true;
    }

    public void SpawnCharacter()
    {
        TextMeshProUGUI textfirstCharacter = this._firstCharacter.GetComponentInChildren<TextMeshProUGUI>();
        TextMeshProUGUI textsecondCharacter = this._secondCharacter.GetComponentInChildren<TextMeshProUGUI>();
        CharacterData characterTalking = _dialogBlock.characters[talking];


        if (!currentDialog.right)
        {
            this._firstCharacter.gameObject.SetActive(!this._firstCharacter.gameObject.activeSelf);

            this._firstCharacter.sprite = characterTalking.characterDialogSprite;
            textfirstCharacter.text = characterTalking.characterName;
        }

        else
        {

            this._secondCharacter.gameObject.SetActive(!this._secondCharacter.gameObject.activeSelf);
            this._secondCharacter.sprite = characterTalking.characterDialogSprite;
            textsecondCharacter.text = characterTalking.characterName;


        }
    }



    public void ActiveCharacter()
    {
        Vector3 secondCharacterPosition = this._secondCharacter.rectTransform.anchoredPosition;
        Vector3 firstCharacterPosition = this._firstCharacter.rectTransform.anchoredPosition;
        Color firstCharacterColor = this._firstCharacter.GetComponent<Image>().color;
        Color secondCharacterColor = this._secondCharacter.color;
        if (!currentDialog.right)
        {
            firstCharacterPosition.y = 0f;
            this._firstCharacter.rectTransform.anchoredPosition = firstCharacterPosition;
            secondCharacterPosition.y = 10f;
            this._secondCharacter.rectTransform.anchoredPosition = secondCharacterPosition;
            firstCharacterColor.a = 0.4f;
            this._firstCharacter.color = firstCharacterColor;
            secondCharacterColor.a = 1f;
            this._secondCharacter.color = secondCharacterColor;
            
        }
        else 
            {
           
                secondCharacterPosition.y = 0f;
                this._secondCharacter.rectTransform.anchoredPosition = secondCharacterPosition;
                firstCharacterPosition.y = 10f;
                this._firstCharacter.rectTransform.anchoredPosition = firstCharacterPosition;
                secondCharacterColor.a = 0.4f;
                this._secondCharacter.color = secondCharacterColor;
                firstCharacterColor.a = 1f;
                this._firstCharacter.color = firstCharacterColor;
            }

                /* Dois personagens apagado e destacados no dialogo
                    secondCharacterPosition.y = 0f;
                    this._secondCharacter.rectTransform.anchoredPosition = secondCharacterPosition;
                    firstCharacterPosition.y = 0f;
                    this._firstCharacter.rectTransform.anchoredPosition = firstCharacterPosition;
                    secondCharacterColor.a = 0.4f;
                    this._secondCharacter.color = secondCharacterColor;
                    firstCharacterColor.a = 0.4f;
                    this._firstCharacter.color = firstCharacterColor;



                    secondCharacterPosition.y = 10f;
                    this._secondCharacter.rectTransform.anchoredPosition = secondCharacterPosition;
                    firstCharacterPosition.y = 10f;
                    this._firstCharacter.rectTransform.anchoredPosition = firstCharacterPosition;
                    secondCharacterColor.a = 1f;
                    this._secondCharacter.color = secondCharacterColor;
                    firstCharacterColor.a = 1f;
                    this._firstCharacter.color = firstCharacterColor;*/

            }


    public void ConfirmAnswer()
    {
        
            
        
            currentDialog = _dialogBlock.dialog[this._index];
            talking = currentDialog.talking;
        for (int i = this._buttons.Length - 1; i >= 0; i--)
        {
            GameObject.Destroy(this._buttons[i].gameObject);
        }
        this._dialogLinesBox.text = currentDialog.answers[0].answerOptions;
        _answerPanel.SetActive(false);
            canAnswer = false;
        
    }

    public void AnswerBox()
    {
        if (currentDialog.answers == null) return;

        for (int i = 0; i < currentDialog.answers.Length; i++)
        {
            GameObject answerBoxInstance = GameObject.Instantiate(this._answerBoxPrefab, this._buttonsParent.transform, false);
            TextMeshProUGUI textPrefab = answerBoxInstance.GetComponentInChildren<TextMeshProUGUI>();
            textPrefab.text = currentDialog.answers[i].options;
            
        }
        canAnswer = true;
        _answerPanel.SetActive(true);
        this._buttons = this._buttonsParent.GetComponentsInChildren<Image>();
        this._indexButtons = 0;
        this._buttons[this._indexButtons].color = Color.red;
    }
}
