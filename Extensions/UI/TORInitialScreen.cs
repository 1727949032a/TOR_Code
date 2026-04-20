using System;
using System.Collections.Generic;
using NLog;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Engine.Options;
using TaleWorlds.Engine.Screens;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions;
using TaleWorlds.MountAndBlade.ViewModelCollection.InitialMenu;
using TaleWorlds.ScreenSystem;
using TOR_Core.Utilities;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x02000192 RID: 402
	[GameStateScreen(typeof(InitialState))]
	public class TORInitialScreen : ScreenBase, IGameStateListener
	{
		// Token: 0x06000BA7 RID: 2983 RVA: 0x0006EF11 File Offset: 0x0006D111
		public TORInitialScreen(InitialState initialState)
		{
			this._initialState = initialState;
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x0006EF24 File Offset: 0x0006D124
		protected override void OnInitialize()
		{
			base.OnInitialize();
			bool flag = Game.Current != null;
			if (flag)
			{
				Game.Current.Destroy();
			}
			MBMusicManager.Initialize();
			this._dataSource = new InitialMenuVM(this._initialState);
			this._gauntletLayer = new GauntletLayer("MainMenu", 1, false);
			this._gauntletLayer.LoadMovie("InitialScreen", this._dataSource);
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.Mouse);
			base.AddLayer(this._gauntletLayer);
			this._gauntletLayer.IsFocusLayer = true;
			ScreenManager.TrySetFocus(this._gauntletLayer);
			this.SetupScene();
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
			this._scenelayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
			bool flag2 = NativeOptions.GetConfig(NativeOptions.NativeOptionsType.BrightnessCalibrated) < 4f;
			if (flag2)
			{
				this._brightnessOptionDataSource = new BrightnessOptionVM(new Action<bool>(this.OnCloseBrightness))
				{
					Visible = true
				};
				this._gauntletBrightnessLayer = new GauntletLayer("MainMenuBrightness", 2, false);
				this._gauntletBrightnessLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.Mouse);
				this._brightnessOptionMovie = this._gauntletBrightnessLayer.LoadMovie("BrightnessOption", this._brightnessOptionDataSource);
				base.AddLayer(this._gauntletBrightnessLayer);
			}
			InformationManager.ClearAllMessages();
			this.SetGainNavigationAfterFrames(3);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0006F098 File Offset: 0x0006D298
		private void SetupScene()
		{
			this._scene = Scene.CreateNewScene(true, true, DecalAtlasGroup.All, "mono_renderscene");
			this._scene.SetName("MainMenuScene");
			SceneInitializationData sceneInitializationData = new SceneInitializationData(true);
			int num = MBRandom.RandomInt(1, 8);
			string text = string.Format("TOR_menuscene_0{0}", num);
			TORCommon.Log("main menu scene: " + text, LogLevel.Info);
			this._scene.Read(text, ref sceneInitializationData, "");
			this._scene.DisableStaticShadows(true);
			this._scene.SetShadow(true);
			this._scene.SetClothSimulationState(true);
			this._scene.SetOcclusionMode(true);
			this._scene.SetDynamicShadowmapCascadesRadiusMultiplier(0.1f);
			this._scene.SetDoNotWaitForLoadingStatesToRender(false);
			this._scene.PreloadForRendering();
			this._scene.Tick(0f);
			this._camera = Camera.CreateCamera();
			GameEntity gameEntity = this._scene.FindEntityWithTag("mainmenu_camera");
			Vec3 vec = default(Vec3);
			gameEntity.GetCameraParamsFromCameraScript(this._camera, ref vec);
			float fovVertical = this._camera.GetFovVertical();
			float aspectRatio = Screen.AspectRatio;
			float near = this._camera.Near;
			float far = this._camera.Far;
			this._camera.SetFovVertical(fovVertical, aspectRatio, near, far);
			this._camera.Frame = gameEntity.GetGlobalFrame();
			this._scenelayer = new SceneLayer(true, true);
			this._scenelayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.Mouse);
			this._scenelayer.IsFocusLayer = true;
			base.AddLayer(this._scenelayer);
			this._scenelayer.SceneView.SetScene(this._scene);
			this._scenelayer.SceneView.SetCamera(this._camera);
			this._scenelayer.SceneView.SetSceneUsesShadows(true);
			this._scenelayer.SceneView.SetRenderWithPostfx(true);
			this._scenelayer.SceneView.SetPostfxFromConfig();
			this._scenelayer.SceneView.SetSceneUsesSkybox(true);
			this._scenelayer.SceneView.SetResolutionScaling(true);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0006F2CC File Offset: 0x0006D4CC
		protected override void OnActivate()
		{
			base.OnActivate();
			bool flag;
			if (Utilities.renderingActive)
			{
				SceneLayer scenelayer = this._scenelayer;
				if (scenelayer == null)
				{
					flag = false;
				}
				else
				{
					SceneView sceneView = scenelayer.SceneView;
					flag = ((sceneView != null) ? new bool?(sceneView.ReadyToRender()) : null).GetValueOrDefault();
				}
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				Utilities.DisableGlobalLoadingWindow();
			}
			bool doLocalizationCheckAtStartup = NativeConfig.DoLocalizationCheckAtStartup;
			if (doLocalizationCheckAtStartup)
			{
				LocalizedTextManager.CheckValidity(new List<string>());
			}
			Module.CurrentModule.SetCanLoadModules(true);
			bool flag3 = this._dataSource != null;
			if (flag3)
			{
				this._dataSource.RefreshMenuOptions();
			}
			this.SetGainNavigationAfterFrames(3);
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0006F36D File Offset: 0x0006D56D
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			Module.CurrentModule.SetCanLoadModules(false);
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0006F383 File Offset: 0x0006D583
		protected override void OnPause()
		{
			LoadingWindow.DisableGlobalLoadingWindow();
			base.OnPause();
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0006F394 File Offset: 0x0006D594
		protected override void OnFinalize()
		{
			base.OnFinalize();
			bool flag = this._gauntletLayer != null;
			if (flag)
			{
				base.RemoveLayer(this._gauntletLayer);
			}
			this._gauntletLayer = null;
			Scene scene = this._scene;
			if (scene != null)
			{
				scene.ManualInvalidate();
			}
			SceneLayer scenelayer = this._scenelayer;
			if (scenelayer != null)
			{
				SceneView sceneView = scenelayer.SceneView;
				if (sceneView != null)
				{
					sceneView.ClearAll(true, true);
				}
			}
			bool flag2 = this._scenelayer != null;
			if (flag2)
			{
				base.RemoveLayer(this._scenelayer);
			}
			Camera camera = this._camera;
			if (camera != null)
			{
				camera.ReleaseCamera();
			}
			this._camera = null;
			this._scenelayer = null;
			this._scene = null;
			bool flag3 = this._dataSource != null;
			if (flag3)
			{
				this._dataSource.OnFinalize();
			}
			this._dataSource = null;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0006F464 File Offset: 0x0006D664
		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			SceneLayer scenelayer = this._scenelayer;
			bool flag;
			if (scenelayer == null)
			{
				flag = false;
			}
			else
			{
				SceneView sceneView = scenelayer.SceneView;
				flag = ((sceneView != null) ? new bool?(sceneView.ReadyToRender()) : null).GetValueOrDefault();
			}
			bool flag2 = flag;
			if (flag2)
			{
				LoadingWindow.DisableGlobalLoadingWindow();
			}
			bool flag3 = Input.IsKeyDown(InputKey.LeftControl) && Input.IsKeyReleased(InputKey.E);
			if (flag3)
			{
				MBInitialScreenBase.OnEditModeEnterPress();
			}
			bool flag4 = ScreenManager.TopScreen == this;
			if (flag4)
			{
				this.HandleInput();
			}
			this._scene.Tick(dt);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0006F4FC File Offset: 0x0006D6FC
		private void HandleInput()
		{
			bool flag = ScreenManager.IsMouseCursorHidden();
			if (flag)
			{
				MouseManager.ShowCursor(false);
				MouseManager.ShowCursor(true);
			}
			bool flag2 = this._gauntletLayer.Input.IsHotKeyReleased("Exit");
			if (flag2)
			{
				bool flag3 = this._brightnessOptionDataSource != null && this._brightnessOptionDataSource.Visible;
				if (flag3)
				{
					UISoundsHelper.PlayUISound("event:/ui/default");
					this._brightnessOptionDataSource.ExecuteCancel();
				}
				else
				{
					bool flag4 = this._exposureOptionDataSource != null && this._exposureOptionDataSource.Visible;
					if (flag4)
					{
						UISoundsHelper.PlayUISound("event:/ui/default");
						this._exposureOptionDataSource.ExecuteCancel();
					}
				}
			}
			else
			{
				bool flag5 = this._gauntletLayer.Input.IsHotKeyReleased("Confirm");
				if (flag5)
				{
					bool flag6 = this._brightnessOptionDataSource != null && this._brightnessOptionDataSource.Visible;
					if (flag6)
					{
						UISoundsHelper.PlayUISound("event:/ui/default");
						this._brightnessOptionDataSource.ExecuteConfirm();
					}
					else
					{
						bool flag7 = this._exposureOptionDataSource != null && this._exposureOptionDataSource.Visible;
						if (flag7)
						{
							UISoundsHelper.PlayUISound("event:/ui/default");
							this._exposureOptionDataSource.ExecuteConfirm();
						}
					}
				}
			}
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0006F639 File Offset: 0x0006D839
		private void OnCloseBrightness(bool isConfirm)
		{
			this._gauntletBrightnessLayer.ReleaseMovie(this._brightnessOptionMovie);
			base.RemoveLayer(this._gauntletBrightnessLayer);
			this._brightnessOptionDataSource = null;
			this._gauntletBrightnessLayer = null;
			NativeOptions.SaveConfig();
			this.OpenExposureControl();
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0006F678 File Offset: 0x0006D878
		private void OpenExposureControl()
		{
			this._exposureOptionDataSource = new ExposureOptionVM(new Action<bool>(this.OnCloseExposureControl))
			{
				Visible = true
			};
			this._gauntletExposureLayer = new GauntletLayer("MainMenuExposure", 2, false);
			this._gauntletExposureLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.Mouse);
			this._exposureOptionMovie = this._gauntletExposureLayer.LoadMovie("ExposureOption", this._exposureOptionDataSource);
			base.AddLayer(this._gauntletExposureLayer);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0006F6F3 File Offset: 0x0006D8F3
		private void OnCloseExposureControl(bool isConfirm)
		{
			this._gauntletExposureLayer.ReleaseMovie(this._exposureOptionMovie);
			base.RemoveLayer(this._gauntletExposureLayer);
			this._exposureOptionDataSource = null;
			this._gauntletExposureLayer = null;
			NativeOptions.SaveConfig();
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0006F729 File Offset: 0x0006D929
		private void SetGainNavigationAfterFrames(int frameCount)
		{
			this._gauntletLayer.UIContext.GamepadNavigation.GainNavigationAfterFrames(frameCount, delegate
			{
				BrightnessOptionVM brightnessOptionDataSource = this._brightnessOptionDataSource;
				bool flag = brightnessOptionDataSource == null || !brightnessOptionDataSource.Visible;
				bool flag2;
				if (flag)
				{
					ExposureOptionVM exposureOptionDataSource = this._exposureOptionDataSource;
					flag2 = exposureOptionDataSource == null || !exposureOptionDataSource.Visible;
				}
				else
				{
					flag2 = false;
				}
				return flag2;
			});
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0006F74F File Offset: 0x0006D94F
		void IGameStateListener.OnActivate()
		{
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0006F752 File Offset: 0x0006D952
		void IGameStateListener.OnDeactivate()
		{
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0006F755 File Offset: 0x0006D955
		void IGameStateListener.OnInitialize()
		{
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0006F758 File Offset: 0x0006D958
		void IGameStateListener.OnFinalize()
		{
		}

		// Token: 0x04000835 RID: 2101
		private InitialState _initialState;

		// Token: 0x04000836 RID: 2102
		private InitialMenuVM _dataSource;

		// Token: 0x04000837 RID: 2103
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000838 RID: 2104
		private GauntletLayer _gauntletBrightnessLayer;

		// Token: 0x04000839 RID: 2105
		private GauntletLayer _gauntletExposureLayer;

		// Token: 0x0400083A RID: 2106
		private BrightnessOptionVM _brightnessOptionDataSource;

		// Token: 0x0400083B RID: 2107
		private ExposureOptionVM _exposureOptionDataSource;

		// Token: 0x0400083C RID: 2108
		private GauntletMovieIdentifier _brightnessOptionMovie;

		// Token: 0x0400083D RID: 2109
		private GauntletMovieIdentifier _exposureOptionMovie;

		// Token: 0x0400083E RID: 2110
		private SceneLayer _scenelayer;

		// Token: 0x0400083F RID: 2111
		private Camera _camera;

		// Token: 0x04000840 RID: 2112
		private Scene _scene;

		// Token: 0x04000841 RID: 2113
		private const int _maxMainMenuSceneIndex = 7;
	}
}
