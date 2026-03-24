using MegaCrit.Sts2.Core.ValueProps;

namespace LunarisMod.LunarisModCode.Cards;

/// <summary>
/// 게임의 DamageVar를 상속하여 전투 중 공격력(Strength 등) 변화를 카드 텍스트에 실시간 반영합니다.
/// GetBaseValueForIConvertible()을 오버라이드하여 SmartFormat이 어떤 경로로 렌더링해도
/// PreviewValue(수치 변화 반영값)를 표시합니다.
/// </summary>
public class DamageVar : MegaCrit.Sts2.Core.Localization.DynamicVars.DamageVar
{
    public DamageVar(string name, decimal damage, ValueProp props) : base(name, damage, props) { }
    public DamageVar(decimal damage, ValueProp props) : base(damage, props) { }

    // SmartFormat의 DefaultFormatter가 BaseValue 대신 PreviewValue를 사용하게 합니다.
    // UpdateCardPreview()에서 Hook.ModifyDamage()로 계산된 값(Strength 등 반영)이 표시됩니다.
    protected override decimal GetBaseValueForIConvertible() => PreviewValue;
}
