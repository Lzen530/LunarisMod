using MegaCrit.Sts2.Core.ValueProps;

namespace LunarisMod.LunarisModCode.Cards;

public class BlockVar : MegaCrit.Sts2.Core.Localization.DynamicVars.BlockVar
{
    public BlockVar(string name, decimal block, ValueProp props) : base(name, block, props) { }
    public BlockVar(decimal block, ValueProp props) : base(block, props) { }

    protected override decimal GetBaseValueForIConvertible() => PreviewValue;
}
