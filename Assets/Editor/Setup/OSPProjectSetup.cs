using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Granny3OSP.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace Granny3OSP.EditorSetup
{
    [InitializeOnLoad]
    public static class OSPProjectSetup
    {
        private const string SetupDoneSessionKey = "Granny3Evolved_AutoSetupRan_v3";
        private const string PipelineFolder = "Assets/MonoBehaviour/RenderPipeline";
        private const string RendererPath = PipelineFolder + "/URP_Renderer.asset";
        private const string PipelinePath = PipelineFolder + "/URP_PipelineAsset.asset";
        private const string MainProfilePath = PipelineFolder + "/MainVolumeProfile.asset";
        private const string WaterProfilePath = PipelineFolder + "/WaterVolumeProfile.asset";
        private const string FontAssetPath = "Assets/Font/UIToolkit/RiccioneFontAsset.asset";
        private const string TextSettingsPath = "Assets/Resources/UI/OSPTextSettings.asset";
        private const string PanelSettingsPath = "Assets/Resources/UI/OSPPanelSettings.asset";
        private const string MenuScenePath = "Assets/Scenes/Menu.unity";
        private const string GameScenePath = "Assets/Scenes/Scene.unity";

        static OSPProjectSetup()
        {
            if (Application.isBatchMode) return;
            if (SessionState.GetBool(SetupDoneSessionKey, false)) return;

            bool needsSetup = !File.Exists(PipelinePath) ||
                              !File.Exists(PanelSettingsPath) ||
                              !File.Exists(TextSettingsPath) ||
                              !File.Exists(FontAssetPath) ||
                              !File.Exists(MainProfilePath);

            if (needsSetup)
            {
                SessionState.SetBool(SetupDoneSessionKey, true);
                EditorApplication.delayCall += RunFullSetup;
            }
        }

        [MenuItem("Granny 3 OSP/Run Full URP & UI Toolkit Setup")]
        public static void RunFullSetup()
        {
            try
            {
                EditorUtility.DisplayProgressBar("Granny 3 OSP Setup", "Configuring Player Settings & Folders...", 0.1f);
                ConfigurePlayerSettings();
                EnsureDirectories();

                EditorUtility.DisplayProgressBar("Granny 3 OSP Setup", "Generating UI Toolkit Font & Panel Settings...", 0.25f);
                CreateOrLoadFontAsset();
                var panelSettings = CreateOrLoadPanelSettings();

                EditorUtility.DisplayProgressBar("Granny 3 OSP Setup", "Creating URP Pipeline, Renderer & Volume Profiles...", 0.45f);
                var pipeline = CreateOrLoadURPPipeline();
                var mainProfile = CreateOrLoadMainVolumeProfile();
                var waterProfile = CreateOrLoadWaterVolumeProfile();
                AssignRenderPipeline(pipeline);

                string originalScene = SceneManager.GetActiveScene().path;

                EditorUtility.DisplayProgressBar("Granny 3 OSP Setup", "Upgrading Menu.unity to URP & UI Toolkit...", 0.65f);
                SetupMenuScene(panelSettings, mainProfile);

                EditorUtility.DisplayProgressBar("Granny 3 OSP Setup", "Upgrading Scene.unity to URP & UI Toolkit...", 0.85f);
                SetupGameScene(panelSettings, mainProfile, waterProfile);

                if (!string.IsNullOrEmpty(originalScene) && File.Exists(originalScene))
                    EditorSceneManager.OpenScene(originalScene, OpenSceneMode.Single);

                AssetDatabase.ImportAsset("Assets/Resources/UI/Styles/Common.uss", ImportAssetOptions.ForceUpdate);
                AssetDatabase.ImportAsset("Assets/Resources/UI/Layouts/WorldLocation.uxml", ImportAssetOptions.ForceUpdate);
                AssetDatabase.ImportAsset("Assets/Resources/UI/Layouts/WorldPaper.uxml", ImportAssetOptions.ForceUpdate);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[Granny 3 OSP] Full URP & UI Toolkit setup completed successfully.");
            }
            catch (Exception ex)
            {
                Debug.LogError("[Granny 3 OSP] Setup error: " + ex);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "OmGi";
            PlayerSettings.productName = "Granny 3 Evolved";
        }

        private static void EnsureDirectories()
        {
            string[] dirs =
            {
                PipelineFolder,
                "Assets/Font/UIToolkit",
                "Assets/Resources/UI",
                "Assets/Editor/Setup"
            };
            foreach (string d in dirs)
            {
                if (!Directory.Exists(d))
                    Directory.CreateDirectory(d);
            }
        }

        [MenuItem("Granny 3 Evolved/Regenerate UI Font & Repair Scenes")]
        public static void RepairFontAndScenes()
        {
            if (File.Exists(FontAssetPath))
                AssetDatabase.DeleteAsset(FontAssetPath);
            CreateOrLoadFontAsset();
            var ps = CreateOrLoadPanelSettings();
            var mainProfile = CreateOrLoadMainVolumeProfile();
            var waterProfile = CreateOrLoadWaterVolumeProfile();
            string originalScene = SceneManager.GetActiveScene().path;
            SetupMenuScene(ps, mainProfile);
            SetupGameScene(ps, mainProfile, waterProfile);
            if (!string.IsNullOrEmpty(originalScene) && File.Exists(originalScene))
                EditorSceneManager.OpenScene(originalScene, OpenSceneMode.Single);
            AssetDatabase.ImportAsset("Assets/Resources/UI/Styles/Common.uss", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Resources/UI/Layouts/WorldLocation.uxml", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Resources/UI/Layouts/WorldPaper.uxml", ImportAssetOptions.ForceUpdate);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Granny 3 Evolved] Repaired UI font, PanelSettings, and scenes.");
        }

        private static FontAsset CreateOrLoadFontAsset()
        {
            var existing = AssetDatabase.LoadAssetAtPath<FontAsset>(FontAssetPath);
            if (existing != null && existing.atlasTexture != null &&
                existing.atlasTexture.width > 16 && existing.atlasTexture.format == TextureFormat.Alpha8)
                return existing;

            if (existing != null)
                AssetDatabase.DeleteAsset(FontAssetPath);

            Font fallbackTtf = AssetDatabase.LoadAssetAtPath<Font>("Assets/Font/Oswald-Bold.ttf")
                             ?? AssetDatabase.LoadAssetAtPath<Font>("Assets/Font/Anton.ttf")
                             ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            FontAsset dynamicFallback = fallbackTtf != null
                ? FontAsset.CreateFontAsset(fallbackTtf, 64, 6, GlyphRenderMode.SDFAA, 1024, 1024)
                : ScriptableObject.CreateInstance<FontAsset>();
            dynamicFallback.name = "OswaldFallback";

            var tmpAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/MonoBehaviour/Riccione-Serial-Medium RegularItalic SDF.asset");
            const string riccioneAtlasPath = "Assets/Texture2D/Riccione-Serial-Medium RegularItalic SDF Atlas.png";
            Texture2D alphaAtlas = BuildAlpha8AtlasFromPng(riccioneAtlasPath, "RiccioneFontAsset Atlas");
            if (tmpAsset != null && alphaAtlas != null &&
                tmpAsset.glyphTable != null && tmpAsset.glyphTable.Count > 0 &&
                tmpAsset.characterTable != null && tmpAsset.characterTable.Count > 0 &&
                dynamicFallback.material != null)
            {
                var primaryRiccione = ScriptableObject.CreateInstance<FontAsset>();
                primaryRiccione.name = "RiccioneFontAsset";
                primaryRiccione.atlasPopulationMode = UnityEngine.TextCore.Text.AtlasPopulationMode.Static;
                primaryRiccione.faceInfo = tmpAsset.faceInfo;
                primaryRiccione.atlasTextures = new[] { alphaAtlas };

                PropertyInfo awProp = typeof(FontAsset).GetProperty("atlasWidth");
                PropertyInfo ahProp = typeof(FontAsset).GetProperty("atlasHeight");
                PropertyInfo apProp = typeof(FontAsset).GetProperty("atlasPadding");
                PropertyInfo armProp = typeof(FontAsset).GetProperty("atlasRenderMode");
                awProp?.SetValue(primaryRiccione, tmpAsset.atlasWidth > 0 ? tmpAsset.atlasWidth : alphaAtlas.width);
                ahProp?.SetValue(primaryRiccione, tmpAsset.atlasHeight > 0 ? tmpAsset.atlasHeight : alphaAtlas.height);
                apProp?.SetValue(primaryRiccione, tmpAsset.atlasPadding > 0 ? tmpAsset.atlasPadding : 5);
                armProp?.SetValue(primaryRiccione, GlyphRenderMode.SDFAA);

                Material sdfMat = new Material(dynamicFallback.material);
                sdfMat.name = "RiccioneFontAsset Material";
                sdfMat.mainTexture = alphaAtlas;
                sdfMat.SetFloat("_TextureWidth", alphaAtlas.width);
                sdfMat.SetFloat("_TextureHeight", alphaAtlas.height);
                sdfMat.SetFloat("_GradientScale", (tmpAsset.atlasPadding > 0 ? tmpAsset.atlasPadding : 5) + 1f);
                primaryRiccione.material = sdfMat;

                var gList = new List<UnityEngine.TextCore.Glyph>(tmpAsset.glyphTable.Count);
                foreach (var g in tmpAsset.glyphTable) gList.Add(g);
                var cList = new List<Character>(tmpAsset.characterTable.Count);
                foreach (var ch in tmpAsset.characterTable)
                    cList.Add(new Character(ch.unicode, primaryRiccione, ch.glyph));

                PropertyInfo gtProp = typeof(FontAsset).GetProperty("glyphTable");
                PropertyInfo ctProp = typeof(FontAsset).GetProperty("characterTable");
                gtProp?.SetValue(primaryRiccione, gList);
                ctProp?.SetValue(primaryRiccione, cList);
                primaryRiccione.ReadFontAssetDefinition();

                AssetDatabase.CreateAsset(primaryRiccione, FontAssetPath);
                AssetDatabase.AddObjectToAsset(alphaAtlas, primaryRiccione);
                AssetDatabase.AddObjectToAsset(sdfMat, primaryRiccione);
                AssetDatabase.AddObjectToAsset(dynamicFallback, primaryRiccione);
                if (dynamicFallback.atlasTexture != null)
                {
                    dynamicFallback.atlasTexture.name = "OswaldFallback Atlas";
                    AssetDatabase.AddObjectToAsset(dynamicFallback.atlasTexture, primaryRiccione);
                }
                if (dynamicFallback.material != null)
                {
                    dynamicFallback.material.name = "OswaldFallback Material";
                    AssetDatabase.AddObjectToAsset(dynamicFallback.material, primaryRiccione);
                }
                primaryRiccione.fallbackFontAssetTable = new List<FontAsset> { dynamicFallback };
                EditorUtility.SetDirty(primaryRiccione);
                AssetDatabase.SaveAssets();
                return primaryRiccione;
            }

            if (alphaAtlas != null)
                UnityEngine.Object.DestroyImmediate(alphaAtlas);

            dynamicFallback.name = "RiccioneFontAsset";
            AssetDatabase.CreateAsset(dynamicFallback, FontAssetPath);
            if (dynamicFallback.atlasTexture != null)
            {
                dynamicFallback.atlasTexture.name = "RiccioneFontAsset Atlas";
                AssetDatabase.AddObjectToAsset(dynamicFallback.atlasTexture, dynamicFallback);
            }
            if (dynamicFallback.material != null)
            {
                dynamicFallback.material.name = "RiccioneFontAsset Material";
                AssetDatabase.AddObjectToAsset(dynamicFallback.material, dynamicFallback);
            }
            EditorUtility.SetDirty(dynamicFallback);
            AssetDatabase.SaveAssets();
            return dynamicFallback;
        }

        private static Texture2D BuildAlpha8AtlasFromPng(string pngAssetPath, string textureName)
        {
            if (string.IsNullOrEmpty(pngAssetPath) || !File.Exists(pngAssetPath))
                return null;

            byte[] bytes = File.ReadAllBytes(pngAssetPath);
            var tempTex = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
            if (!tempTex.LoadImage(bytes, false))
            {
                UnityEngine.Object.DestroyImmediate(tempTex);
                return null;
            }

            Color32[] srcPixels = tempTex.GetPixels32();
            int w = tempTex.width;
            int h = tempTex.height;
            UnityEngine.Object.DestroyImmediate(tempTex);

            var alphaTex = new Texture2D(w, h, TextureFormat.Alpha8, false, true);
            alphaTex.name = textureName;
            alphaTex.filterMode = FilterMode.Bilinear;
            alphaTex.wrapMode = TextureWrapMode.Clamp;

            var dstPixels = new Color32[srcPixels.Length];
            for (int i = 0; i < srcPixels.Length; i++)
                dstPixels[i] = new Color32(255, 255, 255, srcPixels[i].a);

            alphaTex.SetPixels32(dstPixels);
            alphaTex.Apply(false, false);
            return alphaTex;
        }

        private static PanelSettings CreateOrLoadPanelSettings()
        {
            var textSettings = AssetDatabase.LoadAssetAtPath<PanelTextSettings>(TextSettingsPath);
            if (textSettings == null)
            {
                textSettings = ScriptableObject.CreateInstance<PanelTextSettings>();
                textSettings.name = "OSPTextSettings";
                AssetDatabase.CreateAsset(textSettings, TextSettingsPath);
                EditorUtility.SetDirty(textSettings);
            }

            var existing = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (existing != null)
            {
                if (existing.textSettings == null)
                {
                    existing.textSettings = textSettings;
                    EditorUtility.SetDirty(existing);
                    AssetDatabase.SaveAssets();
                }
                return existing;
            }

            var ps = ScriptableObject.CreateInstance<PanelSettings>();
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = new Vector2Int(1920, 1080);
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            ps.sortingOrder = 10;
            ps.textSettings = textSettings;

            AssetDatabase.CreateAsset(ps, PanelSettingsPath);
            EditorUtility.SetDirty(ps);
            AssetDatabase.SaveAssets();
            return ps;
        }

        private static UniversalRenderPipelineAsset CreateOrLoadURPPipeline()
        {
            var existingPipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (existingPipeline != null) return existingPipeline;

            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                rendererData.name = "URP_Renderer";
                AssetDatabase.CreateAsset(rendererData, RendererPath);

                Type ssaoType = Type.GetType("UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion, Unity.RenderPipelines.Universal.Runtime");
                if (ssaoType != null)
                {
                    var ssao = ScriptableObject.CreateInstance(ssaoType) as ScriptableRendererFeature;
                    if (ssao != null)
                    {
                        ssao.name = "ScreenSpaceAmbientOcclusion";
                        AssetDatabase.AddObjectToAsset(ssao, rendererData);
                        rendererData.rendererFeatures.Add(ssao);
                        rendererData.SetDirty();
                    }
                }
            }

            var pipeline = UniversalRenderPipelineAsset.Create(rendererData);
            pipeline.name = "URP_PipelineAsset";
            pipeline.supportsHDR = true;
            pipeline.msaaSampleCount = 4;
            pipeline.shadowDistance = 55f;
            pipeline.shadowCascadeCount = 4;
            pipeline.renderScale = 1.0f;

            AssetDatabase.CreateAsset(pipeline, PipelinePath);
            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();
            return pipeline;
        }

        private static VolumeProfile CreateOrLoadMainVolumeProfile()
        {
            var existing = AssetDatabase.LoadAssetAtPath<VolumeProfile>(MainProfilePath);
            if (existing != null) return existing;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, MainProfilePath);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 1.0f;
            bloom.intensity.value = 0.55f;
            bloom.scatter.value = 0.7f;

            var tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.value = TonemappingMode.ACES;

            var colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.postExposure.value = 0.05f;
            colorAdj.contrast.value = 12f;
            colorAdj.saturation.value = 8f;

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.value = 0.25f;
            vignette.smoothness.value = 0.45f;

            var mb = profile.Add<MotionBlur>(false);
            mb.intensity.value = 0.25f;

            var dof = profile.Add<DepthOfField>(false);
            dof.mode.value = DepthOfFieldMode.Bokeh;
            dof.focusDistance.value = 6f;

            var ca = profile.Add<ChromaticAberration>(false);
            ca.intensity.value = 0.08f;

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        private static VolumeProfile CreateOrLoadWaterVolumeProfile()
        {
            var existing = AssetDatabase.LoadAssetAtPath<VolumeProfile>(WaterProfilePath);
            if (existing != null) return existing;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, WaterProfilePath);

            var colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.colorFilter.value = new Color(0.55f, 0.85f, 0.95f, 1f);
            colorAdj.postExposure.value = -0.25f;

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.value = 0.4f;
            vignette.smoothness.value = 0.5f;

            var dof = profile.Add<DepthOfField>(true);
            dof.mode.value = DepthOfFieldMode.Gaussian;
            dof.gaussianStart.value = 1.5f;
            dof.gaussianEnd.value = 8f;

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        private static void AssignRenderPipeline(UniversalRenderPipelineAsset pipeline)
        {
            GraphicsSettings.defaultRenderPipeline = pipeline;
            int currentLevel = QualitySettings.GetQualityLevel();
            int count = QualitySettings.names.Length;
            for (int i = 0; i < count; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }
            QualitySettings.SetQualityLevel(currentLevel, false);
        }

        private static void SetupMenuScene(PanelSettings panelSettings, VolumeProfile mainProfile)
        {
            if (!File.Exists(MenuScenePath)) return;
            Scene scene = EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);

            UpgradeSceneCamerasLightsAndPostProcessing(mainProfile, null);
            DisableLegacyCanvases();

            var menuUIGo = GameObject.Find("Granny3OSP_MenuUI");
            if (menuUIGo == null) menuUIGo = new GameObject("Granny3OSP_MenuUI");

            var doc = EnsureComponent<UIDocument>(menuUIGo);
            doc.panelSettings = panelSettings;
            doc.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Resources/UI/Layouts/MainMenu.uxml");
            doc.sortingOrder = 10;

            var ctrl = EnsureComponent<MenuUIController>(menuUIGo);
            ctrl.uiDocument = doc;
            ctrl.outlineExampleSprites = LoadSpritesMatching("Assets/Sprite/OutlineExample");
            ctrl.achievementSprites = LoadAchievementSprites();

            var mainMenu = UnityEngine.Object.FindFirstObjectByType<MainMenu>(FindObjectsInactive.Include);
            if (mainMenu != null)
            {
                mainMenu.Profile = mainProfile;
                ctrl.MainMenuRef = mainMenu;
            }
            ctrl.CounterShopRef = UnityEngine.Object.FindFirstObjectByType<CounterShop>(FindObjectsInactive.Include);
            ctrl.CounterProRef = UnityEngine.Object.FindFirstObjectByType<CounterPro>(FindObjectsInactive.Include);
            ctrl.CapsuleRef = UnityEngine.Object.FindFirstObjectByType<ColorToyCapsule>(FindObjectsInactive.Include);
            ctrl.SeedRef = UnityEngine.Object.FindFirstObjectByType<Menu_Seed>(FindObjectsInactive.Include);
            ctrl.GameJoltRef = UnityEngine.Object.FindFirstObjectByType<GameJoltMenu>(FindObjectsInactive.Include);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void SetupGameScene(PanelSettings panelSettings, VolumeProfile mainProfile, VolumeProfile waterProfile)
        {
            if (!File.Exists(GameScenePath)) return;
            Scene scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);

            UpgradeSceneCamerasLightsAndPostProcessing(mainProfile, waterProfile);
            DisableLegacyCanvases();

            // Game HUD UI Toolkit Document
            var hudGo = GameObject.Find("Granny3OSP_GameHUD");
            if (hudGo == null) hudGo = new GameObject("Granny3OSP_GameHUD");

            var doc = EnsureComponent<UIDocument>(hudGo);
            doc.panelSettings = panelSettings;
            doc.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Resources/UI/Layouts/GameHUD.uxml");
            doc.sortingOrder = 10;

            var hudCtrl = EnsureComponent<GameHUDController>(hudGo);
            hudCtrl.uiDocument = doc;
            hudCtrl.daySprites = new[]
            {
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Day1_2.asset"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Day2_2.asset"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Day3_2.asset"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Day4_2.asset"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Day5TheLastDay_2.asset")
            };
            hudCtrl.bedHideSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/BedButtonBedHide2.asset");
            hudCtrl.sofaHideSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/BedButtonSoffaHide2.asset");
            hudCtrl.normalLockpickSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/LockpickButtonNY.asset");
            hudCtrl.nightmareLockpickSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/LockpickButtonNYNM.asset");
            hudCtrl.normalPaperSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/TCom_PaperBurnt0027_10_masked_S.asset");
            hudCtrl.nightmarePaperSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/TCom_PaperBurnt0027_10_masked_SNM.asset");
            hudCtrl.normalTicketSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/TicketPic.asset");
            hudCtrl.nightmareTicketSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/TicketPicNM.asset");
            hudCtrl.stoneNormalSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/StoneBild.asset");
            hudCtrl.stoneLavaSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/StoneBildLava.asset");
            hudCtrl.stoneIceSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/StoneBildIcy.asset");
            hudCtrl.stonePowerSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/StoneBildPower.asset");

            hudCtrl.PausedRef = UnityEngine.Object.FindFirstObjectByType<Paused>(FindObjectsInactive.Include);
            hudCtrl.KeyBindRef = UnityEngine.Object.FindFirstObjectByType<KeyBindManage>(FindObjectsInactive.Include);

            // Attach modular player components cleanly
            var fps = UnityEngine.Object.FindFirstObjectByType<MobileFPS>(FindObjectsInactive.Include);
            if (fps != null)
            {
                EnsureComponent<PlayerLook>(fps.gameObject);
                EnsureComponent<PlayerMovement>(fps.gameObject);
                EnsureComponent<PlayerCrouch>(fps.gameObject);
                EnsureComponent<PlayerInteraction>(fps.gameObject);
            }

            // World-space UI Toolkit displays
            var locGo = GameObject.Find("3DUILocation");
            if (locGo != null)
            {
                var disp = EnsureComponent<WorldUIToolkitDisplay>(locGo);
                disp.layoutResourcePath = "UI/Layouts/WorldLocation";
                disp.labelElementName = "TextLocation";
                var ed = UnityEngine.Object.FindFirstObjectByType<ElectricDynamites>(FindObjectsInactive.Include);
                if (ed != null) ed.locationDisplay = disp;
            }

            var paperGo = GameObject.Find("3DUIPaper");
            if (paperGo != null)
            {
                var disp = EnsureComponent<WorldUIToolkitDisplay>(paperGo);
                disp.layoutResourcePath = "UI/Layouts/WorldPaper";
                disp.labelElementName = "NumberText";
                var crp = UnityEngine.Object.FindFirstObjectByType<CashRegisterPuzzle>(FindObjectsInactive.Include);
                if (crp != null) crp.codeDisplay1 = disp;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void UpgradeSceneCamerasLightsAndPostProcessing(VolumeProfile mainProfile, VolumeProfile waterProfile)
        {
            foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var camData = EnsureComponent<UniversalAdditionalCameraData>(cam.gameObject);
                camData.renderPostProcessing = true;
                camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            }

            foreach (var lgt in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                EnsureComponent<UniversalAdditionalLightData>(lgt.gameObject);
            }

            // Strip legacy PostProcessLayer and convert PostProcessVolume to URP Volume
            foreach (var mb in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (mb == null) continue;
                string fullName = mb.GetType().FullName ?? "";
                if (fullName == "UnityEngine.Rendering.PostProcessing.PostProcessLayer")
                {
                    UnityEngine.Object.DestroyImmediate(mb, true);
                }
                else if (fullName == "UnityEngine.Rendering.PostProcessing.PostProcessVolume")
                {
                    GameObject go = mb.gameObject;
                    bool isWater = go.name.IndexOf("Water", StringComparison.OrdinalIgnoreCase) >= 0 && waterProfile != null;
                    UnityEngine.Object.DestroyImmediate(mb, true);
                    var vol = EnsureComponent<Volume>(go);
                    vol.isGlobal = !isWater;
                    vol.sharedProfile = isWater ? waterProfile : mainProfile;
                    vol.weight = 1f;
                }
            }

            // Ensure at least one global Volume exists if none converted
            bool hasGlobal = false;
            foreach (var v in UnityEngine.Object.FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (v.isGlobal) { hasGlobal = true; break; }
            }
            if (!hasGlobal && mainProfile != null)
            {
                var volGo = GameObject.Find("URP_GlobalVolume");
                if (volGo == null) volGo = new GameObject("URP_GlobalVolume");
                var vol = EnsureComponent<Volume>(volGo);
                vol.isGlobal = true;
                vol.sharedProfile = mainProfile;
                vol.priority = 1f;
            }
        }

        private static void DisableLegacyCanvases()
        {
            foreach (var canvas in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (canvas != null)
                    canvas.enabled = false;
            }
        }

        private static Sprite[] LoadSpritesMatching(string prefix)
        {
            var list = new List<Sprite>();
            string[] order = { "_0", "_3", "_4", "_5", "_6", "_7", "_8", "_9", "_10", "_11" };
            var main = AssetDatabase.LoadAssetAtPath<Sprite>(prefix + ".asset");
            if (main != null) list.Add(main);
            foreach (var suffix in order)
            {
                var sp = AssetDatabase.LoadAssetAtPath<Sprite>(prefix + suffix + ".asset");
                if (sp != null) list.Add(sp);
            }
            return list.ToArray();
        }

        private static Sprite[] LoadAchievementSprites()
        {
            var list = new List<Sprite>();
            for (int i = 1; i <= 23; i++)
            {
                var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprite/Ach_{i}.asset");
                if (sp != null) list.Add(sp);
            }
            return list.ToArray();
        }

        private static T EnsureComponent<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            if (c == null) c = go.AddComponent<T>();
            return c;
        }
    }
}
