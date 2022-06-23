/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class RootNode : Node
{
    public Node child;
    
    protected override void OnExecute()
    {
        // Do nothing (NOP)
    }

    protected override void OnStop()
    {
        // Do nothing (NOP)
    }

    protected override State OnUpdate()
    {
        return child.Update();
    }

    public override Node Clone()
    {
        var node = Instantiate(this);
        node.child = child.Clone();
        return node;
    }
}
