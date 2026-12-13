using NUnit.Framework.Constraints;
using UnityEngine;

public class Chest : Interactable
{

    
    public int[] chestKey = new int[3];
    public Block block;


    public override bool Interact()
    {
      
            if (GameManager.Instance.handFull)
            {
            GameManager.Instance.blockHolding.transform.SetParent(this.gameObject.transform);
                for (int i = 0; i < chestKey.Length; i++)
                {
                if(chestKey[i] == 0)
                    {
                    chestKey[i] = GameManager.Instance.lastBlock;
                    Debug.Log("algo falta");
                    break;

                    
                    }
                

                }
            if (chestKey[0] == 13 && chestKey[1] == 5 && chestKey[2] == 9)
            {
                Debug.Log("algo aconteceu");
            }
            return true;
        }

        
            

       return false;
    }
}
