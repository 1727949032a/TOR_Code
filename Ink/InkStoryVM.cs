using System;
using System.Linq;
using Ink.Runtime;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TOR_Core.Extensions;

namespace TOR_Core.Ink
{
	// Token: 0x020000F1 RID: 241
	public class InkStoryVM : ViewModel
	{
		// Token: 0x0600064E RID: 1614 RVA: 0x00031B34 File Offset: 0x0002FD34
		public void SetStory(InkStory story)
		{
			this.CurrentText = string.Empty;
			this._story = story;
			this._story.Reset();
			this._story.SetTitle();
			this.SpritePath = story.GetInitialIllustration();
			string text;
			this._story.Continue(out text);
			this.RefreshValues();
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00031B90 File Offset: 0x0002FD90
		public override void RefreshValues()
		{
			bool flag = this._story == null;
			if (!flag)
			{
				this.Title = this._story.Title;
				this.PlaySound();
				bool flag2 = this._story.GetCurrentIllustration() != null;
				if (flag2)
				{
					this.SpritePath = this._story.GetCurrentIllustration();
				}
				bool flag3 = this.CurrentText.Count<char>() > this._maxChars;
				if (flag3)
				{
					this.CurrentText = this._story.GetLine();
				}
				else
				{
					this.CurrentText = this.CurrentText + "\n" + this._story.GetLine();
				}
				this._choices.Clear();
				bool flag4 = this._story.IsOver();
				if (flag4)
				{
					this._choices.Add(new InkStoryChoiceVM(-1, TORTextHelper.GetText("tor_ink_end", "End", false), new Action<int>(this.OnChoiceSelected)));
				}
				else
				{
					bool flag5 = !this._story.HasChoices();
					if (flag5)
					{
						this._choices.Add(new InkStoryChoiceVM(0, TORTextHelper.GetText("tor_ink_continue", "Continue", false), new Action<int>(this.OnChoiceSelected)));
					}
					else
					{
						foreach (Choice choice in this._story.GetChoices())
						{
							string choiceText = this._story.getChoiceText(choice);
							this._choices.Add(new InkStoryChoiceVM(choice.index, choiceText, new Action<int>(this.OnChoiceSelected)));
						}
					}
				}
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00031D58 File Offset: 0x0002FF58
		private void OnChoiceSelected(int index)
		{
			bool flag = index == -1;
			if (flag)
			{
				InkStoryManager.CloseCurrentStory();
			}
			else
			{
				bool flag2 = this._story.HasChoices();
				if (flag2)
				{
					this.CurrentText = string.Empty;
					this._story.ChooseChoice(index);
				}
				string text;
				this._story.Continue(out text);
				this.RefreshValues();
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00031DB8 File Offset: 0x0002FFB8
		private void PlaySound()
		{
			SoundEvent.PlaySound2D("scribble" + MBRandom.RandomInt(1, 3).ToString());
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00031DE8 File Offset: 0x0002FFE8
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x00031E00 File Offset: 0x00030000
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				bool flag = value != this._isVisible;
				if (flag)
				{
					this._isVisible = value;
					base.OnPropertyChangedWithValue(value, "IsVisible");
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00031E34 File Offset: 0x00030034
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x00031E4C File Offset: 0x0003004C
		[DataSourceProperty]
		public string CurrentText
		{
			get
			{
				return this._currentText;
			}
			set
			{
				bool flag = value != this._currentText;
				if (flag)
				{
					this._currentText = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentText");
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00031E80 File Offset: 0x00030080
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x00031E98 File Offset: 0x00030098
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				bool flag = value != this._title;
				if (flag)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00031ECC File Offset: 0x000300CC
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x00031EE4 File Offset: 0x000300E4
		[DataSourceProperty]
		public string SpritePath
		{
			get
			{
				return this._spritePath;
			}
			set
			{
				bool flag = value != this._spritePath;
				if (flag)
				{
					this._spritePath = value;
					base.OnPropertyChangedWithValue<string>(value, "SpritePath");
				}
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00031F18 File Offset: 0x00030118
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x00031F30 File Offset: 0x00030130
		[DataSourceProperty]
		public MBBindingList<InkStoryChoiceVM> CurrentChoices
		{
			get
			{
				return this._choices;
			}
			set
			{
				bool flag = value != this._choices;
				if (flag)
				{
					this._choices = value;
					base.OnPropertyChangedWithValue<MBBindingList<InkStoryChoiceVM>>(value, "CurrentChoices");
				}
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00031F64 File Offset: 0x00030164
		public void ClearStory()
		{
			this._story = null;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00031F6E File Offset: 0x0003016E
		public override void OnFinalize()
		{
			this.ClearStory();
		}

		// Token: 0x040002B0 RID: 688
		private InkStory _story;

		// Token: 0x040002B1 RID: 689
		private MBBindingList<InkStoryChoiceVM> _choices = new MBBindingList<InkStoryChoiceVM>();

		// Token: 0x040002B2 RID: 690
		private bool _isVisible = false;

		// Token: 0x040002B3 RID: 691
		private string _title = "Title";

		// Token: 0x040002B4 RID: 692
		private string _currentText = string.Empty;

		// Token: 0x040002B5 RID: 693
		private int _maxChars = 1200;

		// Token: 0x040002B6 RID: 694
		private string _spritePath = string.Empty;
	}
}
