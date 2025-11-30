using UnityEngine;

public class Action : DecisionTreeNode
{
    private System.Action action;

    public Action(System.Action action) => this.action = action;

    public override void MakeDecision() => action?.Invoke();
}