using UnityEngine;

public class Decision : DecisionTreeNode
{
    private bool decision;
    private DecisionTreeNode trueNode;
    private DecisionTreeNode falseNode;

    public Decision(bool decision, DecisionTreeNode trueNode, DecisionTreeNode falseNode)
    {
        this.decision = decision;
        this.trueNode = trueNode;
        this.falseNode = falseNode;
    }

    public override void MakeDecision()
    {
        if (decision) trueNode.MakeDecision();
        else falseNode.MakeDecision();
    }
}
