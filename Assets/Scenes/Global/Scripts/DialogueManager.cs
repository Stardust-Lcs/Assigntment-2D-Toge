using Fungus;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    private Flowchart flowchart;
    
    void Start()
    {
        if (flowchart == null)
        {
            flowchart = GetComponent<Flowchart>();
        }
    }

    public void TriggerDialogue(string blockName)
    {
        if (flowchart != null)
        {
            flowchart.ExecuteBlock(blockName);
        }
    }
}
