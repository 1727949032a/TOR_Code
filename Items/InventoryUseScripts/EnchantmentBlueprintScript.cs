using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.SaveSystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Items.InventoryUseScripts
{
	// Token: 0x020000E3 RID: 227
	public class EnchantmentBlueprintScript : BaseInventoryUseScript
	{
		// Token: 0x060005D9 RID: 1497 RVA: 0x0002ED50 File Offset: 0x0002CF50
		public EnchantmentBlueprintScript(string[] arguments)
			: base(arguments)
		{
			bool flag = arguments.Count<string>() >= 3;
			if (!flag)
			{
				throw new TORUseScriptArgumentException("EnchantmentBluePrintScript requires at least 2 arguments: SkillId, XP amount, and learning time in hours.");
			}
			this.blueprintId = arguments[0];
			bool flag2 = ItemTrait.All.All((ItemTrait itemTrait) => itemTrait.ItemTraitStringId != this.blueprintId);
			if (flag2)
			{
				throw new TORUseScriptArgumentException("EnchantmentBluePrintScript failed to find itemtraitID with ID: " + this.blueprintId + ".");
			}
			this._requiredSkill = arguments[1];
			bool flag3 = Campaign.Current.ObjectManager.GetObject<SkillObject>(this._requiredSkill) == null;
			if (flag3)
			{
				throw new TORUseScriptArgumentException("EnchantmentBluePrintScript failed to find skill with ID: " + this._requiredSkill + ".");
			}
			bool flag4 = !int.TryParse(arguments[2], out this._requiredSkillValue);
			if (flag4)
			{
				throw new TORUseScriptArgumentException("EnchantmentBluePrintScript failed to parse XP amount from argument: " + arguments[1] + ".");
			}
			bool flag5 = this._requiredSkillValue > 300 || this._requiredSkillValue < 0;
			if (flag5)
			{
				throw new TORUseScriptArgumentException("EnchantmentBluePrintScript failed to parse required Skill Value. Number must be between 0 and 300.");
			}
			this._requiredAttributesOrLores = new List<string>();
			bool flag6 = this._arguments.Length > 3;
			if (flag6)
			{
				for (int i = 3; i < this._arguments.Length; i++)
				{
					this._requiredAttributesOrLores.Add(this._arguments[i]);
				}
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0002EEB4 File Offset: 0x0002D0B4
		public override void OnUse(MobileParty userParty, ItemObject item)
		{
			List<Hero> memberHeroes = Hero.MainHero.PartyBelongedTo.GetMemberHeroes();
			List<SkillObject> defaultSkills = Game.Current.DefaultSkills.GetDefaultSkills();
			defaultSkills.AddRange(TORSkills.Instance.GetTorSkills());
			List<InquiryElement> list = new List<InquiryElement>();
			using (List<Hero>.Enumerator enumerator = memberHeroes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Hero hero = enumerator.Current;
					bool flag = false;
					bool flag2 = !this._requiredAttributesOrLores.IsEmpty<string>();
					if (flag2)
					{
						bool flag3 = this._requiredAttributesOrLores.Any((string attribute) => hero.HasAttribute(attribute));
						if (flag3)
						{
							flag = true;
						}
						bool flag4 = this._requiredAttributesOrLores.Any((string attribute) => hero.HasKnownLore(attribute));
						if (flag4)
						{
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
					bool flag5 = !flag;
					if (!flag5)
					{
						IEnumerable<SkillObject> enumerable = defaultSkills.Where((SkillObject skill) => skill.StringId == this._requiredSkill);
						Func<SkillObject, bool> func;
						Func<SkillObject, bool> <>9__4;
						if ((func = <>9__4) == null)
						{
							func = (<>9__4 = (SkillObject skill) => hero.GetSkillValue(skill) < this._requiredSkillValue);
						}
						foreach (SkillObject skillObject in enumerable.Where(func))
						{
							flag = false;
						}
						bool flag6 = flag;
						if (flag6)
						{
							List<string> knownEnchantmentBlueprints = hero.GetExtendedInfo().KnownEnchantmentBlueprints;
							foreach (string text in knownEnchantmentBlueprints)
							{
								bool flag7 = text == this.blueprintId;
								if (flag7)
								{
									flag = false;
								}
							}
						}
						bool flag8 = flag;
						if (flag8)
						{
							list.Add(new InquiryElement(hero, hero.Name.ToString(), new CharacterImageIdentifier(CampaignUIHelper.GetCharacterCode(hero.CharacterObject, false))));
						}
					}
				}
			}
			bool flag9 = list.IsEmpty<InquiryElement>();
			if (flag9)
			{
				TORCommon.Say("The manuscript is of no use for you.");
			}
			else
			{
				MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData("Choose hero to learn new enchantment", "The scribing entails a powerful new enchantment effect for one of your party members to learn. Choose who will specialize in", list, true, 1, 1, "Accept", "Cancel", new Action<List<InquiryElement>>(this.<OnUse>g__OnSelectedOption|5_0), null, "", false);
				MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, false, false);
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0002F19C File Offset: 0x0002D39C
		[CompilerGenerated]
		private void <OnUse>g__OnSelectedOption|5_0(List<InquiryElement> inquiryElements)
		{
			Hero hero = (Hero)inquiryElements[0].Identifier;
			hero.AddEnchantmentBlueprint(this.blueprintId, true);
		}

		// Token: 0x0400028D RID: 653
		[SaveableField(1)]
		private string blueprintId;

		// Token: 0x0400028E RID: 654
		[SaveableField(2)]
		private string _requiredSkill;

		// Token: 0x0400028F RID: 655
		[SaveableField(3)]
		private int _requiredSkillValue;

		// Token: 0x04000290 RID: 656
		[SaveableField(4)]
		private List<string> _requiredAttributesOrLores;
	}
}
